using Canteen_Order_M.Models;

namespace Canteen_Order_M.Repos.Interfaces
{
    public interface IFoodItem
    {
        List<FoodItem> GetFoodItem();
        FoodItem GetById(int id);
        void Add(FoodItem staff);
    }
}
