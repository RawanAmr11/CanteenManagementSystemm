using Canteen_Order_M.Models;
using Canteen_Order_M.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Canteen_Order_M.Repos.Implementation
{
    public class StaffRepo : IStaff
    {
        private readonly AppDbContext _c;
        public StaffRepo(AppDbContext c)
        {
            _c = c;
        }

        public void Add(Staff staff)
        {
            _c.Staffs.Add(staff);
            _c.SaveChanges();
        }

        public Staff GetById(int id)
        {
            return _c.Staffs
               .Include(x => x.CreatedByUser)
               .FirstOrDefault(x => x.StaffId == id);
        }

        public List<Staff> GetStaff()
        {
            return _c.Staffs
                .Include(x => x.CreatedByUser)
                .ToList();
                
        }
    }
}
