using Microsoft.AspNetCore.Mvc;
using TatliDukkaniMvc.Veri;
using Microsoft.EntityFrameworkCore;

namespace TatliDukkaniMvc.Controllers;

public class AnaSayfaController : Controller
{
    private readonly TatliDukkaniDbContext _context;

    public AnaSayfaController(TatliDukkaniDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? arama, int? kategoriId)
    {
        var sorgu = _context.TatliKayitlari
            .Include(t => t.Durum)
            .Include(t => t.TatliKategorisi)
            .Include(t => t.PorsiyonBoyu)
            .Where(t => !t.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var aranan = arama.Trim().ToLower();
            sorgu = sorgu.Where(t =>
                (t.TatliAdi != null && t.TatliAdi.ToLower().Contains(aranan)) ||
                (t.TatliKategorisi != null && t.TatliKategorisi.KategoriAdi != null &&
                 t.TatliKategorisi.KategoriAdi.ToLower().Contains(aranan)));
        }

        if (kategoriId.HasValue)
        {
            sorgu = sorgu.Where(t => t.TatliKategorisiId == kategoriId.Value);
        }

        ViewBag.Arama = arama;
        ViewBag.SeciliKategoriId = kategoriId;
        ViewBag.Kategoriler = await _context.TatliKategorileri
            .OrderBy(k => k.KategoriAdi)
            .ToListAsync();

        var liste = await sorgu.OrderByDescending(t => t.Id).ToListAsync();
        return View(liste);
    }

    public IActionResult Hata()
    {
        return View();
    }
}
