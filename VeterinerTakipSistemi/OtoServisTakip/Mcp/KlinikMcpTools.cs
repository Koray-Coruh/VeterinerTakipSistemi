using System.ComponentModel;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using VeterinerTakipSistemi.Data;
using VeterinerTakipSistemi.Models;
using VeterinerTakipSistemi.Services;

namespace VeterinerTakipSistemi.Mcp
{
    [McpServerToolType]
    public class KlinikMcpTools
    {
        private readonly ApplicationDbContext _context;
        private readonly RandevuService _randevuService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public KlinikMcpTools(
            ApplicationDbContext context,
            RandevuService randevuService,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _randevuService = randevuService;
            _httpContextAccessor = httpContextAccessor;
        }

        private string? GetCurrentUserId() =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        private bool IsStaff() =>
            _httpContextAccessor.HttpContext?.User?.IsInRole("Admin") == true ||
            _httpContextAccessor.HttpContext?.User?.IsInRole("Veteriner") == true;

        [McpServerTool(Name = "uygun_saatler")]
        [Description("Belirli bir hizmet ve tarih için boş olan veteriner hekimleri ve uygun randevu saatlerini listeler.")]
        public async Task<string> UygunSaatler(
            [Description("Hizmet ID")] int hizmetId,
            [Description("Tarih (YYYY-MM-DD formatında)")] string tarih)
        {
            if (!DateTime.TryParse(tarih, out var secilenTarih))
                return "Geçersiz tarih formatı. Lütfen YYYY-MM-DD formatında giriniz.";

            var veterinerler = await _context.Veterinerler.ToListAsync();
            var sonuc = new List<object>();

            foreach (var vet in veterinerler)
            {
                var saatler = await _randevuService.UygunSaatleriGetirAsync(vet.Id, hizmetId, secilenTarih);
                if (saatler.Any())
                {
                    sonuc.Add(new
                    {
                        VeterinerId = vet.Id,
                        Veteriner = vet.AdSoyad,
                        Uzmanlik = vet.UzmanlikAlani,
                        UygunSaatler = saatler
                    });
                }
            }

            if (!sonuc.Any())
                return "Seçilen tarih ve hizmet için uygun saat bulunamadı.";

            return JsonSerializer.Serialize(sonuc);
        }

        [McpServerTool(Name = "asi_takvimi")]
        [Description("Giriş yapan kullanıcının evcil hayvanının geçmiş ve yaklaşan aşı kayıtlarını döndürür.")]
        public async Task<string> AsiTakvimi(
            [Description("Evcil hayvanın adı")] string hayvanAdi)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return "Yetkisiz erişim. Lütfen giriş yapın.";

            var query = _context.EvcilHayvanlar.Where(e => e.Ad.ToLower() == hayvanAdi.ToLower());

            if (!IsStaff())
                query = query.Where(e => e.SahipId == userId);

            var hayvan = await query.FirstOrDefaultAsync();
            if (hayvan == null)
                return $"'{hayvanAdi}' adlı size ait bir evcil hayvan bulunamadı.";

            var asilar = await _context.AsiKayitlari
                .Where(a => a.EvcilHayvanId == hayvan.Id)
                .OrderByDescending(a => a.YapildigiTarih)
                .Select(a => new
                {
                    a.AsiAdi,
                    YapildigiTarih = a.YapildigiTarih.ToString("yyyy-MM-dd"),
                    SonrakiDozTarihi = a.SonrakiDozTarihi.HasValue ? a.SonrakiDozTarihi.Value.ToString("yyyy-MM-dd") : "Belirtilmemiş"
                })
                .ToListAsync();

            return JsonSerializer.Serialize(new { Hayvan = hayvan.Ad, Asilar = asilar });
        }

        [McpServerTool(Name = "randevu_olustur")]
        [Description("Bekliyor durumunda yeni bir veteriner randevusu oluşturur; çakışma varsa nedenini açıklar.")]
        public async Task<string> RandevuOlustur(
            [Description("Evcil hayvan ID")] int evcilHayvanId,
            [Description("Veteriner hekim ID")] int veterinerId,
            [Description("Hizmet ID")] int hizmetId,
            [Description("Randevu tarih ve saati (YYYY-MM-DD HH:mm)")] string randevuTarihi)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return "Yetkisiz erişim. Lütfen giriş yapın.";

            if (!DateTime.TryParse(randevuTarihi, out var tarih))
                return "Geçersiz tarih formatı. Örnek: 2026-12-20 14:00";

            var hayvan = await _context.EvcilHayvanlar.FindAsync(evcilHayvanId);
            if (hayvan == null || (!IsStaff() && hayvan.SahipId != userId))
                return "Bu evcil hayvan için randevu oluşturma yetkiniz yok veya kayıt bulunamadı.";

            var randevu = new Randevu
            {
                EvcilHayvanId = evcilHayvanId,
                VeterinerId = veterinerId,
                HizmetId = hizmetId,
                RandevuTarihi = tarih
            };

            var (basarili, mesaj) = await _randevuService.RandevuOlusturAsync(randevu);
            return basarili ? $"Başarılı: {mesaj} (Randevu ID: {randevu.Id})" : $"Hata: {mesaj}";
        }
    }
}