using ProductInventorySystem.BLL.ViewModels;
using ProductInventorySystem.DAL.Entities;

namespace ProductInventorySystem.BLL.Services
{
    public interface IProductService
    {
        Task<ProductListViewModel> GetAllProductsAsync(
            string? searchTerm = null,
            ProductCategory? category = null,
            int page = 1,
            int pageSize = 10);
        Task<ProductDisplayViewModel?> GetProductByIdAsync(int id);
        Task<ProductViewModel?> GetProductForEditAsync(int id);
        Task<(bool Success, Dictionary<string, string> Errors)> CreateProductAsync(ProductViewModel viewModel);
        Task<(bool Success, Dictionary<string, string> Errors)> UpdateProductAsync(ProductViewModel viewModel);
        Task<bool> SoftDeleteAsync(int id);
        Task<IEnumerable<ProductDisplayViewModel>> GetLowStockProductsAsync(int threshold = 5);
        Task<RestockViewModel?> GetRestockViewModelAsync(int id);
        Task<(bool Success, string? Error)> RestockAsync(int productId, int quantity);
    }
}
