using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerTakipSistemi.Models
{
    public class EvcilHayvan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(50)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür zorunludur (örn: Kedi, Köpek).")]
        [StringLength(50)]
        public string Tur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Irk bilgisi zorunludur.")]
        [StringLength(50)]
        public string Irk { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime DogumTarihi { get; set; }

        [Range(0.1, 200, ErrorMessage = "Kilo 0.1 ile 200 kg arasında olmalıdır.")]
        public double Kilo { get; set; }

        public string? FotoUrl { get; set; }

        // Hayvan sahibi (Identity kullanıcısı)
        [Required]
        public string SahipId { get; set; } = string.Empty;
        public IdentityUser? Sahip { get; set; }

        public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    }
}