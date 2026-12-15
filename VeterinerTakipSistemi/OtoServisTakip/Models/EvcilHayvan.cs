using System.ComponentModel.DataAnnotations;

namespace VeterinerTakipSistemi.Models
{
    public class EvcilHayvan
    {
        public int Id { get; set; }

        public string SahipId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [StringLength(100)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür zorunludur (Örn: Kedi, Köpek).")]
        [StringLength(50)]
        public string Tur { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Irk { get; set; }

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime DogumTarihi { get; set; }

        [Range(0.1, 200, ErrorMessage = "Geçerli bir kilo giriniz.")]
        public double Kilo { get; set; }
    }
}