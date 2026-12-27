using TrangTranHair.Application.Common;
using TrangTranHair.Application.DTOs;
using TrangTranHair.Application.Exceptions;
using TrangTranHair.Application.Interfaces;
using TrangTranHair.Domain.Entities;
using TrangTranHair.Domain.Enums;

namespace TrangTranHair.Application.Services;

public sealed class LoyaltyService(
    ICustomerRepository customerRepository,
    ILoyaltyRepository loyaltyRepository,
    IOrderRepository orderRepository) : ILoyaltyService
{
    public const int PointsPerTenThousandVnd = 1;
    public const int RedeemRatePoints = 100;
    public const decimal RedeemRateValueVnd = 10_000m;

    public LoyaltySummaryResponse GetRules() =>
        new(0, 0, PointsPerTenThousandVnd, RedeemRatePoints, RedeemRateValueVnd);

    public async Task<LoyaltySummaryResponse> GetSummaryAsync(string customerId, CancellationToken cancellationToken = default)
    {
        await SyncMissedEarnsForCustomerAsync(customerId, cancellationToken);

        var customer = await customerRepository.GetByIdAsync(customerId, cancellationToken)
            ?? throw new NotFoundException("Customer not found.");

        return new LoyaltySummaryResponse(
            customer.LoyaltyPoints,
            customer.TotalSpent,
            PointsPerTenThousandVnd,
            RedeemRatePoints,
            RedeemRateValueVnd);
    }

    public async Task<IReadOnlyList<LoyaltyTransactionResponse>> GetHistoryAsync(string customerId, CancellationToken cancellationToken = default)
    {
        await SyncMissedEarnsForCustomerAsync(customerId, cancellationToken);

        var transactions = await loyaltyRepository.GetByCustomerIdAsync(customerId, cancellationToken);
        return transactions
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new LoyaltyTransactionResponse(t.Id, t.Type, t.Points, t.Description, t.OrderId, t.CreatedAt))
            .ToList();
    }

    public async Task<int> SyncMissedEarnsForCustomerAsync(string customerId, CancellationToken cancellationToken = default)
    {
        var customer = await ResolveCustomerAsync(customerId, cancellationToken);
        if (customer is null) return 0;

        // Only orders already tied to this account. A phone number is not proof of ownership:
        // orders placed without an account are linked by staff (see CustomerService.LinkGuestOrdersAsync).
        var paidOrders = await GetPaidOrdersForCustomerAsync(customer, cancellationToken);
        if (paidOrders.Count == 0) return 0;

        var counted = (await loyaltyRepository.GetByCustomerIdAsync(customer.Id, cancellationToken))
            .Where(t => t.Type == LoyaltyTransactionType.Earn)
            .Select(t => t.OrderId)
            .ToHashSet();
        var synced = 0;

        foreach (var order in paidOrders.Where(o => !counted.Contains(o.Id)))
        {
            if (await EarnPointsForOrderAsync(customer.Id, order.Id, order.TotalAmount, cancellationToken))
                synced++;
        }

        return synced;
    }

    public async Task<int> RedeemPointsAsync(string customerId, int points, string orderId, CancellationToken cancellationToken = default)
    {
        if (points <= 0) return 0;

        if (points % RedeemRatePoints != 0)
            throw new ValidationException("pointsToRedeem", $"Điểm đổi phải chia hết cho {RedeemRatePoints}.");

        var result = await loyaltyRepository.ApplyAsync(new LoyaltyTransaction
        {
            CustomerId = customerId,
            OrderId = orderId,
            Type = LoyaltyTransactionType.Redeem,
            Points = -points,
            Description = $"Đổi {points} điểm cho đơn {orderId}",
        }, cancellationToken: cancellationToken);

        return result switch
        {
            LoyaltyApplyResult.CustomerNotFound => throw new NotFoundException("Customer not found."),
            LoyaltyApplyResult.InsufficientPoints => throw new ValidationException("pointsToRedeem", "Không đủ điểm tích lũy."),
            _ => points,
        };
    }

    public async Task<bool> EarnPointsForOrderAsync(string customerId, string orderId, decimal paidAmount, CancellationToken cancellationToken = default)
    {
        var points = CalculateEarnPoints(paidAmount);
        if (points <= 0) return false;

        // Entries written before ids became predictable are only found by this query.
        if (await loyaltyRepository.GetEarnByOrderIdAsync(orderId, cancellationToken) is not null)
            return false;

        var customer = await ResolveCustomerAsync(customerId, cancellationToken);
        if (customer is null) return false;

        return await loyaltyRepository.ApplyAsync(new LoyaltyTransaction
        {
            // One id per order: confirming twice at the same moment still counts once.
            Id = $"earn-{orderId}",
            CustomerId = customer.Id,
            OrderId = orderId,
            Type = LoyaltyTransactionType.Earn,
            Points = points,
            Description = $"Tích {points} điểm từ đơn đã thanh toán",
        }, paidAmount, cancellationToken: cancellationToken) == LoyaltyApplyResult.Applied;
    }

    public async Task RefundRedeemedPointsAsync(string customerId, int points, string orderId, CancellationToken cancellationToken = default)
    {
        if (points <= 0) return;

        // A deleted customer has nothing to refund; the order must still be cancellable.
        await loyaltyRepository.ApplyAsync(new LoyaltyTransaction
        {
            CustomerId = customerId,
            OrderId = orderId,
            Type = LoyaltyTransactionType.Adjust,
            Points = points,
            Description = $"Hoàn {points} điểm — đơn {orderId} đã hủy",
        }, cancellationToken: cancellationToken);
    }

    public async Task AdjustPointsAsync(string customerId, int points, string description, CancellationToken cancellationToken = default)
    {
        var result = await loyaltyRepository.ApplyAsync(new LoyaltyTransaction
        {
            CustomerId = customerId,
            Type = LoyaltyTransactionType.Adjust,
            Points = points,
            Description = description,
        }, floorAtZero: true, cancellationToken: cancellationToken);

        if (result == LoyaltyApplyResult.CustomerNotFound)
            throw new NotFoundException("Customer not found.");
    }

    public int CalculateRedeemDiscount(int points) =>
        (points / RedeemRatePoints) * (int)RedeemRateValueVnd;

    public int CalculateMaxRedeemablePoints(int availablePoints, decimal subtotalAfterPromo)
    {
        var maxBySubtotal = (int)(subtotalAfterPromo / RedeemRateValueVnd) * RedeemRatePoints;
        var capped = Math.Min(availablePoints, maxBySubtotal);
        return capped - (capped % RedeemRatePoints);
    }

    public int CalculateEarnPoints(decimal paidAmount) =>
        (int)(paidAmount / 10_000m) * PointsPerTenThousandVnd;

    private async Task<Customer?> ResolveCustomerAsync(string customerId, CancellationToken cancellationToken)
    {
        return await customerRepository.GetByIdAsync(customerId, cancellationToken)
            ?? await customerRepository.GetByFirebaseUidAsync(customerId, cancellationToken);
    }

    private async Task<IReadOnlyList<Order>> GetPaidOrdersForCustomerAsync(Customer customer, CancellationToken cancellationToken)
    {
        var orders = await orderRepository.GetAllAsync(OrderStatus.Paid, customerId: customer.Id, cancellationToken: cancellationToken);
        if (string.IsNullOrWhiteSpace(customer.FirebaseUid) || customer.FirebaseUid == customer.Id)
            return orders;

        var byUid = await orderRepository.GetAllAsync(OrderStatus.Paid, customerId: customer.FirebaseUid, cancellationToken: cancellationToken);
        return orders.Concat(byUid).ToList();
    }
}
