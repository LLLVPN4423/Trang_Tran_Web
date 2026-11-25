using TrangTranHair.Application.Interfaces;

namespace TrangTranHair.Infrastructure.Persistence.InMemory;

public sealed class InMemoryCommerceSettingsRepository : ICommerceSettingsRepository
{
    private static bool _retailOrderingOnline;

    public Task<bool> GetRetailOrderingOnlineAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(_retailOrderingOnline);

    public Task SetRetailOrderingOnlineAsync(bool enabled, CancellationToken cancellationToken = default)
    {
        _retailOrderingOnline = enabled;
        return Task.CompletedTask;
    }
}