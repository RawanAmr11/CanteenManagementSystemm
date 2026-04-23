using Canteen_Order_M.Models;
using Canteen_Order_M.Repos.Interfaces;
using Canteen_Order_M.View_Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Canteen_Order_M.Controllers
{
    public class StaffController : Controller
    {
        private readonly IStaff staff;
        private readonly IUser user;
        public StaffController(IStaff staff, IUser user)
        {
            this.staff = staff;
            this.user = user;
        }
        // GET: StaffController
        public IActionResult Index()
        {
            var res = staff.GetStaff();
            return View(res);
        }

        // GET: StaffController/Details/5
        public ActionResult Details(int id)
        {
            var res = staff.GetById(id);
            return View(res);
        }

        // GET: StaffController/Create
        public IActionResult Create()
        {
            var data = new StaffVM()
            {
                Users = user.GetUsers(),
            };
            return View(data);
        }

        // POST: StaffController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StaffVM collection)
        {
            var res = new Staff()
            {
                StaffId = collection.StaffId,
                StaffName = collection.StaffName,
                Status = collection.Status,
                CreatedByUserId = collection.UserId,
                JobTitle = collection.JobTitle,
                PhoneNumber = collection.PhoneNumber,
            };
            staff.Add(res);
            return RedirectToAction(nameof(Index));
        }

      
        // GET: StaffController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: StaffController/Delete/5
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
