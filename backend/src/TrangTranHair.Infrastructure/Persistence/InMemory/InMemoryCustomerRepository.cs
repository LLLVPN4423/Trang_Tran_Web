using System.Collections.Concurrent;
using TrangTranHair.Application.Interfaces;
using TrangTranHair.Domain.Entities;
using TrangTranHair.Domain.Enums;

namespace TrangTranHair.Infrastructure.Persistence.InMemory;

public sealed class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly ConcurrentDictionary<string, Customer> _store = new();

    public Task<Customer?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(id, out var customer);
        return Task.FromResult(customer);
    }

    public Task<Customer?> GetByFirebaseUidAsync(string firebaseUid, CancellationToken cancellationToken = default)
    {
        var customer = _store.Values.FirstOrDefault(c => c.FirebaseUid == firebaseUid);
        return Task.FromResult(customer);
    }

    public Task<Customer> CreateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(customer.Id))
            customer.Id = customer.FirebaseUid;

        customer.CreatedAt = DateTime.UtcNow;
        _store[customer.Id] = customer;
        return Task.FromResult(customer);
    }

    public Task<Customer> UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        customer.UpdatedAt = DateTime.UtcNow;
        _store[customer.Id] = customer;
        return Task.FromResult(customer);
    }

    public Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Customer>>(_store.Values.OrderBy(c => c.Name).ToList());

    public Task<long> CountAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult((long)_store.Count);

    public Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        _store.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}

public sealed class InMemoryPromotionRepository : IPromotionRepository
{
    private readonly ConcurrentDictionary<string, Promotion> _store = new();

    public Task<Promotion?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(id, out var promotion);
        return Task.FromResult(promotion);
    }

    public Task<Promotion?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var promotion = _store.Values.FirstOrDefault(p =>
            p.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(promotion);
    }

    public Task<IReadOnlyList<Promotion>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Promotion>>(_store.Values.OrderBy(p => p.Code).ToList());

    public Task<Promotion> CreateAsync(Promotion promotion, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(promotion.Id))
            promotion.Id = Guid.NewGuid().ToString();

        promotion.Code = promotion.Code.ToUpperInvariant();
        promotion.CreatedAt = DateTime.UtcNow;
        _store[promotion.Id] = promotion;
        return Task.FromResult(promotion);
    }

    public Task<Promotion> UpdateAsync(Promotion promotion, CancellationToken cancellationToken = default)
    {
        promotion.UpdatedAt = DateTime.UtcNow;
        _store[promotion.Id] = promotion;
        return Task.FromResult(promotion);
    }

    public Task<bool> TryAdjustUsageAsync(string id, int delta, bool enforceLimit, CancellationToken cancellationToken = default)
    {
        if (!_store.TryGetValue(id, out var promotion)) return Task.FromResult(false);

        lock (promotion)
        {
            var used = Math.Max(0, promotion.UsedCount + delta);
            if (enforceLimit && delta > 0 && promotion.MaxUses is not null && used > promotion.MaxUses) return Task.FromResult(false);
            promotion.UsedCount = used;
            return Task.FromResult(true);
        }
    }

    public Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        _store.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}

public sealed class InMemoryLoyaltyRepository(ICustomerRepository customers) : ILoyaltyRepository
{
    private readonly ConcurrentDictionary<string, LoyaltyTransaction> _store = new();

    public Task<IReadOnlyList<LoyaltyTransaction>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken = default)
    {
        var items = _store.Values
            .Where(t => t.CustomerId == customerId)
            .OrderByDescending(t => t.CreatedAt)
            .ToList();
        return Task.FromResult<IReadOnlyList<LoyaltyTransaction>>(items);
    }

    public Task<LoyaltyTransaction?> GetEarnByOrderIdAsync(string orderId, CancellationToken cancellationToken = default)
    {
        var tx = _store.Values.FirstOrDefault(t =>
            t.OrderId == orderId && t.Type == LoyaltyTransactionType.Earn);
        return Task.FromResult(tx);
    }

    public async Task<LoyaltyApplyResult> ApplyAsync(LoyaltyTransaction transaction, decimal spentDelta = 0, bool floorAtZero = false, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(transaction.Id))
            transaction.Id = Guid.NewGuid().ToString();

        var customer = await customers.GetByIdAsync(transaction.CustomerId, cancellationToken);
        if (customer is null) return LoyaltyApplyResult.CustomerNotFound;

        lock (_store)
        {
            if (_store.ContainsKey(transaction.Id)) return LoyaltyApplyResult.AlreadyApplied;

            var balance = customer.LoyaltyPoints + transaction.Points;
            if (balance < 0 && !floorAtZero) return LoyaltyApplyResult.InsufficientPoints;

            balance = Math.Max(0, balance);
            transaction.Points = balance - customer.LoyaltyPoints;
            transaction.CreatedAt = DateTime.UtcNow;
            customer.LoyaltyPoints = balance;
            customer.TotalSpent += spentDelta;
            customer.UpdatedAt = transaction.CreatedAt;
            _store[transaction.Id] = transaction;
            return LoyaltyApplyResult.Applied;
        }
    }
}
