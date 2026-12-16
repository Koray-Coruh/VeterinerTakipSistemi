namespace VeterinerTakipSistemi.Models
{
    public class KullaniciRolViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MevcutRol { get; set; } = "Uye";
        public bool KendiHesabim { get; set; }
    }
}