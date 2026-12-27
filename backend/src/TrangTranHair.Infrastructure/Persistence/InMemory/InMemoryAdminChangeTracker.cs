using TrangTranHair.Application.Interfaces;

namespace TrangTranHair.Infrastructure.Persistence.InMemory;

public sealed class InMemoryAdminChangeTracker(
    IAppointmentRepository appointments,
    IOrderRepository orders,
    ICustomerRepository customers) : IAdminChangeTracker
{
    public async Task<string> GetVersionAsync(CancellationToken cancellationToken = default)
    {
        var allAppointments = await appointments.GetAllAsync(cancellationToken: cancellationToken);
        var allOrders = await orders.GetAllAsync(cancellationToken: cancellationToken);

        return string.Join('|',
            allAppointments.Count,
            Latest(allAppointments.Select(a => a.UpdatedAt)),
            allOrders.Count,
            Latest(allOrders.Select(o => o.UpdatedAt)),
            await customers.CountAsync(cancellationToken));
    }

    private static string Latest(IEnumerable<DateTime?> values) => values.Max()?.Ticks.ToString() ?? "-";
}
