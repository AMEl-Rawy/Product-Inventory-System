using System.ComponentModel.DataAnnotations;

namespace ProductInventorySystem.BLL.ViewModels
{
    public class RestockViewModel
    {
        public int ProductId { get; set; }

        [Display(Name = "Product Name")]
        public string ProductName { get; set; } = string.Empty;

        [Display(Name = "Current Stock")]
        public int CurrentStock { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity to add must be greater than 0.")]
        [Display(Name = "Quantity to Add")]
        public int QuantityToAdd { get; set; }
    }
}
