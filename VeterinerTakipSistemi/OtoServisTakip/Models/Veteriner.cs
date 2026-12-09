using System.ComponentModel.DataAnnotations;

namespace VeterinerTakipSistemi.Models
{
    public class Veteriner
    {
        public int Id { get; set; }
        [Required] public string AdSoyad { get; set; } = string.Empty;
        public string? UzmanlikAlani { get; set; }
        public string? CalismaSaatleri { get; set; }
    }
}