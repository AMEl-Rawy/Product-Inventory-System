using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductInventorySystem.BLL.Services;
using ProductInventorySystem.BLL.ViewModels;
using ProductInventorySystem.DAL.Entities;

namespace ProductInventorySystem.PL.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: Products
        public async Task<IActionResult> Index(string? searchTerm, ProductCategory? category, int page = 1, int pageSize = 10)
        {
            var model = await _productService.GetAllProductsAsync(searchTerm, category, page, pageSize);
            ViewBag.Categories = GetCategorySelectList(category);
            return View(model);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            ViewBag.Categories = GetCategorySelectList();
            return View(new ProductViewModel());
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = GetCategorySelectList(viewModel.Category);
                return View(viewModel);
            }

            var (success, errors) = await _productService.CreateProductAsync(viewModel);

            if (!success)
            {
                foreach (var error in errors)
                {
                    ModelState.AddModelError(error.Key, error.Value);
                }
                ViewBag.Categories = GetCategorySelectList(viewModel.Category);
                return View(viewModel);
            }

            TempData["SuccessMessage"] = "Product created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var viewModel = await _productService.GetProductForEditAsync(id);
            if (viewModel == null) return NotFound();

            ViewBag.Categories = GetCategorySelectList(viewModel.Category);
            return View(viewModel);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductViewModel viewModel)
        {
            if (id != viewModel.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = GetCategorySelectList(viewModel.Category);
                return View(viewModel);
            }

            var (success, errors) = await _productService.UpdateProductAsync(viewModel);

            if (!success)
            {
                foreach (var error in errors)
                {
                    ModelState.AddModelError(error.Key, error.Value);
                }
                ViewBag.Categories = GetCategorySelectList(viewModel.Category);
                return View(viewModel);
            }

            TempData["SuccessMessage"] = "Product updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _productService.SoftDeleteAsync(id);
            if (!result) return NotFound();

            TempData["SuccessMessage"] = "Product deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Products/LowStock
        public async Task<IActionResult> LowStock()
        {
            var products = await _productService.GetLowStockProductsAsync();
            return View(products);
        }

        // GET: Products/Restock/5
        public async Task<IActionResult> Restock(int id)
        {
            var model = await _productService.GetRestockViewModelAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }

        // POST: Products/Restock/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restock(RestockViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var (success, error) = await _productService.RestockAsync(viewModel.ProductId, viewModel.QuantityToAdd);

            if (!success)
            {
                ModelState.AddModelError("", error ?? "An error occurred.");
                return View(viewModel);
            }

            TempData["SuccessMessage"] = $"Successfully added {viewModel.QuantityToAdd} units to {viewModel.ProductName}.";
            return RedirectToAction(nameof(Index));
        }

        private List<SelectListItem> GetCategorySelectList(ProductCategory? selectedCategory = null)
        {
            return Enum.GetValues<ProductCategory>()
                .Select(c => new SelectListItem
                {
                    Value = c.ToString(),
                    Text = c.ToString(),
                    Selected = c == selectedCategory
                }).ToList();
        }
    }
}
