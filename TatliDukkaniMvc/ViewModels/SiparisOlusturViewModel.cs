using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TatliDukkaniMvc.ViewModels;

public class SiparisOlusturViewModel
{
    public int TatliKaydiId { get; set; }
    public string TatliAdi { get; set; } = string.Empty;
    public decimal Fiyat { get; set; }


    [Required(ErrorMessage = "Porsiyon boyu seçiniz.")]
    [Display(Name = "Porsiyon Boyu")]
    public int PorsiyonBoyuId { get; set; }

    [StringLength(300)]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    public IEnumerable<SelectListItem> PorsiyonBoylari { get; set; } = Enumerable.Empty<SelectListItem>();
}