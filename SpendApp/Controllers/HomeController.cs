using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SpendApp.Models;
using System.Linq;
using System.Diagnostics;

namespace SpendApp.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        [AllowAnonymous]
        public IActionResult Index()
        {
            if (User?.Identity?.IsAuthenticated ?? false)
            {
                var items = Services.ExpenseStore.GetAll();
                ViewBag.Total = items.Sum(x => x.value);
                return View(items);
            }

            // Anonymous users see no details
            ViewBag.Total = 0m;
            return View(Enumerable.Empty<Models.Expense>());
        }

        public IActionResult Expenses()
        {
            var items = Services.ExpenseStore.GetAll();
            ViewBag.Total = items.Sum(x => x.value);
            return View(items);
        }

    
        [HttpGet]
        public IActionResult CreateEditExpense(int? id)
        {
            if (id.HasValue)
            {
                var existing = Services.ExpenseStore.GetById(id.Value);
                if (existing == null) return NotFound();
                return View(existing);
            }

            return View(new Models.Expense());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEditExpense(Models.Expense expense)
        {
            if (!ModelState.IsValid)
            {
                return View(expense);
            }

            if (expense.Id == 0)
            {
                Services.ExpenseStore.Add(expense);
            }
            else
            {
                Services.ExpenseStore.Update(expense);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            Services.ExpenseStore.Delete(id);
            return RedirectToAction(nameof(Index));
        }


        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [AllowAnonymous]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
