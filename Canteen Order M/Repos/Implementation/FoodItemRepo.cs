using Canteen_Order_M.Models;
using Canteen_Order_M.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Canteen_Order_M.Repos.Implementation
{
    public class FoodItemRepo : IFoodItem
    {
        private readonly AppDbContext _c;
        public FoodItemRepo(AppDbContext c)
        {
            _c = c;
        }
        public void Add(FoodItem food)
        {
            _c.FoodItems.Add(food);
            _c.SaveChanges();
        }

        public FoodItem GetById(int id)
        {
            return _c.FoodItems
                 .Include(x => x.CreatedByUser)
                 .FirstOrDefault(x => x.FoodItemId == id);
        }

        public List<FoodItem> GetFoodItem()
        {

            return _c.FoodItems
                 .Include(x => x.CreatedByUser)
                 .ToList();
        }
    }
}
