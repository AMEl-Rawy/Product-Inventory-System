using ProductInventorySystem.BLL.ViewModels;
using ProductInventorySystem.DAL.Entities;

namespace ProductInventorySystem.BLL.Mapping
{
    public static class ProductMapper
    {
        public static ProductDisplayViewModel ToDisplayViewModel(Product product)
        {
            return new ProductDisplayViewModel
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                Category = product.Category,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt,
                ExpiryDate = product.ExpiryDate
            };
        }

        public static ProductViewModel ToViewModel(Product product)
        {
            return new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                Category = product.Category,
                ExpiryDate = product.ExpiryDate
            };
        }

        public static Product ToEntity(ProductViewModel viewModel)
        {
            return new Product
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                SKU = viewModel.SKU,
                Description = viewModel.Description,
                Price = viewModel.Price,
                StockQuantity = viewModel.StockQuantity,
                Category = viewModel.Category,
                ExpiryDate = viewModel.ExpiryDate
            };
        }

        public static void UpdateEntity(Product product, ProductViewModel viewModel)
        {
            product.Name = viewModel.Name;
            product.SKU = viewModel.SKU;
            product.Description = viewModel.Description;
            product.Price = viewModel.Price;
            product.StockQuantity = viewModel.StockQuantity;
            product.Category = viewModel.Category;
            product.ExpiryDate = viewModel.ExpiryDate;
        }
    }
}
