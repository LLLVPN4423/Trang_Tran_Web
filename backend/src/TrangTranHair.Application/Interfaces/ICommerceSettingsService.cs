using TrangTranHair.Application.DTOs;

namespace TrangTranHair.Application.Interfaces;

public interface ICommerceSettingsService
{
    Task<CommerceSettingsResponse> GetAsync(CancellationToken cancellationToken = default);

    Task<CommerceSettingsResponse> UpdateAsync(
        UpdateCommerceSettingsRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> IsRetailOrderingOnlineAsync(CancellationToken cancellationToken = default);
}