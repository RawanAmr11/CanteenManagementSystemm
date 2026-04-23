using Canteen_Order_M.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_Order_M.View_Model
{
    public class OrderVM
    {
        public int OrderId { get; set; }
        public DateTime OrderDateTime { get; set; }
        
        public int TotalPrice { get; set; }
        
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        
        public int StaffId { get; set; }
        public List<Staff> staff { get; set; } = new List<Staff>();
        
        public int FoodItemId { get; set; }
        public List<FoodItem> FoodItems { get; set; } = new List<FoodItem>();
       
        public int CreatedByUserId { get; set; }
        public List<User> Users { get; set; } = new List<User>();
    }
}
