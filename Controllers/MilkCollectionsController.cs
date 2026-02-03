using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DairyManagementSystem.Data;
using DairyManagementSystem.Models;
using DairyManagementSystem.Services;

namespace DairyManagementSystem.Controllers
{
    public class MilkCollectionsController : Controller
    {
        private readonly DairyDbContext _context;
        private readonly IMilkService _milkService;

        public MilkCollectionsController(
            DairyDbContext context,
            IMilkService milkService)
        {
            _context = context;
            _milkService = milkService;
        }

        public async Task<IActionResult> Index()
        {
            var data = _context.MilkCollections
                               .Include(m => m.Farmer);
            return View(await data.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewBag.Farmers = new SelectList(_context.Farmers, "FarmerId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MilkCollection milk)
        {
            if (ModelState.IsValid)
            {
                milk.Amount = _milkService.CalculateAmount(
                    milk.Quantity,
                    milk.Rate
                );

                _context.Add(milk);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Farmers = new SelectList(
                _context.Farmers,
                "FarmerId",
                "Name",
                milk.FarmerId
            );

            return View(milk);
        }
    }
}
