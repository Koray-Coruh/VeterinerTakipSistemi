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
        private bool IsAdmin => User.IsInRole("Admin");
        private bool IsVeteriner => User.IsInRole("Veteriner") && !IsAdmin;
        private bool IsStaff => IsAdmin || User.IsInRole("Veteriner");

        private async Task<int?> GetCurrentVeterinerIdAsync()
        {
            if (!IsVeteriner) return null;
            var vet = await _context.Veterinerler.FirstOrDefaultAsync(v => v.UserId == CurrentUserId);
            return vet?.Id;
        }

        private async Task DropdownlariYukleAsync(int? seciliHayvan = null, int? seciliVet = null, int? seciliHizmet = null)
        {
            var hayvanQuery = _context.EvcilHayvanlar.AsQueryable();
            if (!IsStaff)
                hayvanQuery = hayvanQuery.Where(e => e.SahipId == CurrentUserId);

            ViewBag.EvcilHayvanId = new SelectList(await hayvanQuery.ToListAsync(), "Id", "Ad", seciliHayvan);
            ViewBag.VeterinerId = new SelectList(await _context.Veterinerler.ToListAsync(), "Id", "AdSoyad", seciliVet);
            ViewBag.HizmetId = new SelectList(await _context.Hizmetler.ToListAsync(), "Id", "Ad", seciliHizmet);
        }

        public async Task<IActionResult> Index()
        {
            var query = _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .AsQueryable();

            if (IsVeteriner)
            {
                var vetId = await GetCurrentVeterinerIdAsync();
                if (!vetId.HasValue)
                    return View(new List<Randevu>());

                query = query.Where(r => r.VeterinerId == vetId.Value);
            }
            else if (!IsAdmin)
            {
                query = query.Where(r => r.EvcilHayvan != null && r.EvcilHayvan.SahipId == CurrentUserId);
            }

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
            await DropdownlariYukleAsync(randevu.EvcilHayvanId, randevu.VeterinerId, randevu.HizmetId);
            return View(randevu);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var randevu = await _context.Randevular
                .Include(r => r.EvcilHayvan)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (randevu == null) return NotFound();

            if (IsVeteriner)
            {
                var vetId = await GetCurrentVeterinerIdAsync();
                if (!vetId.HasValue || randevu.VeterinerId != vetId.Value)
                    return Forbid();
            }
            else if (!IsAdmin && randevu.EvcilHayvan?.SahipId != CurrentUserId)
            {
                return Forbid();
            }

            await DropdownlariYukleAsync(randevu.EvcilHayvanId, randevu.VeterinerId, randevu.HizmetId);
            return View(randevu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Randevu randevu)
        {
            if (id != randevu.Id) return NotFound();

            var mevcut = await _context.Randevular
                .Include(r => r.EvcilHayvan)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (mevcut == null) return NotFound();

            if (IsVeteriner)
            {
                var vetId = await GetCurrentVeterinerIdAsync();
                if (!vetId.HasValue || mevcut.VeterinerId != vetId.Value)
                    return Forbid();
            }
            else if (!IsAdmin && mevcut.EvcilHayvan?.SahipId != CurrentUserId)
            {
                return Forbid();
            }

            var hedefHayvan = await _context.EvcilHayvanlar.FindAsync(randevu.EvcilHayvanId);
            if (hedefHayvan == null || (!IsStaff && hedefHayvan.SahipId != CurrentUserId))
                return Forbid();

            var (basarili, mesaj) = await _randevuService.RandevuGuncelleAsync(id, randevu, IsStaff);
            if (basarili)
            {
                TempData["Basari"] = mesaj;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, mesaj);
            await DropdownlariYukleAsync(randevu.EvcilHayvanId, randevu.VeterinerId, randevu.HizmetId);
            return View(randevu);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Veteriner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(int id, string durum, string? returnUrl = null)
        {
            var randevu = await _context.Randevular.FindAsync(id);
            if (randevu == null) return NotFound();

            if (IsVeteriner)
            {
                var vetId = await GetCurrentVeterinerIdAsync();
                if (!vetId.HasValue || randevu.VeterinerId != vetId.Value)
                    return Forbid();
            }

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

            if (IsVeteriner)
            {
                var vetId = await GetCurrentVeterinerIdAsync();
                if (!vetId.HasValue || randevu.VeterinerId != vetId.Value)
                    return Forbid();
            }

            return View(randevu);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Veteriner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MuayeneNotu(int id, string? muayeneNotu)
        {
            var randevu = await _context.Randevular.FindAsync(id);
            if (randevu == null) return NotFound();

            if (IsVeteriner)
            {
                var vetId = await GetCurrentVeterinerIdAsync();
                if (!vetId.HasValue || randevu.VeterinerId != vetId.Value)
                    return Forbid();
            }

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

            if (!IsAdmin && randevu.EvcilHayvan?.SahipId != CurrentUserId)
            {
                var vetId = await GetCurrentVeterinerIdAsync();
                if (!(IsVeteriner && vetId.HasValue && randevu.VeterinerId == vetId.Value))
                    return Forbid();
            }

            _context.Randevular.Remove(randevu);
            await _context.SaveChangesAsync();
            TempData["Basari"] = "Randevu kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}