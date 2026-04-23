using Canteen_Order_M.Models;
using Canteen_Order_M.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Canteen_Order_M.Repos.Implementation
{
    public class OrderRepo : IOrder
    {
        private readonly AppDbContext _c;
        public OrderRepo(AppDbContext c)
        {
            _c = c;
        }

        public void Add(Order order)
        {
            var res = _c.Staffs.FirstOrDefault(x => x.StaffId == order.StaffId);

            _c.Orders.Add(order);

            res.Status = "Busy";
            _c.SaveChanges();
        }

        public Order GetById(int id)
        {
            return _c.Orders
                .Include(x => x.Staff)
                .Include(x => x.FoodItem)
                .Include(x => x.CreatedByUser)
                .FirstOrDefault(x => x.OrderId == id);

        }

        public List<Order> GetOrder()
        {
            return _c.Orders
                .Include(x => x.Staff)
                .Include(x => x.FoodItem)
                .Include(x => x.CreatedByUser)
                .ToList();

        }

        public List<Staff> Role()
        {
            return _c.Staffs
                .Where(x => x.Status == "Available")
                .ToList();
        }
    }
}
