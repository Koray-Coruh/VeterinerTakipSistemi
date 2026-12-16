using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerTakipSistemi.Data;
using VeterinerTakipSistemi.Models;

namespace VeterinerTakipSistemi.Controllers
{
    [Authorize]
    public class EvcilHayvanlarController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EvcilHayvanlarController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        private bool IsStaff => User.IsInRole("Admin") || User.IsInRole("Veteriner");

        public async Task<IActionResult> Index()
        {
            var query = _context.EvcilHayvanlar.AsQueryable();
            if (!IsStaff)
                query = query.Where(e => e.SahipId == CurrentUserId);

            return View(await query.OrderBy(e => e.Ad).ToListAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EvcilHayvan evcilHayvan)
        {
            ModelState.Remove("SahipId");
            if (ModelState.IsValid)
            {
                evcilHayvan.SahipId = CurrentUserId;
                _context.Add(evcilHayvan);
                await _context.SaveChangesAsync();
                TempData["Basari"] = $"{evcilHayvan.Ad} başarıyla kaydedildi.";
                return RedirectToAction(nameof(Index));
            }
            return View(evcilHayvan);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var hayvan = await _context.EvcilHayvanlar.FindAsync(id);
            if (hayvan == null) return NotFound();

            if (!IsStaff && hayvan.SahipId != CurrentUserId)
                return Forbid();

            return View(hayvan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EvcilHayvan model)
        {
            if (id != model.Id) return NotFound();

            var mevcut = await _context.EvcilHayvanlar.FindAsync(id);
            if (mevcut == null) return NotFound();

            if (!IsStaff && mevcut.SahipId != CurrentUserId)
                return Forbid();

            ModelState.Remove("SahipId");
            if (ModelState.IsValid)
            {
                mevcut.Ad = model.Ad;
                mevcut.Tur = model.Tur;
                mevcut.Irk = model.Irk;
                mevcut.DogumTarihi = model.DogumTarihi;
                mevcut.Kilo = model.Kilo;
                await _context.SaveChangesAsync();
                TempData["Basari"] = $"{mevcut.Ad} bilgileri güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var hayvan = await _context.EvcilHayvanlar.FindAsync(id);
            if (hayvan == null) return NotFound();

            if (!IsStaff && hayvan.SahipId != CurrentUserId)
                return Forbid();

            bool randevusuVar = await _context.Randevular.AnyAsync(r => r.EvcilHayvanId == id);
            if (randevusuVar)
            {
                TempData["Hata"] = $"{hayvan.Ad} adına kayıtlı randevular bulunduğu için silinemez. Önce ilgili randevuları iptal edin.";
                return RedirectToAction(nameof(Index));
            }

            _context.EvcilHayvanlar.Remove(hayvan);
            await _context.SaveChangesAsync();
            TempData["Basari"] = $"{hayvan.Ad} kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}