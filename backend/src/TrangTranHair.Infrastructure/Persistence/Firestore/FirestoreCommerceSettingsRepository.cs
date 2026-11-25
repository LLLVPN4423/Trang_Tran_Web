using Google.Cloud.Firestore;
using TrangTranHair.Application.Interfaces;

namespace TrangTranHair.Infrastructure.Persistence.Firestore;

public sealed class FirestoreCommerceSettingsRepository(FirestoreDb db) : ICommerceSettingsRepository
{
    private const string DocId = "commerce";

    private DocumentReference Document => db.Collection("siteSettings").Document(DocId);

    public async Task<bool> GetRetailOrderingOnlineAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await Document.GetSnapshotAsync(cancellationToken);
        if (!snapshot.Exists) return false;

        if (snapshot.TryGetValue(nameof(CommerceSettingsDocument.RetailOrderingOnline), out bool value))
            return value;

        return false;
    }

    public Task SetRetailOrderingOnlineAsync(bool enabled, CancellationToken cancellationToken = default) =>
        Document.SetAsync(
            new CommerceSettingsDocument { RetailOrderingOnline = enabled },
            cancellationToken: cancellationToken);

    [FirestoreData]
    private sealed class CommerceSettingsDocument
    {
        [FirestoreProperty]
        public bool RetailOrderingOnline { get; set; }
    }
}