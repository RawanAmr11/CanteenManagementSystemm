using Canteen_Order_M.Models;

namespace Canteen_Order_M.Repos.Interfaces
{
    public interface IStaff
    {
        List<Staff> GetStaff();
        Staff GetById(int id);
        void Add(Staff staff);
    }
}
