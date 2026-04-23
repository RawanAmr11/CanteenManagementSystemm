using Canteen_Order_M.Models;

namespace Canteen_Order_M.Repos.Interfaces
{
    public interface IUser
    {
        List<User> GetUsers();
        User GetById(int id);
        void Add(User user);
        void Update(User user);
        void Delete(int id);
    }
}
