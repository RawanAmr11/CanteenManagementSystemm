using Canteen_Order_M.Models;

namespace Canteen_Order_M.Repos.Interfaces
{
    public interface IOrder
    {
        List<Order> GetOrder();
        Order GetById(int id);
        void Add(Order order);
        List<Staff> Role();
    }
}
