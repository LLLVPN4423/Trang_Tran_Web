using Microsoft.Extensions.Logging.Abstractions;
using TrangTranHair.Application.DTOs;
using TrangTranHair.Application.Exceptions;
using TrangTranHair.Application.Interfaces;
using TrangTranHair.Application.Services;
using TrangTranHair.Domain.Entities;
using TrangTranHair.Domain.Enums;
using TrangTranHair.Infrastructure.Persistence.InMemory;
using Xunit;

namespace TrangTranHair.Application.Tests;

public class OrderIntegrityTests
{
    private static readonly ServiceInvoiceLineRequest ProductLine = new(OrderItemType.Product, "p1", null, null, 2);

    private static UpdateServiceInvoiceRequest Edit(decimal discount = 0, int points = 100, int quantity = 2) =>
        new("A", "0901", null, "c1", null, null, null, [ProductLine with { Quantity = quantity }], discount, null, points);

    private static async Task<(OrderService Service, InMemoryProductRepository Products, InMemoryCustomerRepository Customers, OrderResponse Invoice)> CreateInvoiceAsync()
    {
        var (service, products, _, _, customers, _) = OrderServiceTestFactory.Create();
        await products.CreateAsync(new Product { Id = "p1", Name = "SP", Price = 100_000, Stock = 5, IsActive = true });
        await customers.CreateAsync(new Customer { Id = "c1", FirebaseUid = "c1", Name = "A", Phone = "0901", LoyaltyPoints = 100 });
        var invoice = await service.CreateServiceInvoiceAsync(new CreateServiceInvoiceRequest(
            "A", "0901", null, "c1", null, null, null, [ProductLine], PointsToRedeem: 100));
        return (service, products, customers, invoice);
    }

    [Fact]
    public async Task Rejected_invoice_edit_leaves_stock_and_points_untouched()
    {
        var (service, products, customers, invoice) = await CreateInvoiceAsync();

        await Assert.ThrowsAsync<ValidationException>(() => service.UpdateServiceInvoiceAsync(invoice.Id, Edit(discount: 9_999_999)));
        await Assert.ThrowsAsync<ValidationException>(() => service.UpdateServiceInvoiceAsync(invoice.Id, Edit(quantity: 6)));

        Assert.Equal(3, (await products.GetByIdAsync("p1"))!.Stock);
        Assert.Equal(0, (await customers.GetByIdAsync("c1"))!.LoyaltyPoints);
    }

    [Fact]
    public async Task Invoice_edit_can_reuse_its_own_points_and_stock()
    {
        var (service, products, customers, invoice) = await CreateInvoiceAsync();

        var updated = await service.UpdateServiceInvoiceAsync(invoice.Id, Edit(quantity: 5));

        Assert.Equal(100, updated.PointsRedeemed);
        Assert.Equal(0, (await products.GetByIdAsync("p1"))!.Stock);
        Assert.Equal(0, (await customers.GetByIdAsync("c1"))!.LoyaltyPoints);
    }

    [Theory]
    [InlineData(OrderStatus.Paid, OrderStatus.Pending)]
    [InlineData(OrderStatus.Paid, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Pending)]
    public async Task Closed_order_cannot_change_status(OrderStatus closed, OrderStatus next)
    {
        var (service, _, _, invoice) = await CreateInvoiceAsync();
        await service.UpdateStatusAsync(invoice.Id, closed);

        await Assert.ThrowsAsync<ValidationException>(() => service.UpdateStatusAsync(invoice.Id, next));
    }

    [Fact]
    public async Task Invoice_of_deleted_customer_can_be_cancelled()
    {
        var (service, products, customers, invoice) = await CreateInvoiceAsync();
        await customers.DeleteAsync("c1");

        var cancelled = await service.UpdateStatusAsync(invoice.Id, OrderStatus.Cancelled);

        Assert.Equal(OrderStatus.Cancelled, cancelled.Status);
        Assert.Equal(5, (await products.GetByIdAsync("p1"))!.Stock);
    }

    [Fact]
    public async Task Failed_multi_product_order_returns_stock_already_taken()
    {
        var (service, products, _, _, _, _) = OrderServiceTestFactory.Create();
        await products.CreateAsync(new Product { Id = "a", Name = "A", Price = 1000, Stock = 5, IsActive = true });
        await products.CreateAsync(new Product { Id = "b", Name = "B", Price = 1000, Stock = 1, IsActive = true });

        // Each line passes its own check; together the two "b" lines exceed stock.
        await Assert.ThrowsAsync<ValidationException>(() => service.CreateOrderAsync(new CreateOrderRequest("A", "0901", null, null,
        [
            new CreateOrderItemRequest("a", OrderItemType.Product, 2),
            new CreateOrderItemRequest("b", OrderItemType.Product, 1),
            new CreateOrderItemRequest("b", OrderItemType.Product, 1),
        ])));

        Assert.Equal(5, (await products.GetByIdAsync("a"))!.Stock);
        Assert.Equal(1, (await products.GetByIdAsync("b"))!.Stock);
    }

    [Fact]
    public async Task Promotion_already_used_by_the_edited_order_stays_valid()
    {
        var promotions = new InMemoryPromotionRepository();
        await promotions.CreateAsync(new Promotion { Code = "ONE", Name = "One", Type = PromotionType.FixedAmount, Value = 1000, MaxUses = 1, UsedCount = 1, IsActive = true });
        var service = new PromotionService(promotions);

        Assert.False((await service.ValidateAsync("ONE", 5000)).IsValid);
        Assert.True((await service.ValidateAsync("ONE", 5000, alreadyCounted: true)).IsValid);
    }

    [Fact]
    public async Task Salon_admin_cannot_edit_staff_accounts_and_staff_cannot_be_deleted()
    {
        var customers = new InMemoryCustomerRepository();
        await customers.CreateAsync(new Customer { Id = "boss", FirebaseUid = "boss", Name = "Boss", Phone = "0900", Email = "boss@example.com" });
        var directory = new AdminRefreshTests.FakeAuthDirectory(new AuthUserInfo("boss", "boss@example.com", "Boss", null, true));
        var (orderService, _, _, orders, _, _) = OrderServiceTestFactory.Create();
        var service = new CustomerService(
            customers, new LoyaltyService(customers, new InMemoryLoyaltyRepository(customers), orders), orderService, directory, NullLogger<CustomerService>.Instance);
        var takeover = new AdminCustomerRequest("Boss", "0900", "attacker@example.com");

        await Assert.ThrowsAsync<ForbiddenException>(() => service.UpdateByAdminAsync("boss", takeover, callerIsPlatformAdmin: false));
        await Assert.ThrowsAsync<ValidationException>(() => service.DeleteByAdminAsync("boss"));
        Assert.Equal("boss@example.com", (await customers.GetByIdAsync("boss"))!.Email);
    }
}
