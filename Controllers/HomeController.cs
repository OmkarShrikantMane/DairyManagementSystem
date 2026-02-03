using Microsoft.AspNetCore.Mvc;
using DairyManagementSystem.Data;
using System;
using System.Linq;

namespace DairyManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly DairyDbContext _context;

        public HomeController(DairyDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            ViewBag.TotalFarmers = _context.Farmers.Count();

            ViewBag.TodayMilk = _context.MilkCollections
                .Where(m => m.Date.Date == DateTime.Today)
                .Sum(m => (decimal?)m.Quantity) ?? 0;

            ViewBag.TodayAmount = _context.MilkCollections
                .Where(m => m.Date.Date == DateTime.Today)
                .Sum(m => (decimal?)m.Amount) ?? 0;

            return View();
        
        }
    }
}
