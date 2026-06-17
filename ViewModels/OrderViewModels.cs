using System.ComponentModel.DataAnnotations;

namespace ClothShopManagement_API.ViewModels
{
    // ── Shared item used by both form-data and JSON requests ──────────────────
    public class OrderItemRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }

  
    public class CreateOrderFormRequest
    {
        [Required(ErrorMessage = "Customer name is required")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact number is required")]
        public string ContactNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact address is required")]
        public string ContactAddress { get; set; } = string.Empty;

     
        public string? OrderItems { get; set; }

        public DateTime? OrderDate { get; set; }

        public bool AcceptTerms { get; set; } = false;

        public IFormFile? CustomerImage { get; set; }
    }

  
    public class CreateOrderJsonRequest
    {
        [Required(ErrorMessage = "Customer name is required")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact number is required")]
        public string ContactNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact address is required")]
        public string ContactAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "OrderItems is required")]
        [MinLength(1, ErrorMessage = "At least one order item is required")]
        public List<OrderItemRequest> OrderItems { get; set; } = new();

        public DateTime? OrderDate { get; set; }

        public bool AcceptTerms { get; set; } = false;
    }

    public class CreateOrderResponse
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public bool AcceptTerms { get; set; }
        public string? CustomerImagePath { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<CreatedOrderItem> OrderItems { get; set; } = new();
    }

    public class CreatedOrderItem
    {
        public int OrderDetailsId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Unit { get; set; } = "Pcs";
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }
}