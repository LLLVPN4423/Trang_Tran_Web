using TrangTranHair.Application.DTOs;
using TrangTranHair.Application.Exceptions;
using TrangTranHair.Application.Interfaces;
using Microsoft.Extensions.Logging;
using TrangTranHair.Domain.Entities;
using TrangTranHair.Domain.Enums;

namespace TrangTranHair.Application.Services;

/// <summary>
/// Customer profiles live in Firestore <c>customers</c>; login accounts live in Firebase Authentication.
/// Authentication is the source of truth for which accounts exist and their email.
/// </summary>
public sealed class CustomerService(
    ICustomerRepository customerRepository,
    ILoyaltyService loyaltyService,
    IOrderService orderService,
    IAuthUserDirectory authDirectory,
    ILogger<CustomerService> logger) : ICustomerService
{
    public async Task<CustomerResponse> SyncAsync(string firebaseUid, SyncCustomerRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException("name", "Họ tên là bắt buộc.");
        if (string.IsNullOrWhiteSpace(request.Phone))
            throw new ValidationException("phone", "Số điện thoại là bắt buộc.");

        var name = request.Name.Trim();
        var email = NormalizeEmail(request.Email);
        await PushToAuthAsync(firebaseUid, email, name, cancellationToken);

        var existing = await customerRepository.GetByFirebaseUidAsync(firebaseUid, cancellationToken);
        CustomerResponse response;
        if (existing is not null)
        {
            existing.Name = name;
            existing.Phone = request.Phone.Trim();
            existing.Email = email ?? existing.Email;
            var updated = await customerRepository.UpdateAsync(existing, cancellationToken);
            response = Map(updated);
        }
        else
        {
            var customer = new Customer
            {
                Id = firebaseUid,
                FirebaseUid = firebaseUid,
                Name = name,
                Phone = request.Phone.Trim(),
                Email = email,
            };

            var created = await customerRepository.CreateAsync(customer, cancellationToken);
            response = Map(created);
        }

        // The phone number typed here is unverified, so orders placed under it are not linked automatically.
        await loyaltyService.SyncMissedEarnsForCustomerAsync(response.Id, cancellationToken);

        var refreshed = await customerRepository.GetByIdAsync(response.Id, cancellationToken)
            ?? await customerRepository.GetByFirebaseUidAsync(firebaseUid, cancellationToken);
        return refreshed is null ? response : Map(refreshed);
    }

    public async Task<CustomerResponse> GetMeAsync(string firebaseUid, CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByFirebaseUidAsync(firebaseUid, cancellationToken)
            ?? throw new NotFoundException("Customer profile not found. Call sync first.");
        return Map(customer);
    }

    public async Task<CustomerResponse> UpdateMeAsync(string firebaseUid, UpdateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByFirebaseUidAsync(firebaseUid, cancellationToken)
            ?? throw new NotFoundException("Customer profile not found.");

        var name = request.Name.Trim();
        var email = NormalizeEmail(request.Email);
        await PushToAuthAsync(firebaseUid, email, name, cancellationToken);

        customer.Name = name;
        customer.Phone = request.Phone.Trim();
        customer.Email = email ?? customer.Email;

        var updated = await customerRepository.UpdateAsync(customer, cancellationToken);
        return Map(updated);
    }

    public async Task<IReadOnlyList<CustomerResponse>> ListAsync(bool syncWithAuth, CancellationToken cancellationToken = default)
    {
        if (syncWithAuth)
        {
            try
            {
                await ReconcileWithAuthAsync(cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Customer sync with Firebase Auth failed; returning Firestore list only.");
            }
        }

        var customers = await customerRepository.GetAllAsync(cancellationToken);
        return customers.Select(Map).ToList();
    }

    public Task<long> CountAsync(CancellationToken cancellationToken = default) =>
        customerRepository.CountAsync(cancellationToken);

    public async Task<CustomerResponse> CreateByAdminAsync(AdminCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var (name, phone, email) = ValidateAdminRequest(request);
        EnsureAuthAvailable();

        var authUser = await authDirectory.GetByEmailAsync(email, cancellationToken)
            ?? await authDirectory.CreateUserAsync(email, name, cancellationToken);

        if (await customerRepository.GetByFirebaseUidAsync(authUser.Uid, cancellationToken) is not null)
            throw new ValidationException("email", $"Khách với email {email} đã có trong danh sách.");

        var created = await customerRepository.CreateAsync(new Customer
        {
            Id = authUser.Uid,
            FirebaseUid = authUser.Uid,
            Name = name,
            Phone = phone,
            Email = authUser.Email ?? email,
        }, cancellationToken);

        return Map(created);
    }

    public async Task<IReadOnlyList<GuestOrderResponse>> GetGuestOrdersAsync(string id, bool includeRetail, CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Không tìm thấy khách hàng.");

        return (await orderService.ListGuestOrdersAsync(customer.Phone, cancellationToken))
            .Where(o => includeRetail || o.Kind != OrderKind.Retail)
            .Select(o => new GuestOrderResponse(o.Id, o.Kind, o.PaymentCode, o.CustomerName, o.CustomerPhone, o.TotalAmount, o.Status, o.CreatedAt))
            .ToList();
    }

    public async Task<LinkGuestOrdersResponse> LinkGuestOrdersAsync(string id, LinkGuestOrdersRequest request, bool includeRetail, string? adminUid, CancellationToken cancellationToken = default)
    {
        var requested = (request.OrderIds ?? []).ToHashSet(StringComparer.Ordinal);
        var orderIds = (await GetGuestOrdersAsync(id, includeRetail, cancellationToken))
            .Where(o => requested.Contains(o.Id))
            .Select(o => o.Id)
            .ToList();
        if (orderIds.Count == 0)
            throw new ValidationException("orderIds", "Chọn ít nhất một đơn cùng số điện thoại và chưa thuộc tài khoản nào.");

        var linked = await orderService.LinkGuestOrdersAsync(id, orderIds, cancellationToken);
        await loyaltyService.SyncMissedEarnsForCustomerAsync(id, cancellationToken);
        logger.LogInformation("Admin {AdminUid} linked {Count} guest orders to customer {CustomerId}: {OrderIds}", adminUid, linked, id, string.Join(", ", orderIds));

        var customer = await customerRepository.GetByIdAsync(id, cancellationToken);
        return new LinkGuestOrdersResponse(linked, customer?.LoyaltyPoints ?? 0);
    }

    public async Task<CustomerResponse> UpdateByAdminAsync(string id, AdminCustomerRequest request, bool callerIsPlatformAdmin, CancellationToken cancellationToken = default)
    {
        var (name, phone, email) = ValidateAdminRequest(request);
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Không tìm thấy khách hàng.");

        var uid = string.IsNullOrWhiteSpace(customer.FirebaseUid) ? customer.Id : customer.FirebaseUid;
        if (!callerIsPlatformAdmin && await IsStaffAccountAsync(uid, cancellationToken))
            throw new ForbiddenException("Đây là tài khoản quản trị — chỉ Platform Admin được sửa.");

        await PushToAuthAsync(uid, email, name, cancellationToken);

        customer.Name = name;
        customer.Phone = phone;
        customer.Email = email;
        return Map(await customerRepository.UpdateAsync(customer, cancellationToken));
    }

    public async Task DeleteByAdminAsync(string id, CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken);
        var uid = customer is null || string.IsNullOrWhiteSpace(customer.FirebaseUid) ? id : customer.FirebaseUid;

        if (await IsStaffAccountAsync(uid, cancellationToken))
            throw new ValidationException("id", "Đây là tài khoản quản trị — hãy thu hồi quyền trước khi xóa.");

        if (authDirectory.IsAvailable)
            await authDirectory.DeleteUserAsync(uid, cancellationToken);

        if (customer is not null)
            await customerRepository.DeleteAsync(customer.Id, cancellationToken);
    }

    private async Task ReconcileWithAuthAsync(CancellationToken cancellationToken)
    {
        if (!authDirectory.IsAvailable) return;

        var authUsers = await authDirectory.ListUsersAsync(cancellationToken);
        var customers = await customerRepository.GetAllAsync(cancellationToken);

        var customersByUid = customers
            .Where(c => !string.IsNullOrWhiteSpace(c.FirebaseUid))
            .GroupBy(c => c.FirebaseUid, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var authUids = authUsers.Select(u => u.Uid).ToHashSet(StringComparer.Ordinal);

        foreach (var authUser in authUsers)
        {
            if (customersByUid.TryGetValue(authUser.Uid, out var existing))
            {
                var email = string.IsNullOrWhiteSpace(authUser.Email) ? existing.Email : authUser.Email;
                var name = string.IsNullOrWhiteSpace(existing.Name) ? FallbackName(authUser) : existing.Name;
                if (!string.Equals(email, existing.Email, StringComparison.Ordinal) || name != existing.Name)
                {
                    existing.Email = email;
                    existing.Name = name;
                    await customerRepository.UpdateAsync(existing, cancellationToken);
                }
                continue;
            }

            // Staff accounts are not customers unless they created a profile themselves.
            if (authUser.IsAdmin) continue;

            await customerRepository.CreateAsync(new Customer
            {
                Id = authUser.Uid,
                FirebaseUid = authUser.Uid,
                Name = FallbackName(authUser),
                Phone = authUser.PhoneNumber ?? string.Empty,
                Email = authUser.Email,
            }, cancellationToken);
        }

        var candidates = customersByUid.Keys.Where(uid => !authUids.Contains(uid)).ToList();
        if (candidates.Count == 0) return;

        // Double-check each candidate individually so a partial listing never wipes real customers.
        var confirmedMissing = await authDirectory.FindMissingUidsAsync(candidates, cancellationToken);
        foreach (var uid in confirmedMissing)
            await customerRepository.DeleteAsync(customersByUid[uid].Id, cancellationToken);
    }

    private async Task<bool> IsStaffAccountAsync(string uid, CancellationToken cancellationToken) =>
        authDirectory.IsAvailable && (await authDirectory.GetByUidAsync(uid, cancellationToken))?.IsAdmin == true;

    private async Task PushToAuthAsync(string uid, string? email, string? displayName, CancellationToken cancellationToken)
    {
        if (!authDirectory.IsAvailable) return;
        await authDirectory.UpdateUserAsync(uid, email, string.IsNullOrWhiteSpace(displayName) ? null : displayName, cancellationToken);
    }

    private void EnsureAuthAvailable()
    {
        if (!authDirectory.IsAvailable)
            throw new ValidationException("firebase", "Firebase Admin SDK chưa cấu hình — không tạo được tài khoản.");
    }

    private static (string Name, string Phone, string Email) ValidateAdminRequest(AdminCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException("name", "Họ tên là bắt buộc.");
        var email = NormalizeEmail(request.Email)
            ?? throw new ValidationException("email", "Email là bắt buộc (dùng để đăng nhập Firebase).");
        return (request.Name.Trim(), request.Phone?.Trim() ?? string.Empty, email);
    }

    private static string? NormalizeEmail(string? email) =>
        string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();

    private static string FallbackName(AuthUserInfo user)
    {
        if (!string.IsNullOrWhiteSpace(user.DisplayName)) return user.DisplayName.Trim();
        if (!string.IsNullOrWhiteSpace(user.Email)) return user.Email.Split('@')[0];
        return "Khách Firebase";
    }

    private static CustomerResponse Map(Customer customer) =>
        new(customer.Id, customer.Name, customer.Phone, customer.Email, customer.LoyaltyPoints, customer.TotalSpent, customer.CreatedAt);
}
