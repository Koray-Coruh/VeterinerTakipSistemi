using System.ComponentModel.DataAnnotations;

namespace VeterinerTakipSistemi.Models
{
    public class Hizmet
    {
        public int Id { get; set; }
        [Required] public string Ad { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }
    }
}