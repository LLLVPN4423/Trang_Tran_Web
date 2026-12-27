using Google.Cloud.Firestore;

namespace TrangTranHair.Infrastructure.Persistence.Firestore;

internal static class FirestoreTransactions
{
    /// <summary>The default of 5 attempts gives up when several people change the same record at once.</summary>
    public static readonly TransactionOptions Options = TransactionOptions.ForMaxAttempts(15);

    /// <summary>Saves the listed fields, retrying while another transaction holds the document.</summary>
    public static Task SetFieldsAsync(this FirestoreDb db, DocumentReference reference, object document, SetOptions fields, CancellationToken cancellationToken) =>
        db.RunTransactionAsync(transaction =>
        {
            transaction.Set(reference, document, fields);
            return Task.CompletedTask;
        }, Options, cancellationToken);
}
