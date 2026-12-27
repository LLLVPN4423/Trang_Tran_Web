namespace TrangTranHair.Application.Interfaces;

/// <summary>
/// Cheap "did anything change?" probe for the admin UI. The returned value is opaque:
/// clients only compare it with the previous one and reload their lists when it differs.
/// </summary>
public interface IAdminChangeTracker
{
    Task<string> GetVersionAsync(CancellationToken cancellationToken = default);
}
