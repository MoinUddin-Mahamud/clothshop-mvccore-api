using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClothShopManagement_API.Models
{
    [Table("Customer")]
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Customer Name is required")]
        [StringLength(200)]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact Number is required")]
        [StringLength(20)]
        [Phone]
        public string ContactNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact Address is required")]
        [StringLength(500)]
        public string ContactAddress { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation Property
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
