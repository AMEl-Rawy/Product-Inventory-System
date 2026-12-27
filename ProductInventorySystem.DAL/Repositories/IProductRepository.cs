using ProductInventorySystem.DAL.Entities;

namespace ProductInventorySystem.DAL.Repositories
{
    public interface IProductRepository
    {
        Task<(IEnumerable<Product> Products, int TotalCount)> GetAllAsync(
            string? searchTerm = null,
            ProductCategory? category = null,
            int page = 1,
            int pageSize = 10);
        Task<Product?> GetByIdAsync(int id);
        Task<Product?> GetBySKUAsync(string sku);
        Task<IEnumerable<Product>> GetLowStockAsync(int threshold = 5);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task<bool> SKUExistsAsync(string sku, int? excludeId = null);
        Task SaveChangesAsync();
    }
}
