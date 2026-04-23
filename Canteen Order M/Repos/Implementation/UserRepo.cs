using Canteen_Order_M.Models;
using Canteen_Order_M.Repos.Interfaces;

namespace Canteen_Order_M.Repos.Implementation
{
    public class UserRepo : IUser
    {
        private readonly AppDbContext _c;
        public UserRepo(AppDbContext c)
        {
            _c = c;
        }
        public List<User> GetUsers()
        {
            return _c.Users.ToList();
        }
        public User GetById(int id)
        {
            return _c.Users.Find(id);
        }
        public void Add(User user)
        {
            _c.Users.Add(user);
            _c.SaveChanges();

        }
        public void Update(User user)
        {
            _c.Users.Update(user);
            _c.SaveChanges();

        }
        public void Delete(int id)
        {
            var res = _c.Users.Find(id);
            if (res != null)
            {
                _c.Users.Remove(res);
                _c.SaveChanges();
            }

        }
    }
}
