using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ClothShopManagement_API.Models
{
    [Table("OrderDetails")]
    public class OrderDetail
    {
        [Key]
        public int OrderDetailsId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [JsonIgnore]
        public virtual Order? Order { get; set; }

        [Required]
        public int ProductCategoryId { get; set; }

        [Required]
        public int ProductId { get; set; }

        public virtual Product? Product { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int OrderQuantity { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderUnit { get; set; } = "Pcs";

        [Required]
        [Range(0.01, 999999.99)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Range(0.01, 999999999.99)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        // Navigation Properties
        [ForeignKey("ProductCategoryId")]
        public virtual ProductCategory? ProductCategory { get; set; }
    }
}
