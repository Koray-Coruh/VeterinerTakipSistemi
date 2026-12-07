using System.ComponentModel.DataAnnotations;

namespace OtoServisTakip.Models
{
    public class Usta
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        public string UzmanlikAlani { get; set; } = string.Empty; // Örn: Motor, Şanzıman, Elektronik

        [EmailAddress]
        public string? Email { get; set; }
    }
}