using Microsoft.AspNetCore.Mvc;
using SpendApp.Models;
using System.Linq;
using System.Diagnostics;

namespace SpendApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var items = Services.ExpenseStore.GetAll();
            ViewBag.Total = items.Sum(x => x.value);
            return View(items);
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


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
