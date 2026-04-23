using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_Order_M.Models
{
    public class FoodItem
    {
        [Key]
        public int FoodItemId { get; set; }
        [Required]
        public string FoodName { get; set; }
        [Required]
        public int Price { get; set; }
        [Required]
        public string Category { get; set; }
        [ForeignKey("CreatedByUserId")]
        public int CreatedByUseId { get; set; }
        public User CreatedByUser { get; set; }

        public List<Order> Orders { get; set; }
        
    }
}
