using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TatliDukkaniMvc.Models;
using TatliDukkaniMvc.Veri;
using TatliDukkaniMvc.ViewModels;

namespace TatliDukkaniMvc.Controllers;

[Authorize]
public class TatliController : Controller
{
    private readonly TatliDukkaniDbContext _context;

    public TatliController(TatliDukkaniDbContext context)
    {
        _context = context;
    }

    private async Task ListeleriDoldurAsync(TatliFormViewModel model)
    {
        var durumlar = await _context.DurumReferanslari.OrderBy(d => d.Id).ToListAsync();
        var kategoriler = await _context.TatliKategorileri.Where(k => k.AktifMi).OrderBy(k => k.Id).ToListAsync();
        var porsiyonlar = await _context.PorsiyonBoylari.Where(p => p.AktifMi).OrderBy(p => p.Id).ToListAsync();

        model.Durumlar = durumlar.Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.DurumAdi });
        model.Kategoriler = kategoriler.Select(k => new SelectListItem { Value = k.Id.ToString(), Text = k.KategoriAdi });
        model.PorsiyonBoylari = porsiyonlar.Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.BoyAdi });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        var model = new TatliFormViewModel
        {
            DurumId = 1
        };
        await ListeleriDoldurAsync(model);
        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(TatliFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await ListeleriDoldurAsync(model);
            return View(model);
        }

        int? kullaniciId = null;
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(idStr, out var parsedId))
        {
            kullaniciId = parsedId;
        }
        // Ekle [HttpPost] içinde:
        var tatli = new TatliKaydi
        {
            TatliAdi = model.TatliAdi,
            Fiyat = model.Fiyat,
            TatliKategorisiId = model.TatliKategorisiId,
            PorsiyonBoyuId = model.PorsiyonBoyuId,
            Aciklama = model.Aciklama,
            AdminNotu = model.Aciklama // Tatlı oluşturulurken girilen açıklama buraya aktarılır
        };


        _context.TatliKayitlari.Add(tatli);
        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = "Tatlı kaydı eklendi.";
        return RedirectToAction("Index", "AnaSayfa");
    }

    [HttpGet]
    public async Task<IActionResult> Guncelle(int id)
    {
        var kayit = await _context.TatliKayitlari.FindAsync(id);
        if (kayit is null)
        {
            return NotFound();
        }

        var model = new TatliFormViewModel
        {
            Id = kayit.Id,
            TatliAdi = kayit.TatliAdi,
            Aciklama = kayit.Aciklama,
            Fiyat = kayit.Fiyat,
            DurumId = kayit.DurumId,
            TatliKategorisiId = kayit.TatliKategorisiId,
            PorsiyonBoyuId = kayit.PorsiyonBoyuId
        };

        await ListeleriDoldurAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guncelle(TatliFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await ListeleriDoldurAsync(model);
            return View(model);
        }

        var kayit = await _context.TatliKayitlari.FindAsync(model.Id);
        if (kayit is null)
        {
            return NotFound();
        }

        kayit.TatliAdi = model.TatliAdi.Trim();
        kayit.Aciklama = model.Aciklama?.Trim();
        kayit.Fiyat = model.Fiyat;
        kayit.DurumId = model.DurumId;
        kayit.TatliKategorisiId = model.TatliKategorisiId;
        kayit.PorsiyonBoyuId = model.PorsiyonBoyuId;

        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = "Tatlı kaydı güncellendi.";
        return RedirectToAction("Index", "AnaSayfa");
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var kayit = await _context.TatliKayitlari
            .Include(t => t.Durum)
            .Include(t => t.TatliKategorisi)
            .Include(t => t.PorsiyonBoyu)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (kayit is null)
        {
            return NotFound();
        }

        return View(kayit);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var tatli = await _context.TatliKayitlari.FindAsync(id);
        if (tatli is null)
            return NotFound();

        tatli.IsDeleted = true;
        tatli.DeletedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = "Tatlı kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }
}