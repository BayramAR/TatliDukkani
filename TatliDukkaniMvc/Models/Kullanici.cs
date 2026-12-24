using Microsoft.AspNetCore.Mvc;

namespace TatliDukkaniMvc.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string SifreHash { get; set; } = string.Empty;

        public int RolId { get; set; }
        public Rol Rol { get; set; } = null!;

        public ICollection<TatliKaydi> TatliKayitlari { get; set; } = new List<TatliKaydi>();
    }
}

