using ProductInventorySystem.DAL.Entities;

namespace ProductInventorySystem.BLL.ViewModels
{
    public class ProductListViewModel
    {
        public IEnumerable<ProductDisplayViewModel> Products { get; set; } = Enumerable.Empty<ProductDisplayViewModel>();
        public string? SearchTerm { get; set; }
        public ProductCategory? SelectedCategory { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public int PageSize { get; set; } = 10;

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
