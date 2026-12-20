using FirebaseAdmin.Auth;
using Microsoft.Extensions.Logging;
using TrangTranHair.Application.Exceptions;
using TrangTranHair.Application.Interfaces;

namespace TrangTranHair.Infrastructure.Auth;

public sealed class AdminGrantService(
    ISalonAdminRegistry registry,
    IAdminRoleAllowlist roleAllowlist,
    ILogger<AdminGrantService> logger) : IAdminGrantService
{
    public async Task<IReadOnlyList<SalonAdminEntry>> ListSalonAdminsAsync(CancellationToken cancellationToken = default)
    {
        var fromFs = await registry.ListAsync(cancellationToken);
        var env = roleAllowlist.SalonUids;
        var all = env.Concat(fromFs).Distinct(StringComparer.Ordinal).ToList();

        var emailMap = await ResolveEmailsAsync(all, cancellationToken);

        return all
            .Select(uid => new SalonAdminEntry(
                uid,
                fromFs.Contains(uid, StringComparer.Ordinal),
                env.Contains(uid, StringComparer.Ordinal),
                emailMap.GetValueOrDefault(uid)))
            .ToList();
    }

    public async Task<string> GrantSalonAdminAsync(string userIdOrEmail, CancellationToken cancellationToken = default)
    {
        var input = userIdOrEmail?.Trim();
        if (string.IsNullOrWhiteSpace(input))
            throw new ValidationException("userId", "Cần nhập Email (Gmail) hoặc Firebase UID.");

        var userId = input.Contains('@', StringComparison.Ordinal)
            ? await ResolveUidByEmailAsync(input, cancellationToken)
            : input;

        if (roleAllowlist.IsPlatform(userId))
            throw new ValidationException("userId", "Tài khoản này đã là Platform Admin — không gán Salon Admin.");

        await registry.AddAsync(userId, cancellationToken);
        await SetFirebaseClaimsAsync(userId, salon: true, cancellationToken);
        logger.LogInformation("Granted Salon Admin to {UserId} (input: {Input})", userId, input);
        return userId;
    }

    public async Task RevokeSalonAdminAsync(string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("UID required.", nameof(userId));

        if (roleAllowlist.IsPlatform(userId))
            throw new InvalidOperationException("Không thể thu hồi Platform Admin qua API.");

        await registry.RemoveAsync(userId, cancellationToken);

        if (!roleAllowlist.IsSalon(userId))
            await ClearAdminClaimsAsync(userId, cancellationToken);

        logger.LogInformation("Revoked Salon Admin from {UserId}", userId);
    }

    private static async Task SetFirebaseClaimsAsync(string userId, bool salon, CancellationToken cancellationToken)
    {
        if (FirebaseAdmin.FirebaseApp.DefaultInstance is null)
            throw new InvalidOperationException("Firebase Admin SDK chưa cấu hình — không đặt claim được.");

        var claims = salon
            ? new Dictionary<string, object> { ["admin"] = true, ["adminRole"] = "salon" }
            : new Dictionary<string, object>();

        await FirebaseAuth.DefaultInstance.SetCustomUserClaimsAsync(userId, claims, cancellationToken);
    }

    private static async Task ClearAdminClaimsAsync(string userId, CancellationToken cancellationToken)
    {
        if (FirebaseAdmin.FirebaseApp.DefaultInstance is null) return;
        await FirebaseAuth.DefaultInstance.SetCustomUserClaimsAsync(userId, new Dictionary<string, object>(), cancellationToken);
    }

    private static async Task<string> ResolveUidByEmailAsync(string email, CancellationToken cancellationToken)
    {
        if (FirebaseAdmin.FirebaseApp.DefaultInstance is null)
            throw new InvalidOperationException("Firebase Admin SDK chưa cấu hình — không tra cứu email được.");

        try
        {
            var user = await FirebaseAuth.DefaultInstance.GetUserByEmailAsync(email, cancellationToken);
            return user.Uid;
        }
        catch (FirebaseAuthException ex) when (ex.AuthErrorCode == AuthErrorCode.UserNotFound)
        {
            throw new ValidationException("email", $"Không tìm thấy tài khoản Firebase với email {email}. Nhắc người dùng đăng nhập bằng Google/email trên web ít nhất 1 lần trước.");
        }
    }

    private static async Task<Dictionary<string, string>> ResolveEmailsAsync(
        IReadOnlyList<string> uids,
        CancellationToken cancellationToken)
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        if (uids.Count == 0 || FirebaseAdmin.FirebaseApp.DefaultInstance is null) return map;

        try
        {
            var identifiers = uids.Select(id => (UserIdentifier)new UidIdentifier(id)).ToList();
            var result = await FirebaseAuth.DefaultInstance.GetUsersAsync(identifiers, cancellationToken);
            foreach (var u in result.Users)
            {
                if (!string.IsNullOrWhiteSpace(u.Email))
                    map[u.Uid] = u.Email;
            }
        }
        catch
        {
            // Non-fatal: still return UID list even if email lookup fails
        }

        return map;
    }
}
