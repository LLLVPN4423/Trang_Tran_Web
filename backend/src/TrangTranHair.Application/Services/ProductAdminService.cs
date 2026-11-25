using System.Security.Claims;
using TrangTranHair.Application.DTOs;
using TrangTranHair.Application.Exceptions;
using TrangTranHair.Application.Interfaces;
using TrangTranHair.Application.Mappings;
using TrangTranHair.Domain.Entities;

namespace TrangTranHair.Application.Services;

public sealed class ProductAdminService(
    IProductRepository repository,
    IAdminAccessService adminAccess,
    ICommerceSettingsService commerce)
{
    public async Task<Product> CreateAsync(
        ClaimsPrincipal user,
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureCanMutateAsync(user, cancellationToken);
        var retailOnline = await commerce.IsRetailOrderingOnlineAsync(cancellationToken);
        var isPlatform = await adminAccess.IsPlatformAdminAsync(user, cancellationToken);

        var product = isPlatform || retailOnline
            ? request.ToEntity()
            : request.ToEntityShowcase();

        return await repository.CreateAsync(product, cancellationToken);
    }

    public async Task<Product> UpdateAsync(
        ClaimsPrincipal user,
        string id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureCanMutateAsync(user, cancellationToken);
        var existing = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Product '{id}' not found.");

        var retailOnline = await commerce.IsRetailOrderingOnlineAsync(cancellationToken);
        var isPlatform = await adminAccess.IsPlatformAdminAsync(user, cancellationToken);

        if (isPlatform || retailOnline)
        {
            existing.ApplyUpdate(request);
        }
        else
        {
            existing.ApplyShowcaseUpdate(request);
        }

        return await repository.UpdateAsync(existing, cancellationToken);
    }

    public async Task DeleteAsync(ClaimsPrincipal user, string id, CancellationToken cancellationToken = default)
    {
        if (!await adminAccess.IsPlatformAdminAsync(user, cancellationToken))
            throw new ForbiddenException("Chỉ Platform Admin được xóa sản phẩm.");

        _ = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Product '{id}' not found.");

        await repository.DeleteAsync(id, cancellationToken);
    }

    private async Task EnsureCanMutateAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        if (!await adminAccess.IsSalonAdminAsync(user, cancellationToken))
            throw new ForbiddenException("Cần quyền Admin salon hoặc Platform.");
    }
}