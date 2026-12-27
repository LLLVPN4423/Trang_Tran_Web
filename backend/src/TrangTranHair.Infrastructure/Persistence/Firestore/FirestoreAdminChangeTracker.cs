using Google.Cloud.Firestore;
using TrangTranHair.Application.Interfaces;

namespace TrangTranHair.Infrastructure.Persistence.Firestore;

/// <summary>
/// Read-only, so the booking and invoice write paths stay untouched. New bookings and orders are
/// detected by count, not CreatedAt: a server with a fast clock would otherwise hide later ones.
/// Costs about 5 document reads per call.
/// </summary>
public sealed class FirestoreAdminChangeTracker(FirestoreDb db) : IAdminChangeTracker
{
    public async Task<string> GetVersionAsync(CancellationToken cancellationToken = default)
    {
        var parts = await Task.WhenAll(
            CountAsync("appointments", cancellationToken),
            LatestAsync("appointments", "UpdatedAt", cancellationToken),
            CountAsync("orders", cancellationToken),
            LatestAsync("orders", "UpdatedAt", cancellationToken),
            CountAsync("customers", cancellationToken));

        return string.Join('|', parts);
    }

    private async Task<string> CountAsync(string collection, CancellationToken cancellationToken)
    {
        var snapshot = await db.Collection(collection).Count().GetSnapshotAsync(cancellationToken);
        return (snapshot.Count ?? 0).ToString();
    }

    private async Task<string> LatestAsync(string collection, string field, CancellationToken cancellationToken)
    {
        var snapshot = await db.Collection(collection)
            .OrderByDescending(field)
            .Limit(1)
            .Select(field)
            .GetSnapshotAsync(cancellationToken);

        var doc = snapshot.Documents.FirstOrDefault();
        return doc is not null && doc.TryGetValue(field, out object? value) && value is not null
            ? $"{doc.Id}@{value}"
            : "-";
    }
}
