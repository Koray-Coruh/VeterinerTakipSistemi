using System.ComponentModel.DataAnnotations;

namespace VeterinerTakipSistemi.Models
{
    public class Veteriner
    {
        public int Id { get; set; }
        public string? UserId { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        public string AdSoyad { get; set; } = string.Empty;

        public string? UzmanlikAlani { get; set; }
        public TimeSpan BaslangicSaati { get; set; } = new TimeSpan(9, 0, 0);
        public TimeSpan BitisSaati { get; set; } = new TimeSpan(18, 0, 0);
    }
}