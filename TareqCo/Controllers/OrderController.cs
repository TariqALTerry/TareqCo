using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareqCo.Data;
using TareqCo.Web.Models;

namespace TareqCo.Web.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string search)
        {
            var orders = from p in _context.Orders select p;
            if (!string.IsNullOrEmpty(search))
            {
                orders = orders.Where(p => p.CustomerName.Contains(search));
                ViewBag.Search = search;
            }
            return View(await orders.ToListAsync());
        }


        [HttpPost]
        public IActionResult MarkAsReplied(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order != null && !order.IsReplied)
            {
                order.IsReplied = true;
                _context.SaveChanges();
            }   

            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult Create(Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Orders.Add(order);
                _context.SaveChanges();

                TempData["OrderSuccess"] = true; 
                return RedirectToAction("Index", "Home", new { section = "pricing" });
            }

            TempData["OrderError"] = "يرجى التحقق من إدخال البيانات بشكل صحيح.";
            return RedirectToAction("Index", "Home", new { section = "pricing" });
        }

    }
}
