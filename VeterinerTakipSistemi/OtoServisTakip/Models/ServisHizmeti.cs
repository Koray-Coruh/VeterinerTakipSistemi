using System.ComponentModel.DataAnnotations;

namespace OtoServisTakip.Models
{
    public class ServisHizmeti
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100)]
        public string Ad { get; set; } = string.Empty; // Örn: Periyodik Bakım, Şanzıman Yağı Değişimi

        [Required]
        [Range(15, 600, ErrorMessage = "Süre 15 ile 600 dakika arasında olmalıdır.")]
        public int SureDakika { get; set; }

        [Required]
        [Range(0, 500000)]
        public decimal Ucret { get; set; }
    }
}