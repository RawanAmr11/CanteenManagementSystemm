using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_Order_M.Models
{
    public enum OrderStatus { Pending, Completed, Cancelled }
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        [Required]
        public DateTime OrderDateTime { get; set; }
        [Required]
        public int TotalPrice { get; set; }
        [Required]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        [ForeignKey("StaffId")]
        public int StaffId { get; set; }
        public Staff Staff { get; set; }
        [ForeignKey("FoodItemId")]
        public int FoodItemId { get; set; }
        public FoodItem FoodItem { get; set; }
        [ForeignKey("CreatedByUserId")]
        public int CreatedByUserId { get; set; }
        public User CreatedByUser {  get; set; }
    }
}
