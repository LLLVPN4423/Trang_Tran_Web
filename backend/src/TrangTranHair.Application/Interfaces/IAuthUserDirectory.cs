namespace TrangTranHair.Application.Interfaces;

public sealed record AuthUserInfo(
    string Uid,
    string? Email,
    string? DisplayName,
    string? PhoneNumber,
    bool IsAdmin);

/// <summary>Firebase Authentication accounts — source of truth for login identity (uid, email).</summary>
public interface IAuthUserDirectory
{
    bool IsAvailable { get; }

    Task<IReadOnlyList<AuthUserInfo>> ListUsersAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the subset of <paramref name="uids"/> that Firebase confirms no longer exist.</summary>
    Task<IReadOnlySet<string>> FindMissingUidsAsync(IReadOnlyCollection<string> uids, CancellationToken cancellationToken = default);

    Task<AuthUserInfo?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<AuthUserInfo?> GetByUidAsync(string uid, CancellationToken cancellationToken = default);

    Task<AuthUserInfo> CreateUserAsync(string email, string displayName, CancellationToken cancellationToken = default);

    /// <summary>Null arguments are left unchanged. Missing users are ignored.</summary>
    Task UpdateUserAsync(string uid, string? email, string? displayName, CancellationToken cancellationToken = default);

    /// <summary>Missing users are ignored.</summary>
    Task DeleteUserAsync(string uid, CancellationToken cancellationToken = default);
}
