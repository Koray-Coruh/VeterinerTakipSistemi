namespace VeterinerTakipSistemi.Models
{
    public class HizmetCiroOzet
    {
        public string HizmetAdi { get; set; } = string.Empty;
        public int RandevuSayisi { get; set; }
        public decimal ToplamCiro { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int ToplamKullanici { get; set; }
        public int ToplamEvcilHayvan { get; set; }
        public int ToplamVeteriner { get; set; }
        public int ToplamHizmet { get; set; }
        public int ToplamRandevu { get; set; }
        public int BekleyenRandevuSayisi { get; set; }
        public int BekleyenAsiSayisi { get; set; }
        public decimal ToplamCiro { get; set; }

        public List<Randevu> BekleyenRandevular { get; set; } = new();
        public List<AsiKaydi> BekleyenAsilar { get; set; } = new();
        public List<AsiKaydi> YaklasanAsilar { get; set; } = new();
        public List<HizmetCiroOzet> HizmetCiroDagilimi { get; set; } = new();
    }
}