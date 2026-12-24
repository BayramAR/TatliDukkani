using Microsoft.AspNetCore.Mvc;

namespace TatliDukkaniMvc.Models
{

    public class DurumReferans
    {
        public int Id { get; set; }
        public string DurumAdi { get; set; } = string.Empty;
        public string? Aciklama { get; set; }

        public ICollection<TatliKaydi> TatliKayitlari { get; set; } = new List<TatliKaydi>();
    }
}
