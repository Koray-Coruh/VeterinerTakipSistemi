using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerTakipSistemi.Data;
using VeterinerTakipSistemi.Models;

namespace VeterinerTakipSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinerlerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VeterinerlerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index() =>
            View(await _context.Veterinerler.OrderBy(v => v.AdSoyad).ToListAsync());

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Veteriner veteriner)
        {
            if (ModelState.IsValid)
            {
                _context.Add(veteriner);
                await _context.SaveChangesAsync();
                TempData["Basari"] = $"{veteriner.AdSoyad} kadroya eklendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(veteriner);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var veteriner = await _context.Veterinerler.FindAsync(id);
            if (veteriner == null) return NotFound();
            return View(veteriner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Veteriner veteriner)
        {
            if (id != veteriner.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(veteriner);
                await _context.SaveChangesAsync();
                TempData["Basari"] = $"{veteriner.AdSoyad} bilgileri güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(veteriner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var veteriner = await _context.Veterinerler.FindAsync(id);
            if (veteriner != null)
            {
                _context.Veterinerler.Remove(veteriner);
                await _context.SaveChangesAsync();
                TempData["Basari"] = $"{veteriner.AdSoyad} kaydı silindi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}