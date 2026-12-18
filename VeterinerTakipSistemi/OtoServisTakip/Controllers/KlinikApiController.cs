using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerTakipSistemi.Data;
using VeterinerTakipSistemi.Models;
using VeterinerTakipSistemi.Services;

namespace VeterinerTakipSistemi.Controllers
{
    [Route("api/klinik")]
    [ApiController]
    public class KlinikApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly RandevuService _randevuService;

        public KlinikApiController(ApplicationDbContext context, RandevuService randevuService)
        {
            _context = context;
            _randevuService = randevuService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        private bool IsStaff => User.IsInRole("Admin") || User.IsInRole("Veteriner");

        // GET: api/klinik/veterinerler?uzmanlik=Cerrahi
        [HttpGet("veterinerler")]
        public async Task<ActionResult<IEnumerable<VeterinerDto>>> GetVeterinerler([FromQuery] string? uzmanlik)
        {
            var query = _context.Veterinerler.AsQueryable();

            if (!string.IsNullOrWhiteSpace(uzmanlik))
                query = query.Where(v => v.UzmanlikAlani != null && v.UzmanlikAlani.Contains(uzmanlik));

            var sonuc = await query.Select(v => new VeterinerDto
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                UzmanlikAlani = v.UzmanlikAlani,
                CalismaSaatleri = $"{v.BaslangicSaati:hh\\:mm} - {v.BitisSaati:hh\\:mm}"
            }).ToListAsync();

            return Ok(sonuc);
        }

        // GET: api/klinik/uygun-saatler?veterinerId=1&hizmetId=1&tarih=2026-12-20
        [HttpGet("uygun-saatler")]
        public async Task<IActionResult> GetUygunSaatler(int veterinerId, int hizmetId, DateTime tarih)
        {
            var saatler = await _randevuService.UygunSaatleriGetirAsync(veterinerId, hizmetId, tarih);
            if (!saatler.Any())
                return NotFound(new { mesaj = "Seçilen tarih için uygun saat bulunamadı veya geçersiz ID." });

            return Ok(new { veterinerId, hizmetId, tarih = tarih.ToString("yyyy-MM-dd"), uygunSaatler = saatler });
        }

        // GET: api/klinik/asi-takvimi/1
        [Authorize]
        [HttpGet("asi-takvimi/{hayvanId}")]
        public async Task<ActionResult<IEnumerable<AsiKaydiDto>>> GetAsiTakvimi(int hayvanId)
        {
            var hayvan = await _context.EvcilHayvanlar.FindAsync(hayvanId);
            if (hayvan == null)
                return NotFound(new { mesaj = "Evcil hayvan bulunamadı." });

            if (!IsStaff && hayvan.SahipId != CurrentUserId)
                return Forbid();

            var asilar = await _context.AsiKayitlari
                .Where(a => a.EvcilHayvanId == hayvanId)
                .OrderByDescending(a => a.YapildigiTarih)
                .Select(a => new AsiKaydiDto
                {
                    HayvanAdi = hayvan.Ad,
                    AsiAdi = a.AsiAdi,
                    YapildigiTarih = a.YapildigiTarih.ToString("yyyy-MM-dd"),
                    SonrakiDozTarihi = a.SonrakiDozTarihi.HasValue ? a.SonrakiDozTarihi.Value.ToString("yyyy-MM-dd") : null
                })
                .ToListAsync();

            return Ok(asilar);
        }

        // GET: api/klinik/ciro-raporu
        [Authorize(Roles = "Admin,Veteriner")]
        [HttpGet("ciro-raporu")]
        public async Task<ActionResult<IEnumerable<CiroRaporuDto>>> GetCiroRaporu()
        {
            var rapor = await _context.Randevular
                .Include(r => r.Hizmet)
                .Where(r => r.Durum != "Reddedildi" && r.Hizmet != null)
                .GroupBy(r => r.Hizmet!.Ad)
                .Select(g => new CiroRaporuDto
                {
                    HizmetAdi = g.Key,
                    RandevuSayisi = g.Count(),
                    ToplamCiro = g.Sum(r => r.Ucret)
                })
                .ToListAsync();

            return Ok(rapor);
        }

        // POST: api/klinik/randevular
        [Authorize]
        [HttpPost("randevular")]
        public async Task<IActionResult> PostRandevu([FromBody] RandevuOlusturDto dto)
        {
            var hayvan = await _context.EvcilHayvanlar.FindAsync(dto.EvcilHayvanId);
            if (hayvan == null)
                return NotFound(new { mesaj = "Evcil hayvan bulunamadı." });

            if (!IsStaff && hayvan.SahipId != CurrentUserId)
                return Forbid();

            var randevu = new Randevu
            {
                EvcilHayvanId = dto.EvcilHayvanId,
                VeterinerId = dto.VeterinerId,
                HizmetId = dto.HizmetId,
                RandevuTarihi = dto.RandevuTarihi
            };

            var (basarili, mesaj) = await _randevuService.RandevuOlusturAsync(randevu);
            if (!basarili)
                return BadRequest(new { mesaj });

            return Created($"/api/klinik/randevular/{randevu.Id}", new { id = randevu.Id, mesaj });
        }
    }
}