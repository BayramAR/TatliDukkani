using Microsoft.AspNetCore.Mvc;

namespace TatliDukkaniMvc.Models;

public class PorsiyonBoyu
{
    public int Id { get; set; }
    public string BoyAdi { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;

    public ICollection<TatliKaydi> TatliKayitlari { get; set; } = new List<TatliKaydi>();
}
