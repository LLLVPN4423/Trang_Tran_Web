using FirebaseAdmin;
using FirebaseAdmin.Auth;
using TrangTranHair.Application.Exceptions;
using TrangTranHair.Application.Interfaces;

namespace TrangTranHair.Infrastructure.Auth;

public sealed class FirebaseAuthUserDirectory(IAdminRoleAllowlist roleAllowlist) : IAuthUserDirectory
{
    private const int GetUsersBatchLimit = 100;

    public bool IsAvailable => FirebaseApp.DefaultInstance is not null;

    private static FirebaseAuth Auth =>
        FirebaseApp.DefaultInstance is null
            ? throw new ValidationException("firebase", "Firebase Admin SDK chưa cấu hình trên API.")
            : FirebaseAuth.DefaultInstance;

    public async Task<IReadOnlyList<AuthUserInfo>> ListUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = new List<AuthUserInfo>();
        await foreach (var user in Auth.ListUsersAsync(null).WithCancellation(cancellationToken))
            users.Add(Map(user));
        return users;
    }

    public async Task<IReadOnlySet<string>> FindMissingUidsAsync(
        IReadOnlyCollection<string> uids,
        CancellationToken cancellationToken = default)
    {
        var missing = new HashSet<string>(StringComparer.Ordinal);
        foreach (var batch in uids.Chunk(GetUsersBatchLimit))
        {
            var identifiers = batch.Select(uid => (UserIdentifier)new UidIdentifier(uid)).ToList();
            var result = await Auth.GetUsersAsync(identifiers, cancellationToken);
            var found = result.Users.Select(u => u.Uid).ToHashSet(StringComparer.Ordinal);
            foreach (var uid in batch)
            {
                if (!found.Contains(uid))
                    missing.Add(uid);
            }
        }

        return missing;
    }

    public async Task<AuthUserInfo?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        try
        {
            return Map(await Auth.GetUserByEmailAsync(email, cancellationToken));
        }
        catch (FirebaseAuthException ex) when (ex.AuthErrorCode == AuthErrorCode.UserNotFound)
        {
            return null;
        }
    }

    public async Task<AuthUserInfo?> GetByUidAsync(string uid, CancellationToken cancellationToken = default)
    {
        try
        {
            return Map(await Auth.GetUserAsync(uid, cancellationToken));
        }
        catch (FirebaseAuthException ex) when (ex.AuthErrorCode == AuthErrorCode.UserNotFound)
        {
            return null;
        }
    }

    public async Task<AuthUserInfo> CreateUserAsync(string email, string displayName, CancellationToken cancellationToken = default)
    {
        try
        {
            var created = await Auth.CreateUserAsync(
                new UserRecordArgs { Email = email, DisplayName = displayName, EmailVerified = false },
                cancellationToken);
            return Map(created);
        }
        catch (FirebaseAuthException ex) when (ex.AuthErrorCode == AuthErrorCode.EmailAlreadyExists)
        {
            return await GetByEmailAsync(email, cancellationToken)
                ?? throw new ValidationException("email", $"Email {email} đã tồn tại trên Firebase.");
        }
        catch (ArgumentException ex)
        {
            throw new ValidationException("email", $"Email không hợp lệ: {ex.Message}");
        }
    }

    public async Task UpdateUserAsync(
        string uid,
        string? email,
        string? displayName,
        CancellationToken cancellationToken = default)
    {
        if (email is null && displayName is null) return;

        var args = new UserRecordArgs { Uid = uid };
        if (email is not null) args.Email = email;
        if (displayName is not null) args.DisplayName = displayName;

        try
        {
            await Auth.UpdateUserAsync(args, cancellationToken);
        }
        catch (FirebaseAuthException ex) when (ex.AuthErrorCode == AuthErrorCode.UserNotFound)
        {
        }
        catch (FirebaseAuthException ex) when (ex.AuthErrorCode == AuthErrorCode.EmailAlreadyExists)
        {
            throw new ValidationException("email", $"Email {email} đã thuộc về tài khoản Firebase khác.");
        }
        catch (ArgumentException ex)
        {
            throw new ValidationException("email", $"Email không hợp lệ: {ex.Message}");
        }
    }

    public async Task DeleteUserAsync(string uid, CancellationToken cancellationToken = default)
    {
        try
        {
            await Auth.DeleteUserAsync(uid, cancellationToken);
        }
        catch (FirebaseAuthException ex) when (ex.AuthErrorCode == AuthErrorCode.UserNotFound)
        {
        }
    }

    private AuthUserInfo Map(UserRecord user)
    {
        var hasAdminClaim = user.CustomClaims is not null
            && user.CustomClaims.TryGetValue("admin", out var admin)
            && admin is true;

        var isAdmin = hasAdminClaim || roleAllowlist.IsPlatform(user.Uid) || roleAllowlist.IsSalon(user.Uid);
        return new AuthUserInfo(user.Uid, user.Email, user.DisplayName, user.PhoneNumber, isAdmin);
    }
}
