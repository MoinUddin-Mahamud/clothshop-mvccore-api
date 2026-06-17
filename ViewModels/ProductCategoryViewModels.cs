using System.ComponentModel.DataAnnotations;

namespace ClothShopManagement_API.ViewModels
{
    public class ProductCategoryViewModel
    {
        public int ProductCategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryDescription { get; set; }
    }

    public class CreateProductCategoryRequest
    {
        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? CategoryDescription { get; set; }
    }

    public class UpdateProductCategoryRequest
    {
        [Required]
        public int ProductCategoryId { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? CategoryDescription { get; set; }
    }
}
