using ECommerce.Core.Entities;

namespace ECommerce.Core.Interfaces;

public interface IProductRepository  // Asegurar que sea public
{
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product> AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task UpdateStockAsync(int productId, int quantity);
}