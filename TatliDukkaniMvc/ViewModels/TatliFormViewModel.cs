using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;


namespace TatliDukkaniMvc.ViewModels
{
    public class TatliFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tatlı adı zorunludur.")]
        [StringLength(120, ErrorMessage = "Tatlı adı en fazla 120 karakter olabilir.")]
        [Display(Name = "Tatlı Adı")]
        public string TatliAdi { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Required(ErrorMessage = "Fiyat alanı zorunludur.")]
        [Range(0.01, 100000, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
        [Display(Name = "Fiyat (₺)")]
        public decimal Fiyat { get; set; }

        [Required(ErrorMessage = "Durum seçimi zorunludur.")]
        [Display(Name = "Durum")]
        public int DurumId { get; set; }

        [Required(ErrorMessage = "Tatlı kategorisi seçimi zorunludur.")]
        [Display(Name = "Tatlı Kategorisi")]
        public int TatliKategorisiId { get; set; }

        [Required(ErrorMessage = "Porsiyon boyu seçimi zorunludur.")]
        [Display(Name = "Porsiyon Boyu")]
        public int PorsiyonBoyuId { get; set; }

        public IEnumerable<SelectListItem> Durumlar { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Kategoriler { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> PorsiyonBoylari { get; set; } = new List<SelectListItem>();
    }
}
