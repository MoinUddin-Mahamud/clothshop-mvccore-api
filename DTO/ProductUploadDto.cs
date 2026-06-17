using System.ComponentModel.DataAnnotations;

namespace ClothShopManagement_API.DTO
{
    public class ProductUploadDto
    {
        [Required(ErrorMessage = "Product Name is required")]
        [StringLength(200)]
        public string ProductName { get; set; } = null!;

        [StringLength(50)]
        public string? Size { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        [Required]
        [Range(0.01, 999999.99, ErrorMessage = "Unit price must be between 0.01 and 999999.99")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Available quantity cannot be negative")]
        public int AvailableQuantity { get; set; }

        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "Product category is required")]
        public int ProductCategoryId { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
