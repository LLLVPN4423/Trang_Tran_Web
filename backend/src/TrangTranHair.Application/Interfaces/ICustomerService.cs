using TrangTranHair.Application.DTOs;
using TrangTranHair.Domain.Enums;

namespace TrangTranHair.Application.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponse> SyncAsync(string firebaseUid, SyncCustomerRequest request, CancellationToken cancellationToken = default);
    Task<CustomerResponse> GetMeAsync(string firebaseUid, CancellationToken cancellationToken = default);
    Task<CustomerResponse> UpdateMeAsync(string firebaseUid, UpdateCustomerRequest request, CancellationToken cancellationToken = default);
    /// <param name="syncWithAuth">Reconcile with Firebase Authentication first (slow; only the Customers page needs it).</param>
    Task<IReadOnlyList<CustomerResponse>> ListAsync(bool syncWithAuth, CancellationToken cancellationToken = default);
    Task<long> CountAsync(CancellationToken cancellationToken = default);
    Task<CustomerResponse> CreateByAdminAsync(AdminCustomerRequest request, CancellationToken cancellationToken = default);
    /// <param name="callerIsPlatformAdmin">Only Platform Admin may edit accounts that have admin rights.</param>
    Task<CustomerResponse> UpdateByAdminAsync(string id, AdminCustomerRequest request, bool callerIsPlatformAdmin, CancellationToken cancellationToken = default);
    Task DeleteByAdminAsync(string id, CancellationToken cancellationToken = default);
    /// <summary>Orders placed without an account under this customer's phone number. Staff confirm who owns them before linking.</summary>
    Task<IReadOnlyList<GuestOrderResponse>> GetGuestOrdersAsync(string id, bool includeRetail, CancellationToken cancellationToken = default);
    Task<LinkGuestOrdersResponse> LinkGuestOrdersAsync(string id, LinkGuestOrdersRequest request, bool includeRetail, string? adminUid, CancellationToken cancellationToken = default);
}

public interface IPromotionService
{
    Task<IReadOnlyList<PromotionResponse>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PromotionResponse>> ListActiveAsync(CancellationToken cancellationToken = default);
    Task<PromotionResponse> GetAsync(string id, CancellationToken cancellationToken = default);
    Task<PromotionResponse> CreateAsync(CreatePromotionRequest request, CancellationToken cancellationToken = default);
    Task<PromotionResponse> UpdateAsync(string id, UpdatePromotionRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
    /// <param name="alreadyCounted">The order being edited has already used this code once.</param>
    Task<ValidatePromotionResponse> ValidateAsync(string code, decimal subtotalAmount, CancellationToken cancellationToken = default, bool alreadyCounted = false);
    /// <summary>Counts one use of the code. Refuses when the limit is reached, unless <paramref name="enforceLimit"/> is false.</summary>
    Task ApplyUsageAsync(string code, bool enforceLimit = true, CancellationToken cancellationToken = default);
    /// <summary>Gives back one use after an order fails or is cancelled.</summary>
    Task ReleaseUsageAsync(string code, CancellationToken cancellationToken = default);
}

public interface ILoyaltyService
{
    LoyaltySummaryResponse GetRules();
    Task<LoyaltySummaryResponse> GetSummaryAsync(string customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LoyaltyTransactionResponse>> GetHistoryAsync(string customerId, CancellationToken cancellationToken = default);
    Task<int> RedeemPointsAsync(string customerId, int points, string orderId, CancellationToken cancellationToken = default);
    /// <returns>False when nothing was added (already counted, no points, or customer deleted).</returns>
    Task<bool> EarnPointsForOrderAsync(string customerId, string orderId, decimal paidAmount, CancellationToken cancellationToken = default);
    Task<int> SyncMissedEarnsForCustomerAsync(string customerId, CancellationToken cancellationToken = default);
    Task RefundRedeemedPointsAsync(string customerId, int points, string orderId, CancellationToken cancellationToken = default);
    Task AdjustPointsAsync(string customerId, int points, string description, CancellationToken cancellationToken = default);
    int CalculateRedeemDiscount(int points);
    int CalculateMaxRedeemablePoints(int availablePoints, decimal subtotalAfterPromo);
    int CalculateEarnPoints(decimal paidAmount);
}
