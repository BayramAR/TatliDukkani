using System.ComponentModel.DataAnnotations;

namespace TatliDukkaniMvc.Models
{
    public class SiparisBelgesi
    {
        public int Id { get; set; }

        public int SiparisId { get; set; }
        public Siparis? Siparis { get; set; }

        public int YukleyenKullaniciId { get; set; }
        public Kullanici? YukleyenKullanici { get; set; }

        [Required]
        [StringLength(255)]
        public string OrijinalDosyaAdi { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string DosyaYolu { get; set; } = string.Empty;

        public DateTime YuklenmeTarihi { get; set; } = DateTime.Now;
    }
}
