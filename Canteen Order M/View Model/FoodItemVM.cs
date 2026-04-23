using Canteen_Order_M.Models;

namespace Canteen_Order_M.View_Model
{
    public class FoodItemVM
    {
        public int FoodItemId { get; set; }
        public string FoodName { get; set; }
        public int Price { get; set; }
        public string Category { get; set; }
        public int UserId { get; set; }
        public List<User> Users { get; set; } = new List<User>();

    }
}
