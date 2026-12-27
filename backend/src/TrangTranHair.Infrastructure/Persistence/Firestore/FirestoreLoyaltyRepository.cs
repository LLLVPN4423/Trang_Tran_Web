using Google.Cloud.Firestore;
using TrangTranHair.Application.Interfaces;
using TrangTranHair.Domain.Entities;
using TrangTranHair.Domain.Enums;

namespace TrangTranHair.Infrastructure.Persistence.Firestore;

public sealed class FirestoreLoyaltyRepository(FirestoreDb db) : ILoyaltyRepository
{
    private CollectionReference Collection => db.Collection("loyaltyTransactions");

    public async Task<IReadOnlyList<LoyaltyTransaction>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken = default)
    {
        var query = Collection.WhereEqualTo("CustomerId", customerId);
        var snapshot = await query.GetSnapshotAsync(cancellationToken);
        return snapshot.Documents
            .Select(d => MapFrom(d.ConvertTo<LoyaltyTransactionDocument>()))
            .OrderByDescending(t => t.CreatedAt)
            .ToList();
    }

    public async Task<LoyaltyTransaction?> GetEarnByOrderIdAsync(string orderId, CancellationToken cancellationToken = default)
    {
        var query = Collection
            .WhereEqualTo("OrderId", orderId)
            .WhereEqualTo("Type", LoyaltyTransactionType.Earn.ToString())
            .Limit(1);
        var snapshot = await query.GetSnapshotAsync(cancellationToken);
        var doc = snapshot.Documents.FirstOrDefault();
        return doc is null ? null : MapFrom(doc.ConvertTo<LoyaltyTransactionDocument>());
    }

    public Task<LoyaltyApplyResult> ApplyAsync(LoyaltyTransaction transaction, decimal spentDelta = 0, bool floorAtZero = false, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(transaction.Id))
            transaction.Id = Guid.NewGuid().ToString();

        transaction.CreatedAt = DateTime.UtcNow;
        var requested = transaction.Points;
        var entry = Collection.Document(transaction.Id);
        var customer = db.Collection("customers").Document(transaction.CustomerId);

        return db.RunTransactionAsync(async tx =>
        {
            var customerSnapshot = await tx.GetSnapshotAsync(customer, cancellationToken);
            if (!customerSnapshot.Exists) return LoyaltyApplyResult.CustomerNotFound;
            if ((await tx.GetSnapshotAsync(entry, cancellationToken)).Exists) return LoyaltyApplyResult.AlreadyApplied;

            var current = customerSnapshot.ConvertTo<CustomerDocument>();
            var balance = current.LoyaltyPoints + requested;
            if (balance < 0 && !floorAtZero) return LoyaltyApplyResult.InsufficientPoints;

            balance = Math.Max(0, balance);
            transaction.Points = balance - current.LoyaltyPoints;
            tx.Update(customer, new Dictionary<string, object>
            {
                [nameof(CustomerDocument.LoyaltyPoints)] = balance,
                [nameof(CustomerDocument.TotalSpent)] = current.TotalSpent + (double)spentDelta,
                [nameof(CustomerDocument.UpdatedAt)] = FirestoreMapper.ToTimestamp(transaction.CreatedAt),
            });
            tx.Create(entry, MapTo(transaction));
            return LoyaltyApplyResult.Applied;
        }, FirestoreTransactions.Options, cancellationToken);
    }

    private static LoyaltyTransaction MapFrom(LoyaltyTransactionDocument doc) =>
        new()
        {
            Id = doc.Id,
            CustomerId = doc.CustomerId,
            OrderId = doc.OrderId,
            Type = Enum.Parse<LoyaltyTransactionType>(doc.Type),
            Points = doc.Points,
            Description = doc.Description,
            CreatedAt = FirestoreMapper.FromTimestamp(doc.CreatedAt),
            UpdatedAt = FirestoreMapper.FromTimestamp(doc.UpdatedAt),
        };

    private static LoyaltyTransactionDocument MapTo(LoyaltyTransaction transaction) =>
        new()
        {
            Id = transaction.Id,
            CustomerId = transaction.CustomerId,
            OrderId = transaction.OrderId,
            Type = transaction.Type.ToString(),
            Points = transaction.Points,
            Description = transaction.Description,
            CreatedAt = FirestoreMapper.ToTimestamp(transaction.CreatedAt),
            UpdatedAt = transaction.UpdatedAt is null ? null : FirestoreMapper.ToTimestamp(transaction.UpdatedAt.Value),
        };
}

[FirestoreData]
internal sealed class LoyaltyTransactionDocument
{
    [FirestoreDocumentId]
    public string Id { get; set; } = string.Empty;

    [FirestoreProperty]
    public string CustomerId { get; set; } = string.Empty;

    [FirestoreProperty]
    public string? OrderId { get; set; }

    [FirestoreProperty]
    public string Type { get; set; } = LoyaltyTransactionType.Earn.ToString();

    [FirestoreProperty]
    public int Points { get; set; }

    [FirestoreProperty]
    public string Description { get; set; } = string.Empty;

    [FirestoreProperty]
    public Timestamp CreatedAt { get; set; }

    [FirestoreProperty]
    public Timestamp? UpdatedAt { get; set; }
}
