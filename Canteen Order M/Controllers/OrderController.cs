using Canteen_Order_M.Models;
using Canteen_Order_M.Repos.Interfaces;
using Canteen_Order_M.View_Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Canteen_Order_M.Controllers
{
    public class OrderController : Controller
    {
        private readonly IUser user;
        private readonly IFoodItem foodItem;
        private readonly IOrder order;
        private readonly IStaff staff;
        public OrderController(IStaff staff, IUser user, IOrder order, IFoodItem foodItem)
        {
            this.staff = staff;
            this.user = user;
            this.foodItem = foodItem;
            this.order = order;
        }
        // GET: OrderController
        public ActionResult Index()
        {
            var res = order.GetOrder();
            return View(res);
        }

        // GET: OrderController/Details/5
        public ActionResult Details(int id)
        {
            var res = order.GetById(id);
            return View(res);
        }

        // GET: OrderController/Create
        public IActionResult Create()
        {
            var res = new OrderVM()
            {
                Users = user.GetUsers(),
                FoodItems = foodItem.GetFoodItem(),
                staff = order.Role()
            };
            return View(res);
        } 
         //Changes to commit 

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderVM collection)
        {
            var res = new Order()
            {
                CreatedByUserId = collection.CreatedByUserId,
                StaffId = collection.StaffId,
                Status = collection.Status,
                FoodItemId = collection.FoodItemId,
                OrderDateTime = collection.OrderDateTime,
                OrderId = collection.OrderId,
                TotalPrice = collection.TotalPrice,
                
            };
            order.Add(res);
            return RedirectToAction(nameof(Index));
        }

        // GET: OrderController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: OrderController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: OrderController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: OrderController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
