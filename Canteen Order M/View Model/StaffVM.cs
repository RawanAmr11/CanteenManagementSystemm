using Canteen_Order_M.Models;

namespace Canteen_Order_M.View_Model
{
    public class StaffVM
    {
        public int StaffId { get; set; }
        public string StaffName { get; set; }
        public string JobTitle { get; set; }
        public string PhoneNumber { get; set; }
        public string Status { get; set; }

        public List<User> Users { get; set; } = new List<User>();
        public int UserId {  get; set; }

    }
}
