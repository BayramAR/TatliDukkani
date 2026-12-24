using System.ComponentModel.DataAnnotations;

namespace TatliDukkaniMvc.Models;

public class Siparis
{
    public int Id { get; set; }

    [Required]
    public int TatliKaydiId { get; set; }
    public TatliKaydi TatliKaydi { get; set; } = null!;

    [Required]
    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    [Required(ErrorMessage = "Porsiyon boyu seçiniz.")]
    [Display(Name = "Porsiyon Boyu")]
    public int PorsiyonBoyuId { get; set; }
    public PorsiyonBoyu PorsiyonBoyu { get; set; } = null!;

    [StringLength(300)]
    [Display(Name = "Açıklama / Not")]
    public string? Aciklama { get; set; }

    [Required]
    [Display(Name = "Durum")]
    public int DurumId { get; set; } = 1; // 1: Beklemede
    public DurumReferans Durum { get; set; } = null!;
    public ICollection<SiparisBelgesi> Belgeler { get; set; } = new List<SiparisBelgesi>();

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }

}