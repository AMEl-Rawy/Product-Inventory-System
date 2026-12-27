using ProductInventorySystem.BLL.Mapping;
using ProductInventorySystem.BLL.ViewModels;
using ProductInventorySystem.DAL.Entities;
using ProductInventorySystem.DAL.Repositories;

namespace ProductInventorySystem.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductListViewModel> GetAllProductsAsync(
            string? searchTerm = null,
            ProductCategory? category = null,
            int page = 1,
            int pageSize = 10)
        {
            var (products, totalCount) = await _repository.GetAllAsync(searchTerm, category, page, pageSize);

            return new ProductListViewModel
            {
                Products = products.Select(ProductMapper.ToDisplayViewModel),
                SearchTerm = searchTerm,
                SelectedCategory = category,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        public async Task<ProductDisplayViewModel?> GetProductByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return null;
            return ProductMapper.ToDisplayViewModel(product);
        }

        public async Task<ProductViewModel?> GetProductForEditAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return null;
            return ProductMapper.ToViewModel(product);
        }

        public async Task<(bool Success, Dictionary<string, string> Errors)> CreateProductAsync(ProductViewModel viewModel)
        {
            var errors = await ValidateProductAsync(viewModel);
            if (errors.Count > 0)
                return (false, errors);

            var product = ProductMapper.ToEntity(viewModel);
            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();
            return (true, errors);
        }

        public async Task<(bool Success, Dictionary<string, string> Errors)> UpdateProductAsync(ProductViewModel viewModel)
        {
            var errors = await ValidateProductAsync(viewModel, isUpdate: true);
            if (errors.Count > 0)
                return (false, errors);

            var existingProduct = await _repository.GetByIdAsync(viewModel.Id);
            if (existingProduct == null)
            {
                errors.Add("", "Product not found.");
                return (false, errors);
            }

            ProductMapper.UpdateEntity(existingProduct, viewModel);
            await _repository.UpdateAsync(existingProduct);
            await _repository.SaveChangesAsync();
            return (true, errors);
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return false;

            product.IsActive = false;
            await _repository.UpdateAsync(product);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductDisplayViewModel>> GetLowStockProductsAsync(int threshold = 5)
        {
            var products = await _repository.GetLowStockAsync(threshold);
            return products.Select(ProductMapper.ToDisplayViewModel);
        }

        public async Task<RestockViewModel?> GetRestockViewModelAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return null;

            return new RestockViewModel
            {
                ProductId = product.Id,
                ProductName = product.Name,
                CurrentStock = product.StockQuantity
            };
        }

        public async Task<(bool Success, string? Error)> RestockAsync(int productId, int quantity)
        {
            if (quantity <= 0)
                return (false, "Quantity to add must be greater than 0.");

            var product = await _repository.GetByIdAsync(productId);
            if (product == null)
                return (false, "Product not found.");

            product.StockQuantity += quantity;
            await _repository.UpdateAsync(product);
            await _repository.SaveChangesAsync();
            return (true, null);
        }

        private async Task<Dictionary<string, string>> ValidateProductAsync(ProductViewModel viewModel, bool isUpdate = false)
        {
            var errors = new Dictionary<string, string>();

            // SKU uniqueness check
            int? excludeId = isUpdate ? viewModel.Id : null;
            if (await _repository.SKUExistsAsync(viewModel.SKU, excludeId))
            {
                errors.Add("SKU", "A product with this SKU already exists.");
            }

            // Business Rule: Grocery products must have an expiry date
            if (viewModel.Category == ProductCategory.Grocery && !viewModel.ExpiryDate.HasValue)
            {
                errors.Add("ExpiryDate", "Expiry date is required for Grocery products.");
            }

            // Expiry date cannot be in the past
            if (viewModel.ExpiryDate.HasValue && viewModel.ExpiryDate.Value.Date < DateTime.Today)
            {
                errors.Add("ExpiryDate", "Expiry date cannot be in the past.");
            }

            // Price must be greater than 0
            if (viewModel.Price <= 0)
            {
                errors.Add("Price", "Price must be greater than 0.");
            }

            // Stock quantity cannot be negative
            if (viewModel.StockQuantity < 0)
            {
                errors.Add("StockQuantity", "Stock quantity cannot be negative.");
            }

            return errors;
        }
    }
}
