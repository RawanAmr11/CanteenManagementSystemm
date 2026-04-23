using Canteen_Order_M.Models;
using Canteen_Order_M.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Canteen_Order_M.Controllers
{
    public class UserController : Controller
    {
        private readonly IUser repo;
        public UserController(IUser repo)
        {
            this.repo = repo;
        }

        // GET: UserController
        public IActionResult Index()
        {
            var res = repo.GetUsers();
            return View(res);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            var res = repo.GetById(id);
            return View(res);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User collection)
        {
            repo.Add(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var res = repo.GetById(id);
            return View(res);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, User collection)
        {
            repo.Update(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var res = repo.GetById(id);
            return View(res);
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            repo.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
