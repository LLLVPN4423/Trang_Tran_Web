using TrangTranHair.Application.DTOs;
using TrangTranHair.Application.Interfaces;

namespace TrangTranHair.Application.Services;

public sealed class CommerceSettingsService(ICommerceSettingsRepository repository) : ICommerceSettingsService
{
    public async Task<CommerceSettingsResponse> GetAsync(CancellationToken cancellationToken = default)
    {
        var enabled = await repository.GetRetailOrderingOnlineAsync(cancellationToken);
        return new CommerceSettingsResponse(enabled);
    }

    public async Task<CommerceSettingsResponse> UpdateAsync(
        UpdateCommerceSettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        await repository.SetRetailOrderingOnlineAsync(request.RetailOrderingOnline, cancellationToken);
        return new CommerceSettingsResponse(request.RetailOrderingOnline);
    }

    public Task<bool> IsRetailOrderingOnlineAsync(CancellationToken cancellationToken = default) =>
        repository.GetRetailOrderingOnlineAsync(cancellationToken);
}