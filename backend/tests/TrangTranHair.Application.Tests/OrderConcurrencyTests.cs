using Microsoft.Extensions.Logging.Abstractions;
using TrangTranHair.Application.DTOs;
using TrangTranHair.Application.Exceptions;
using TrangTranHair.Application.Services;
using TrangTranHair.Domain.Entities;
using TrangTranHair.Domain.Enums;
using TrangTranHair.Infrastructure.Persistence.InMemory;
using Xunit;

namespace TrangTranHair.Application.Tests;

public class OrderConcurrencyTests
{
    private readonly InMemoryPromotionRepository _promotions = new();
    private readonly OrderService _service;
    private readonly InMemoryProductRepository _products;
    private readonly InMemoryOrderRepository _orders;
    private readonly InMemoryCustomerRepository _customers;

    public OrderConcurrencyTests()
    {
        (_service, _products, _, _orders, _customers, _) = OrderServiceTestFactory.Create(_promotions);
    }

    private async Task SeedAsync(int stock = 5, int points = 100, int? maxUses = 1)
    {
        await _products.CreateAsync(new Product { Id = "p1", Name = "SP", Price = 100_000, Stock = stock, IsActive = true });
        await _customers.CreateAsync(new Customer { Id = "c1", FirebaseUid = "c1", Name = "A", Phone = "0901", LoyaltyPoints = points });
        await _promotions.CreateAsync(new Promotion { Id = "promo", Code = "ONE", Name = "One", Type = PromotionType.FixedAmount, Value = 1000, MaxUses = maxUses, IsActive = true });
    }

    private static CreateOrderRequest Order(int quantity = 1, string? promo = "ONE", int points = 100, PaymentMethod method = PaymentMethod.BankTransfer) =>
        new("A", "0901", null, null, [new CreateOrderItemRequest("p1", OrderItemType.Product, quantity)], promo, points, "c1", method);

    private async Task AssertStateAsync(int stock, int points, int used)
    {
        Assert.Equal(stock, (await _products.GetByIdAsync("p1"))!.Stock);
        Assert.Equal(points, (await _customers.GetByIdAsync("c1"))!.LoyaltyPoints);
        Assert.Equal(used, (await _promotions.GetByIdAsync("promo"))!.UsedCount);
    }

    [Fact]
    public async Task Cancelling_returns_stock_points_and_promo_use_exactly_once()
    {
        await SeedAsync();
        var order = await _service.CreateOrderAsync(Order());
        await AssertStateAsync(stock: 4, points: 0, used: 1);

        await _service.UpdateStatusAsync(order.Id, OrderStatus.Cancelled);
        await _service.UpdateStatusAsync(order.Id, OrderStatus.Cancelled);

        await AssertStateAsync(stock: 5, points: 100, used: 0);
    }

    [Fact]
    public async Task Failed_order_returns_points_and_promo_use()
    {
        await SeedAsync();
        // Each line passes its own check; together they exceed stock.
        var request = Order() with
        {
            Items = [new CreateOrderItemRequest("p1", OrderItemType.Product, 3), new CreateOrderItemRequest("p1", OrderItemType.Product, 3)],
        };

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateOrderAsync(request));

        await AssertStateAsync(stock: 5, points: 100, used: 0);
    }

    [Fact]
    public async Task Transfer_confirmed_after_the_hold_expired_is_still_accepted()
    {
        await SeedAsync();
        var late = await _service.CreateOrderAsync(Order());
        (await _orders.GetByIdAsync(late.Id))!.StockReservedAt = DateTime.UtcNow.AddHours(-2);

        var paid = await _service.UpdateStatusAsync(late.Id, OrderStatus.Paid);

        Assert.Equal(OrderStatus.Paid, paid.Status);
        await AssertStateAsync(stock: 4, points: paid.PointsEarned, used: 1);
    }

    [Fact]
    public async Task Transfer_received_after_automatic_cancellation_can_be_confirmed()
    {
        await SeedAsync();
        var late = await _service.CreateOrderAsync(Order());
        (await _orders.GetByIdAsync(late.Id))!.StockReservedAt = DateTime.UtcNow.AddHours(-2);
        await _service.CreateOrderAsync(Order(promo: null, points: 0));
        Assert.Equal(OrderStatus.Cancelled, (await _orders.GetByIdAsync(late.Id))!.Status);
        await AssertStateAsync(stock: 4, points: 100, used: 0);

        var paid = await _service.UpdateStatusAsync(late.Id, OrderStatus.Paid);

        Assert.Equal(OrderStatus.Paid, paid.Status);
        await AssertStateAsync(stock: 3, points: paid.PointsEarned, used: 1);
    }

    [Fact]
    public async Task Cancelled_transfer_cannot_be_confirmed_without_stock_and_nothing_changes()
    {
        await SeedAsync(stock: 1);
        var order = await _service.CreateOrderAsync(Order());
        await _service.UpdateStatusAsync(order.Id, OrderStatus.Cancelled);
        await _products.TryAdjustStockAsync("p1", -1);

        await Assert.ThrowsAsync<ValidationException>(() => _service.UpdateStatusAsync(order.Id, OrderStatus.Paid));

        Assert.Equal(OrderStatus.Cancelled, (await _orders.GetByIdAsync(order.Id))!.Status);
        await AssertStateAsync(stock: 0, points: 100, used: 0);
    }

    [Fact]
    public async Task Cancelled_cod_order_cannot_be_confirmed()
    {
        await SeedAsync();
        var order = await _service.CreateOrderAsync(Order(method: PaymentMethod.COD));
        await _service.UpdateStatusAsync(order.Id, OrderStatus.Cancelled);

        await Assert.ThrowsAsync<ValidationException>(() => _service.UpdateStatusAsync(order.Id, OrderStatus.Paid));
    }

    [Fact]
    public async Task Invoice_with_a_product_is_not_cancelled_after_fifteen_minutes()
    {
        await SeedAsync();
        var invoice = await _service.CreateServiceInvoiceAsync(new CreateServiceInvoiceRequest(
            "A", "0901", null, null, null, null, null, [new ServiceInvoiceLineRequest(OrderItemType.Product, "p1", null, null, 1)]));
        (await _orders.GetByIdAsync(invoice.Id))!.StockReservedAt = DateTime.UtcNow.AddHours(-2);

        await _service.CreateOrderAsync(Order(promo: null, points: 0));

        Assert.Equal(OrderStatus.Pending, (await _orders.GetByIdAsync(invoice.Id))!.Status);
    }

    [Fact]
    public async Task Changing_the_promo_code_of_an_invoice_moves_the_use()
    {
        await SeedAsync();
        await _promotions.CreateAsync(new Promotion { Id = "two", Code = "TWO", Name = "Two", Type = PromotionType.FixedAmount, Value = 2000, MaxUses = 1, IsActive = true });
        ServiceInvoiceLineRequest[] lines = [new(OrderItemType.Product, "p1", null, null, 1)];
        var invoice = await _service.CreateServiceInvoiceAsync(new CreateServiceInvoiceRequest(
            "A", "0901", null, null, null, null, null, [.. lines], PromoCode: "ONE"));

        await _service.UpdateServiceInvoiceAsync(invoice.Id, new UpdateServiceInvoiceRequest(
            "A", "0901", null, null, null, null, null, [.. lines], 0, "TWO", 0));

        Assert.Equal(0, (await _promotions.GetByIdAsync("promo"))!.UsedCount);
        Assert.Equal(1, (await _promotions.GetByIdAsync("two"))!.UsedCount);
    }

    [Fact]
    public async Task Guest_orders_are_linked_only_when_staff_choose_them()
    {
        await _customers.CreateAsync(new Customer { Id = "c1", FirebaseUid = "c1", Name = "A", Phone = "0901000001" });
        await _customers.CreateAsync(new Customer { Id = "c2", FirebaseUid = "c2", Name = "B", Phone = "0901000002" });
        Order Guest(string id, string phone, OrderKind kind, string? owner = null) => new()
        {
            Id = id, Kind = kind, CustomerId = owner, CustomerName = "G", CustomerPhone = phone, TotalAmount = 50_000, Status = OrderStatus.Paid,
        };
        await _orders.CreateAsync(Guest("mine", "+84 901 000 001", OrderKind.ServiceInvoice));
        await _orders.CreateAsync(Guest("shop", "0901000001", OrderKind.Retail));
        await _orders.CreateAsync(Guest("taken", "0901000001", OrderKind.ServiceInvoice, owner: "c2"));
        await _orders.CreateAsync(Guest("other", "0909999999", OrderKind.ServiceInvoice));
        var loyalty = new LoyaltyService(_customers, new InMemoryLoyaltyRepository(_customers), _orders);
        var service = new CustomerService(_customers, loyalty, _service, new AdminRefreshTests.FakeAuthDirectory(), NullLogger<CustomerService>.Instance);

        var synced = await service.SyncAsync("c1", new SyncCustomerRequest("A", "0901000001", null));
        Assert.Equal(0, synced.LoyaltyPoints);
        Assert.Equal(["mine"], (await service.GetGuestOrdersAsync("c1", includeRetail: false)).Select(o => o.Id));
        Assert.Equal(2, (await service.GetGuestOrdersAsync("c1", includeRetail: true)).Count);

        await Assert.ThrowsAsync<ValidationException>(() =>
            service.LinkGuestOrdersAsync("c1", new LinkGuestOrdersRequest(["taken", "other", "shop"]), includeRetail: false, "admin"));

        var result = await service.LinkGuestOrdersAsync("c1", new LinkGuestOrdersRequest(["mine", "taken", "other"]), includeRetail: false, "admin");
        Assert.Equal(new LinkGuestOrdersResponse(1, 5), result);
        Assert.Equal("c2", (await _orders.GetByIdAsync("taken"))!.CustomerId);
        Assert.Null((await _orders.GetByIdAsync("other"))!.CustomerId);
    }

    [Fact]
    public async Task Points_adjustment_records_what_was_really_taken()
    {
        await _customers.CreateAsync(new Customer { Id = "c1", FirebaseUid = "c1", Name = "A", Phone = "0901", LoyaltyPoints = 30 });
        var loyalty = new LoyaltyService(_customers, new InMemoryLoyaltyRepository(_customers), _orders);

        await loyalty.AdjustPointsAsync("c1", -50, "x");

        Assert.Equal(0, (await _customers.GetByIdAsync("c1"))!.LoyaltyPoints);
        Assert.Equal(-30, Assert.Single(await loyalty.GetHistoryAsync("c1")).Points);
    }
}
