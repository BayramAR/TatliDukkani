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
public class SiparisController : Controller
{
    private readonly TatliDukkaniDbContext _context;
    private readonly IWebHostEnvironment _env;

    public SiparisController(TatliDukkaniDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    private int? AktifKullaniciId()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idStr, out var id) ? id : null;
    }

    [HttpGet]
    public async Task<IActionResult> Olustur(int tatliId)
    {
        var tatli = await _context.TatliKayitlari.FindAsync(tatliId);
        if (tatli is null)
        {
            return NotFound();
        }

        var porsiyonlar = await _context.PorsiyonBoylari
            .Where(p => p.AktifMi)
            .OrderBy(p => p.Id)
            .ToListAsync();

        var model = new SiparisOlusturViewModel
        {
            TatliKaydiId = tatli.Id,
            TatliAdi = tatli.TatliAdi,
            Fiyat = tatli.Fiyat,
            PorsiyonBoylari = porsiyonlar.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.BoyAdi
            })
        };

        return View(model);
    }
                                                                                //sipariş oluşturma kısmı

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur(SiparisOlusturViewModel model)
    {
        var kullaniciId = AktifKullaniciId();
        if (kullaniciId is null)
        {
            return RedirectToAction("GirisYap", "Hesap");
        }

        var tatli = await _context.TatliKayitlari.FindAsync(model.TatliKaydiId);
        if (tatli is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            var porsiyonlar = await _context.PorsiyonBoylari
                .Where(p => p.AktifMi)
                .OrderBy(p => p.Id)
                .ToListAsync();

            model.TatliAdi = tatli.TatliAdi;
            model.Fiyat = tatli.Fiyat;
            model.PorsiyonBoylari = porsiyonlar.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.BoyAdi
            });
            return View(model);
        }

        var siparis = new Siparis
        {
            TatliKaydiId = tatli.Id,
            KullaniciId = kullaniciId.Value,
            PorsiyonBoyuId = model.PorsiyonBoyuId,
            Aciklama = model.Aciklama?.Trim(),
            DurumId = 1 // Beklemede
        };

        _context.Siparisler.Add(siparis);
        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = "Siparişiniz alındı. Durumunu Siparişlerim ekranından takip edebilirsiniz.";
        return RedirectToAction(nameof(Siparislerim));
    }

    [Authorize]
    public async Task<IActionResult> Siparislerim()
    {
        if (User.IsInRole("Admin"))
            return RedirectToAction("SiparisYonetimi", "Yonetici");

        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idStr, out var kullaniciId))
            return RedirectToAction("GirisYap", "Hesap");

        var siparisler = await _context.Siparisler
            .Include(s => s.TatliKaydi)
            .Include(s => s.PorsiyonBoyu)
            .Include(s => s.Durum)
            .Include(s => s.Belgeler) // Müşteri yüklediği belgeleri de görüyor
            .Where(s => !s.IsDeleted && s.KullaniciId == kullaniciId)
            .OrderByDescending(s => s.Id)
            .ToListAsync();

        return View(siparisler);
    }


    //belge yükleme kısmı

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BelgeYukle(int siparisId, IFormFile? dosya)
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idStr, out var kullaniciId))
            return RedirectToAction("GirisYap", "Hesap");

        // 1. Sunucu taraflı onay ve sahiplik kontrolü
        var siparis = await _context.Siparisler
            .Include(s => s.Durum)
            .FirstOrDefaultAsync(s => s.Id == siparisId && s.KullaniciId == kullaniciId);

        if (siparis is null)
            return NotFound();

        // Sadece "Onaylandı" durumundaki siparişlere belge yüklenebilir
        if (siparis.Durum?.DurumAdi != "Onaylandı")
        {
            TempData["HataMesaji"] = "Yalnızca Admin tarafından onaylanan siparişlere belge yükleyebilirsiniz.";
            return RedirectToAction(nameof(Siparislerim));
        }

        // 2. Dosya seçilmiş mi kontrolü
        if (dosya is null || dosya.Length == 0)
        {
            TempData["HataMesaji"] = "Lütfen yüklenecek bir dosya seçin.";
            return RedirectToAction(nameof(Siparislerim));
        }

        // 3. Boyut sınırı: Maksimum 5 MB 
        const long maxBoyut = 5 * 1024 * 1024;
        if (dosya.Length > maxBoyut)
        {
            TempData["HataMesaji"] = "Dosya boyutu en fazla 5 MB olabilir.";
            return RedirectToAction(nameof(Siparislerim));
        }

        // 4. İzin verilen uzantılar: .pdf, .docx, .xlsx, .jpg, .png
        var izinliUzantilar = new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".png" };
        var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(uzanti) || !izinliUzantilar.Contains(uzanti))
        {
            TempData["HataMesaji"] = "Sadece .pdf, .docx, .xlsx, .jpg ve .png uzantılı dosyalar yüklenebilir.";
            return RedirectToAction(nameof(Siparislerim));
        }

        // 5. Guid tabanlı benzersiz isimle kaydetme
        var yuklemeKlasoru = Path.Combine(_env.WebRootPath, "Uploads", "Documents");
        if (!Directory.Exists(yuklemeKlasoru))
            Directory.CreateDirectory(yuklemeKlasoru);

        var benzersizDosyaAdi = $"{Guid.NewGuid()}{uzanti}";
        var tamFizikselYol = Path.Combine(yuklemeKlasoru, benzersizDosyaAdi);

        using (var stream = new FileStream(tamFizikselYol, FileMode.Create))
        {
            await dosya.CopyToAsync(stream);
        }

        // 6. Veritabanına kayıt
        var belge = new SiparisBelgesi
        {
            SiparisId = siparis.Id,
            YukleyenKullaniciId = kullaniciId,
            OrijinalDosyaAdi = Path.GetFileName(dosya.FileName),
            DosyaYolu = $"/Uploads/Documents/{benzersizDosyaAdi}",
            YuklenmeTarihi = DateTime.Now
        };

        _context.SiparisBelgeleri.Add(belge);
        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = "Belge başarıyla yüklendi.";
        return RedirectToAction(nameof(Siparislerim));
    }

}