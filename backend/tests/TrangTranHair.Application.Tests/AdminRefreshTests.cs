using Microsoft.Extensions.Logging.Abstractions;
using TrangTranHair.Application.Interfaces;
using TrangTranHair.Application.Services;
using TrangTranHair.Domain.Entities;
using TrangTranHair.Domain.Enums;
using TrangTranHair.Infrastructure.Persistence.InMemory;
using Xunit;

namespace TrangTranHair.Application.Tests;

public class AdminRefreshTests
{
    [Fact]
    public async Task Change_version_is_stable_until_data_changes()
    {
        var appointments = new InMemoryAppointmentRepository();
        var orders = new InMemoryOrderRepository();
        var customers = new InMemoryCustomerRepository();
        var tracker = new InMemoryAdminChangeTracker(appointments, orders, customers);

        var seen = new HashSet<string>();
        async Task AssertChangedAsync()
        {
            var version = await tracker.GetVersionAsync();
            Assert.True(seen.Add(version), $"Version did not change: {version}");
            Assert.Equal(version, await tracker.GetVersionAsync());
            await Task.Delay(20);
        }

        await AssertChangedAsync();

        var appointment = await appointments.CreateAsync(new Appointment { CustomerName = "A", CustomerPhone = "0901" });
        await AssertChangedAsync();

        appointment.Status = AppointmentStatus.Confirmed;
        await appointments.UpdateAsync(appointment);
        await AssertChangedAsync();

        var order = await orders.CreateAsync(new Order { CustomerName = "A", CustomerPhone = "0901" });
        await AssertChangedAsync();

        order.Status = OrderStatus.Paid;
        await orders.UpdateAsync(order);
        await AssertChangedAsync();

        await customers.CreateAsync(new Customer { Id = "c1", FirebaseUid = "c1", Name = "A", Phone = "0901" });
        await AssertChangedAsync();
    }

    [Fact]
    public async Task New_booking_is_detected_even_if_an_earlier_one_has_a_future_timestamp()
    {
        var appointments = new InMemoryAppointmentRepository();
        var tracker = new InMemoryAdminChangeTracker(
            appointments, new InMemoryOrderRepository(), new InMemoryCustomerRepository());

        var fastClock = await appointments.CreateAsync(new Appointment { CustomerName = "A", CustomerPhone = "0901" });
        fastClock.CreatedAt = DateTime.UtcNow.AddMinutes(10);
        var before = await tracker.GetVersionAsync();

        await appointments.CreateAsync(new Appointment { CustomerName = "B", CustomerPhone = "0902" });

        Assert.NotEqual(before, await tracker.GetVersionAsync());
    }

    [Fact]
    public async Task Customer_list_only_syncs_with_auth_when_requested()
    {
        var customers = new InMemoryCustomerRepository();
        var directory = new FakeAuthDirectory(new AuthUserInfo("u1", "u1@example.com", "User 1", null, false));
        var (orderService, _, _, orders, _, _) = OrderServiceTestFactory.Create();
        var loyalty = new LoyaltyService(customers, new InMemoryLoyaltyRepository(customers), orders);
        var service = new CustomerService(
            customers, loyalty, orderService, directory, NullLogger<CustomerService>.Instance);

        Assert.Empty(await service.ListAsync(syncWithAuth: false));
        Assert.Equal(0, await service.CountAsync());
        Assert.Equal(0, directory.ListCalls);

        Assert.Single(await service.ListAsync(syncWithAuth: true));
        Assert.Equal(1, await service.CountAsync());
        Assert.Equal(1, directory.ListCalls);
    }

    internal sealed class FakeAuthDirectory(params AuthUserInfo[] users) : IAuthUserDirectory
    {
        public int ListCalls { get; private set; }
        public bool IsAvailable => true;

        public Task<IReadOnlyList<AuthUserInfo>> ListUsersAsync(CancellationToken cancellationToken = default)
        {
            ListCalls++;
            return Task.FromResult<IReadOnlyList<AuthUserInfo>>(users);
        }

        public Task<IReadOnlySet<string>> FindMissingUidsAsync(IReadOnlyCollection<string> uids, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlySet<string>>(new HashSet<string>());

        public Task<AuthUserInfo?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
            Task.FromResult(users.FirstOrDefault(u => u.Email == email));

        public Task<AuthUserInfo?> GetByUidAsync(string uid, CancellationToken cancellationToken = default) =>
            Task.FromResult(users.FirstOrDefault(u => u.Uid == uid));

        public Task<AuthUserInfo> CreateUserAsync(string email, string displayName, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task UpdateUserAsync(string uid, string? email, string? displayName, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task DeleteUserAsync(string uid, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
