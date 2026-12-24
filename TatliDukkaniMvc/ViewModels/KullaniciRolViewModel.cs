using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TatliDukkaniMvc.ViewModels
{
    public class KullaniciRolSatirViewModel
    {
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string MevcutRolAdi { get; set; } = string.Empty;
        public int SeciliRolId { get; set; }
        public IEnumerable<SelectListItem> Roller { get; set; } = new List<SelectListItem>();
    }

    public class RolAtamaIstekViewModel
    {
        [Required]
        public int KullaniciId { get; set; }

        [Required]
        public int YeniRolId { get; set; }
    }
}
