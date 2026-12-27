using TrangTranHair.Domain.Entities;
using TrangTranHair.Domain.Enums;

namespace TrangTranHair.Application.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<Customer?> GetByFirebaseUidAsync(string firebaseUid, CancellationToken cancellationToken = default);
    Task<Customer> CreateAsync(Customer customer, CancellationToken cancellationToken = default);
    /// <summary>Saves profile fields only. Points and total spent change through <see cref="ILoyaltyRepository.ApplyAsync"/>.</summary>
    Task<Customer> UpdateAsync(Customer customer, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<long> CountAsync(CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}

public interface IPromotionRepository
{
    Task<Promotion?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<Promotion?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Promotion>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Promotion> CreateAsync(Promotion promotion, CancellationToken cancellationToken = default);
    /// <summary>Saves everything except the usage count, which changes through <see cref="TryAdjustUsageAsync"/>.</summary>
    Task<Promotion> UpdateAsync(Promotion promotion, CancellationToken cancellationToken = default);

    /// <summary>Atomically changes the usage count (never below zero). False when missing, or when the limit is reached and enforced.</summary>
    Task<bool> TryAdjustUsageAsync(string id, int delta, bool enforceLimit, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}

public enum LoyaltyApplyResult
{
    Applied,
    AlreadyApplied,
    CustomerNotFound,
    InsufficientPoints,
}

public interface ILoyaltyRepository
{
    Task<IReadOnlyList<LoyaltyTransaction>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken = default);
    Task<LoyaltyTransaction?> GetEarnByOrderIdAsync(string orderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically changes the customer's points and writes the matching history entry.
    /// A transaction with a preset id is applied at most once.
    /// </summary>
    /// <param name="floorAtZero">Stop at zero instead of refusing when points would go negative.</param>
    Task<LoyaltyApplyResult> ApplyAsync(LoyaltyTransaction transaction, decimal spentDelta = 0, bool floorAtZero = false, CancellationToken cancellationToken = default);
}

public interface ICurrentUserService
{
    string? UserId { get; }
    bool IsAuthenticated { get; }
}
