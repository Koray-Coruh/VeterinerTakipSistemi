using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerTakipSistemi.Data;
using VeterinerTakipSistemi.Models;

namespace VeterinerTakipSistemi.Controllers
{
    [Authorize]
    public class AsiKayitlariController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AsiKayitlariController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        private bool IsStaff => User.IsInRole("Admin") || User.IsInRole("Veteriner");

        private async Task HayvanListesiniYukleAsync(int? seciliId = null)
        {
            var query = _context.EvcilHayvanlar.AsQueryable();
            if (!IsStaff)
                query = query.Where(e => e.SahipId == CurrentUserId);

            ViewBag.EvcilHayvanId = new SelectList(await query.ToListAsync(), "Id", "Ad", seciliId);
        }

        public async Task<IActionResult> Index()
        {
            var query = _context.AsiKayitlari.Include(a => a.EvcilHayvan).AsQueryable();
            if (!IsStaff)
                query = query.Where(a => a.EvcilHayvan != null && a.EvcilHayvan.SahipId == CurrentUserId);

            return View(await query.OrderByDescending(a => a.YapildigiTarih).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            await HayvanListesiniYukleAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AsiKaydi asiKaydi)
        {
            var hayvan = await _context.EvcilHayvanlar.FindAsync(asiKaydi.EvcilHayvanId);
            if (hayvan == null || (!IsStaff && hayvan.SahipId != CurrentUserId))
                return Forbid();

            ModelState.Remove("Durum");
            if (ModelState.IsValid)
            {
                asiKaydi.Durum = IsStaff ? "Onaylandı" : "Bekliyor";
                _context.Add(asiKaydi);
                await _context.SaveChangesAsync();
                TempData["Basari"] = IsStaff
                    ? "Aşı kaydı onaylı olarak eklendi."
                    : "Aşı kaydı oluşturuldu, veteriner/admin onayı bekliyor.";
                return RedirectToAction(nameof(Index));
            }

            await HayvanListesiniYukleAsync(asiKaydi.EvcilHayvanId);
            return View(asiKaydi);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Veteriner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(int id, string durum, string? returnUrl = null)
        {
            var kayit = await _context.AsiKayitlari.FindAsync(id);
            if (kayit == null) return NotFound();

            kayit.Durum = durum;
            await _context.SaveChangesAsync();
            TempData["Basari"] = $"Aşı kaydı '{durum}' olarak güncellendi.";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var kayit = await _context.AsiKayitlari.Include(a => a.EvcilHayvan).FirstOrDefaultAsync(a => a.Id == id);
            if (kayit == null) return NotFound();

            if (!IsStaff && kayit.EvcilHayvan?.SahipId != CurrentUserId)
                return Forbid();

            await HayvanListesiniYukleAsync(kayit.EvcilHayvanId);
            return View(kayit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AsiKaydi model)
        {
            if (id != model.Id) return NotFound();

            var mevcut = await _context.AsiKayitlari.Include(a => a.EvcilHayvan).FirstOrDefaultAsync(a => a.Id == id);
            if (mevcut == null) return NotFound();

            if (!IsStaff && mevcut.EvcilHayvan?.SahipId != CurrentUserId)
                return Forbid();

            var hedefHayvan = await _context.EvcilHayvanlar.FindAsync(model.EvcilHayvanId);
            if (hedefHayvan == null || (!IsStaff && hedefHayvan.SahipId != CurrentUserId))
                return Forbid();

            ModelState.Remove("Durum");
            if (ModelState.IsValid)
            {
                mevcut.EvcilHayvanId = model.EvcilHayvanId;
                mevcut.AsiAdi = model.AsiAdi;
                mevcut.YapildigiTarih = model.YapildigiTarih;
                mevcut.SonrakiDozTarihi = model.SonrakiDozTarihi;
                mevcut.Notlar = model.Notlar;
                if (!IsStaff)
                    mevcut.Durum = "Bekliyor";

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await HayvanListesiniYukleAsync(model.EvcilHayvanId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var kayit = await _context.AsiKayitlari.Include(a => a.EvcilHayvan).FirstOrDefaultAsync(a => a.Id == id);
            if (kayit == null) return NotFound();

            if (!IsStaff && kayit.EvcilHayvan?.SahipId != CurrentUserId)
                return Forbid();

            _context.AsiKayitlari.Remove(kayit);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}