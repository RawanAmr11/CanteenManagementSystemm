using System.ComponentModel.DataAnnotations;

namespace Canteen_Order_M.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, MinLength(8, ErrorMessage = "Password Must be more than 8 Characters Long.")]
        public string Password { get; set; }
        [Required, StringLength(11, ErrorMessage = "Phone Number Must be exatly 11 digits.")]
        public string Phone { get; set; }
        [Required]
        public string Role { get; set; }

        public List<Staff> Staff { get; set; }
        public List<FoodItem> FoodItems { get; set; }
        public List<Order> Orders { get; set; }
    }
}
