namespace ClothShopManagement_API.ViewModels
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Size { get; set; }
        public string? Color { get; set; }
        public decimal UnitPrice { get; set; }
        public int AvailableQuantity { get; set; }
        public bool IsActive { get; set; }
        public string? ProductImage { get; set; }
        public int ProductCategoryId { get; set; }
        public string? CategoryName { get; set; }
    }
}
