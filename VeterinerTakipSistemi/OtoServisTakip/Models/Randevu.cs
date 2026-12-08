using System.ComponentModel.DataAnnotations;

namespace VeterinerTakipSistemi.Models
{
    public class Randevu
    {
        public int Id { get; set; }

        [Required]
        public DateTime TarihSaat { get; set; }

        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }

        // "Bekliyor", "Onaylandi", "Reddedildi", "Tamamlandi"
        [Required]
        [StringLength(20)]
        public string Durum { get; set; } = "Bekliyor";

        [StringLength(1000)]
        public string? MuayeneNotu { get; set; }

        [Required]
        public int EvcilHayvanId { get; set; }
        public EvcilHayvan? EvcilHayvan { get; set; }

        [Required]
        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        [Required]
        public int HizmetId { get; set; }
        public Hizmet? Hizmet { get; set; }
    }
}