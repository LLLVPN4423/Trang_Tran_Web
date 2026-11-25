namespace TrangTranHair.Application.Interfaces;

public interface ICommerceSettingsRepository
{
    Task<bool> GetRetailOrderingOnlineAsync(CancellationToken cancellationToken = default);

    Task SetRetailOrderingOnlineAsync(bool enabled, CancellationToken cancellationToken = default);
}