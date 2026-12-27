using TrangTranHair.Domain.Entities;

namespace TrangTranHair.Application.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default);
    Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>Atomically adds <paramref name="delta"/> to stock. False when the product is missing or stock would go below zero.</summary>
    Task<bool> TryAdjustStockAsync(string id, int delta, CancellationToken cancellationToken = default);
}
