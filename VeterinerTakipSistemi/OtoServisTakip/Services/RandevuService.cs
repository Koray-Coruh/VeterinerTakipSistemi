using Microsoft.EntityFrameworkCore;
using VeterinerTakipSistemi.Data;
using VeterinerTakipSistemi.Models;

namespace VeterinerTakipSistemi.Services
{
    public class RandevuService
    {
        private readonly ApplicationDbContext _context;

        public RandevuService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<string>> UygunSaatleriGetirAsync(int veterinerId, int hizmetId, DateTime tarih)
        {
            var veteriner = await _context.Veterinerler.FindAsync(veterinerId);
            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (veteriner == null || hizmet == null) return new List<string>();

            var mevcutRandevular = await _context.Randevular
                .Include(r => r.Hizmet)
                .Where(r => r.VeterinerId == veterinerId && r.RandevuTarihi.Date == tarih.Date && r.Durum != "Reddedildi")
                .ToListAsync();

            var uygunSaatler = new List<string>();
            var baslangic = tarih.Date.Add(veteriner.BaslangicSaati);
            var bitis = tarih.Date.Add(veteriner.BitisSaati);

            while (baslangic.AddMinutes(hizmet.SureDakika) <= bitis)
            {
                var adayBitis = baslangic.AddMinutes(hizmet.SureDakika);
                bool cakismaVar = mevcutRandevular.Any(r =>
                {
                    var rBas = r.RandevuTarihi;
                    var rBit = r.RandevuTarihi.AddMinutes(r.Hizmet?.SureDakika ?? 30);
                    return baslangic < rBit && adayBitis > rBas;
                });

                if (!cakismaVar)
                    uygunSaatler.Add(baslangic.ToString("HH:mm"));

                baslangic = baslangic.AddMinutes(30);
            }

            return uygunSaatler;
        }

        public async Task<(bool Basarili, string Mesaj)> RandevuOlusturAsync(Randevu randevu)
        {
            var veteriner = await _context.Veterinerler.FindAsync(randevu.VeterinerId);
            var hizmet = await _context.Hizmetler.FindAsync(randevu.HizmetId);
            if (veteriner == null || hizmet == null)
                return (false, "Geçersiz veteriner veya hizmet seçimi.");

            var saat = randevu.RandevuTarihi.TimeOfDay;
            if (saat < veteriner.BaslangicSaati || saat.Add(TimeSpan.FromMinutes(hizmet.SureDakika)) > veteriner.BitisSaati)
                return (false, $"Seçilen saat hekimin çalışma saatleri ({veteriner.BaslangicSaati:hh\\:mm} - {veteriner.BitisSaati:hh\\:mm}) dışındadır.");

            var yeniBas = randevu.RandevuTarihi;
            var yeniBit = yeniBas.AddMinutes(hizmet.SureDakika);

            var mevcutRandevular = await _context.Randevular
                .Include(r => r.Hizmet)
                .Where(r => r.VeterinerId == randevu.VeterinerId && r.RandevuTarihi.Date == yeniBas.Date && r.Durum != "Reddedildi")
                .ToListAsync();

            bool cakismaVar = mevcutRandevular.Any(r =>
            {
                var rBas = r.RandevuTarihi;
                var rBit = r.RandevuTarihi.AddMinutes(r.Hizmet?.SureDakika ?? 30);
                return yeniBas < rBit && yeniBit > rBas;
            });

            if (cakismaVar)
                return (false, "Seçilen tarih ve saatte veterinerin başka bir randevusu bulunmaktadır.");

            randevu.Ucret = hizmet.Ucret;
            randevu.Durum = "Bekliyor";

            _context.Randevular.Add(randevu);
            await _context.SaveChangesAsync();
            return (true, "Randevu başarıyla oluşturuldu (Onay bekliyor).");
        }

        public async Task<(bool Basarili, string Mesaj)> RandevuGuncelleAsync(int id, Randevu guncel, bool isStaff)
        {
            var mevcut = await _context.Randevular.FindAsync(id);
            if (mevcut == null)
                return (false, "Randevu kaydı bulunamadı.");

            var veteriner = await _context.Veterinerler.FindAsync(guncel.VeterinerId);
            var hizmet = await _context.Hizmetler.FindAsync(guncel.HizmetId);
            if (veteriner == null || hizmet == null)
                return (false, "Geçersiz veteriner veya hizmet seçimi.");

            var saat = guncel.RandevuTarihi.TimeOfDay;
            if (saat < veteriner.BaslangicSaati || saat.Add(TimeSpan.FromMinutes(hizmet.SureDakika)) > veteriner.BitisSaati)
                return (false, $"Seçilen saat hekimin çalışma saatleri ({veteriner.BaslangicSaati:hh\\:mm} - {veteriner.BitisSaati:hh\\:mm}) dışındadır.");

            var yeniBas = guncel.RandevuTarihi;
            var yeniBit = yeniBas.AddMinutes(hizmet.SureDakika);

            var mevcutRandevular = await _context.Randevular
                .Include(r => r.Hizmet)
                .Where(r => r.Id != id && r.VeterinerId == guncel.VeterinerId && r.RandevuTarihi.Date == yeniBas.Date && r.Durum != "Reddedildi")
                .ToListAsync();

            bool cakismaVar = mevcutRandevular.Any(r =>
            {
                var rBas = r.RandevuTarihi;
                var rBit = r.RandevuTarihi.AddMinutes(r.Hizmet?.SureDakika ?? 30);
                return yeniBas < rBit && yeniBit > rBas;
            });

            if (cakismaVar)
                return (false, "Seçilen tarih ve saatte veterinerin başka bir randevusu bulunmaktadır.");

            mevcut.EvcilHayvanId = guncel.EvcilHayvanId;
            mevcut.VeterinerId = guncel.VeterinerId;
            mevcut.HizmetId = guncel.HizmetId;
            mevcut.RandevuTarihi = guncel.RandevuTarihi;
            mevcut.Ucret = hizmet.Ucret;
            if (!isStaff)
                mevcut.Durum = "Bekliyor";

            await _context.SaveChangesAsync();
            return (true, "Randevu başarıyla güncellendi.");
        }
    }
}