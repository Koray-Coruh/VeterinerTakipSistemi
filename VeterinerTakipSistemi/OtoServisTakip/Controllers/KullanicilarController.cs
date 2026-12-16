using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerTakipSistemi.Models;

namespace VeterinerTakipSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KullanicilarController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private static readonly string[] GecerliRoller = { "Admin", "Veteriner", "Uye" };

        public KullanicilarController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public async Task<IActionResult> Index()
        {
            var kullanicilar = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            var liste = new List<KullaniciRolViewModel>();
            foreach (var user in kullanicilar)
            {
                var roller = await _userManager.GetRolesAsync(user);
                liste.Add(new KullaniciRolViewModel
                {
                    UserId = user.Id,
                    Email = user.Email ?? user.UserName ?? "-",
                    MevcutRol = roller.FirstOrDefault() ?? "Uye",
                    KendiHesabim = user.Id == CurrentUserId
                });
            }

            ViewBag.Roller = GecerliRoller;
            return View(liste);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RolGuncelle(string userId, string yeniRol)
        {
            if (string.IsNullOrWhiteSpace(userId) || !GecerliRoller.Contains(yeniRol))
            {
                TempData["Hata"] = "Geçersiz kullanıcı veya rol seçimi.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["Hata"] = "Kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (user.Id == CurrentUserId && yeniRol != "Admin")
            {
                TempData["Hata"] = "Kendi Admin yetkinizi kaldıramazsınız.";
                return RedirectToAction(nameof(Index));
            }

            if (!await _roleManager.RoleExistsAsync(yeniRol))
                await _roleManager.CreateAsync(new IdentityRole(yeniRol));

            var mevcutRoller = await _userManager.GetRolesAsync(user);
            if (mevcutRoller.Any())
                await _userManager.RemoveFromRolesAsync(user, mevcutRoller);

            await _userManager.AddToRoleAsync(user, yeniRol);
            TempData["Basari"] = $"{user.Email} kullanıcısının rolü '{yeniRol}' olarak güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            if (user.Id == CurrentUserId)
            {
                TempData["Hata"] = "Kendi hesabınızı silemezsiniz.";
                return RedirectToAction(nameof(Index));
            }

            var sonuc = await _userManager.DeleteAsync(user);
            if (sonuc.Succeeded)
                TempData["Basari"] = $"{user.Email} kullanıcısı sistemden silindi.";
            else
                TempData["Hata"] = "Kullanıcı silinirken bir hata oluştu.";

            return RedirectToAction(nameof(Index));
        }
    }
}