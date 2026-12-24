using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TatliDukkaniMvc.Models;

public class TatliKaydi
{
    public int Id { get; set; }
    public string TatliAdi { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public decimal Fiyat { get; set; }

    public int DurumId { get; set; }
    public DurumReferans Durum { get; set; } = null!;

    public int TatliKategorisiId { get; set; }
    public TatliKategorisi TatliKategorisi { get; set; } = null!;

    public int PorsiyonBoyuId { get; set; }
    public PorsiyonBoyu PorsiyonBoyu { get; set; } = null!;

    public int? OlusturanKullaniciId { get; set; }
    public Kullanici? OlusturanKullanici { get; set; }

    [StringLength(250)]
    [Display(Name = "Admin Notu")]
    public string? AdminNotu { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }


}