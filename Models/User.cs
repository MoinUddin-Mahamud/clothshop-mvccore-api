using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ClothShopManagement_API.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(200)]
        [JsonIgnore]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "User Role is required")]
        [StringLength(50)]
        public string UserRole { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
