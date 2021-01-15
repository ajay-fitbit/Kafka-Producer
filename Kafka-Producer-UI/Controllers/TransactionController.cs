using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Kafka_Producer_UI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kafka_Producer_UI.Controllers
{
    public class TransactionController : Controller
    {
        private readonly UserDbContext _context;
        Helper _api = new Helper();
        public TransactionController(UserDbContext context)
        {
            _context = context;
        }

        // GET: TransactionController
        public ActionResult Index()
        {
            return View(_context.Users.ToList());
        }

        // GET: TransactionController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TransactionController/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: TransactionController/Create
        [HttpPost]
        public IActionResult Create(User user)
        {
            HttpClient client = _api.Initial();
            user.UserId = Guid.NewGuid().ToString();
            var postTask = client.PostAsJsonAsync<User>("api/Producer/send?topic=NewUserCreationRequest", user);
            postTask.Wait();

            var result = postTask.Result;
            if (result.IsSuccessStatusCode)
            {
                user.IsActive = '0';
                _context.Add(user);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Msg = result.Content;
            }

            return View();
        }


        // GET: TransactionController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TransactionController/Edit/5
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

        // GET: TransactionController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TransactionController/Delete/5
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
