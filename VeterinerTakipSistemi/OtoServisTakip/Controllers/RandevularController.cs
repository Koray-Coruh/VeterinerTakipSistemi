using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerTakipSistemi.Data;
using VeterinerTakipSistemi.Models;
using VeterinerTakipSistemi.Services;

namespace VeterinerTakipSistemi.Controllers
{
    [Authorize]
    public class RandevularController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly RandevuService _randevuService;

        public RandevularController(ApplicationDbContext context, RandevuService randevuService)
        {
            _context = context;
            _randevuService = randevuService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        private bool IsStaff => User.IsInRole("Admin") || User.IsInRole("Veteriner");

        private async Task DropdownlariYukleAsync()
        {
            var hayvanQuery = _context.EvcilHayvanlar.AsQueryable();
            if (!IsStaff)
                hayvanQuery = hayvanQuery.Where(e => e.SahipId == CurrentUserId);

            ViewBag.EvcilHayvanId = new SelectList(await hayvanQuery.ToListAsync(), "Id", "Ad");
            ViewBag.VeterinerId = new SelectList(await _context.Veterinerler.ToListAsync(), "Id", "AdSoyad");
            ViewBag.HizmetId = new SelectList(await _context.Hizmetler.ToListAsync(), "Id", "Ad");
        }

        public async Task<IActionResult> Index()
        {
            var query = _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .AsQueryable();

            if (!IsStaff)
                query = query.Where(r => r.EvcilHayvan != null && r.EvcilHayvan.SahipId == CurrentUserId);

            return View(await query.OrderByDescending(r => r.RandevuTarihi).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            await DropdownlariYukleAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Randevu randevu)
        {
            var hayvan = await _context.EvcilHayvanlar.FindAsync(randevu.EvcilHayvanId);
            if (hayvan == null || (!IsStaff && hayvan.SahipId != CurrentUserId))
                return Forbid();

            var (basarili, mesaj) = await _randevuService.RandevuOlusturAsync(randevu);
            if (basarili)
            {
                TempData["Basari"] = mesaj;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, mesaj);
            await DropdownlariYukleAsync();
            return View(randevu);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Veteriner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(int id, string durum, string? returnUrl = null)
        {
            var randevu = await _context.Randevular.FindAsync(id);
            if (randevu == null) return NotFound();

            randevu.Durum = durum;
            await _context.SaveChangesAsync();
            TempData["Basari"] = $"Randevu '{durum}' olarak güncellendi.";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> MuayeneNotu(int? id)
        {
            if (id == null) return NotFound();
            var randevu = await _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu == null) return NotFound();
            return View(randevu);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Veteriner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MuayeneNotu(int id, string? muayeneNotu)
        {
            var randevu = await _context.Randevular.FindAsync(id);
            if (randevu == null) return NotFound();

            randevu.MuayeneNotu = muayeneNotu;
            randevu.Durum = "Tamamlandı";
            await _context.SaveChangesAsync();
            TempData["Basari"] = "Muayene notu kaydedildi ve randevu tamamlandı.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var randevu = await _context.Randevular.Include(r => r.EvcilHayvan).FirstOrDefaultAsync(r => r.Id == id);
            if (randevu == null) return NotFound();

            if (!IsStaff && randevu.EvcilHayvan?.SahipId != CurrentUserId)
                return Forbid();

            _context.Randevular.Remove(randevu);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}