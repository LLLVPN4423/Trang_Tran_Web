namespace TrangTranHair.Application.Interfaces;

public interface IAdminGrantService
{
    Task<IReadOnlyList<SalonAdminEntry>> ListSalonAdminsAsync(CancellationToken cancellationToken = default);

    Task<string> GrantSalonAdminAsync(string userIdOrEmail, CancellationToken cancellationToken = default);

    Task RevokeSalonAdminAsync(string userId, CancellationToken cancellationToken = default);
}

public sealed record SalonAdminEntry(string UserId, bool FromFirestore, bool FromEnvironment, string? Email = null);
