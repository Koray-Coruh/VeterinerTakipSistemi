namespace VeterinerTakipSistemi.Models
{
    public class VeterinerDto
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string? UzmanlikAlani { get; set; }
        public string CalismaSaatleri { get; set; } = string.Empty;
    }

    public class AsiKaydiDto
    {
        public string HayvanAdi { get; set; } = string.Empty;
        public string AsiAdi { get; set; } = string.Empty;
        public string YapildigiTarih { get; set; } = string.Empty;
        public string? SonrakiDozTarihi { get; set; }
    }

    public class CiroRaporuDto
    {
        public string HizmetAdi { get; set; } = string.Empty;
        public int RandevuSayisi { get; set; }
        public decimal ToplamCiro { get; set; }
    }

    public class RandevuOlusturDto
    {
        public int EvcilHayvanId { get; set; }
        public int VeterinerId { get; set; }
        public int HizmetId { get; set; }
        public DateTime RandevuTarihi { get; set; }
    }
}