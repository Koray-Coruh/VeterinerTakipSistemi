using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerTakipSistemi.Data;
using VeterinerTakipSistemi.Models;

namespace VeterinerTakipSistemi.Controllers
{
    [Authorize(Roles = "Admin,Veteriner")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var bugun = DateTime.Today;
            var otuzGunSonra = bugun.AddDays(30);
            bool isAdmin = User.IsInRole("Admin");

            var bekleyenRandevuQuery = _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .Where(r => r.Durum == "Bekliyor");

            List<Randevu> bekleyenRandevular;
            if (!isAdmin)
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var vet = await _context.Veterinerler.FirstOrDefaultAsync(v => v.UserId == currentUserId);
                bekleyenRandevular = vet == null
                    ? new List<Randevu>()
                    : await bekleyenRandevuQuery
                        .Where(r => r.VeterinerId == vet.Id)
                        .OrderBy(r => r.RandevuTarihi)
                        .ToListAsync();
            }
            else
            {
                bekleyenRandevular = await bekleyenRandevuQuery
                    .OrderBy(r => r.RandevuTarihi)
                    .ToListAsync();
            }

            var bekleyenAsilar = await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .Where(a => a.Durum == "Bekliyor")
                .OrderByDescending(a => a.YapildigiTarih)
                .ToListAsync();

            var yaklasanAsilar = await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .Where(a => a.Durum == "Onaylandı"
                            && a.SonrakiDozTarihi.HasValue
                            && a.SonrakiDozTarihi.Value >= bugun
                            && a.SonrakiDozTarihi.Value <= otuzGunSonra)
                .OrderBy(a => a.SonrakiDozTarihi)
                .ToListAsync();

            var ciroDagilimi = await _context.Randevular
                .Include(r => r.Hizmet)
                .Where(r => r.Durum != "Reddedildi" && r.Hizmet != null)
                .GroupBy(r => r.Hizmet!.Ad)
                .Select(g => new HizmetCiroOzet
                {
                    HizmetAdi = g.Key,
                    RandevuSayisi = g.Count(),
                    ToplamCiro = g.Sum(r => r.Ucret)
                })
                .OrderByDescending(x => x.ToplamCiro)
                .ToListAsync();

            var model = new AdminDashboardViewModel
            {
                ToplamKullanici = await _userManager.Users.CountAsync(),
                ToplamEvcilHayvan = await _context.EvcilHayvanlar.CountAsync(),
                ToplamVeteriner = await _context.Veterinerler.CountAsync(),
                ToplamHizmet = await _context.Hizmetler.CountAsync(),
                ToplamRandevu = await _context.Randevular.CountAsync(),
                BekleyenRandevuSayisi = bekleyenRandevular.Count,
                BekleyenAsiSayisi = bekleyenAsilar.Count,
                ToplamCiro = ciroDagilimi.Sum(x => x.ToplamCiro),
                BekleyenRandevular = bekleyenRandevular,
                BekleyenAsilar = bekleyenAsilar,
                YaklasanAsilar = yaklasanAsilar,
                HizmetCiroDagilimi = ciroDagilimi
            };

            return View(model);
        }
    }
}