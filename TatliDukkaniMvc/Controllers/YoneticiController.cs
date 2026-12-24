using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TatliDukkaniMvc.Veri;
using TatliDukkaniMvc.ViewModels;
using ClosedXML.Excel;


namespace TatliDukkaniMvc.Controllers;

[Authorize(Roles = "Admin")]
public class YoneticiController : Controller
{
    private readonly TatliDukkaniDbContext _context;

    public YoneticiController(TatliDukkaniDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> DurumYonetimi()
    {
        var durumlar = await _context.DurumReferanslari.OrderBy(d => d.Id).ToListAsync();
        ViewBag.DurumListesi = durumlar
            .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.DurumAdi })
            .ToList();

        var kayitlar = await _context.TatliKayitlari
            .Include(t => t.Durum)
            .Include(t => t.TatliKategorisi)
            .Include(t => t.PorsiyonBoyu)
            .OrderByDescending(t => t.Id)
            .ToListAsync();

        return View(kayitlar);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DurumGuncelle(int id, int yeniDurumId)
    {
        var kayit = await _context.TatliKayitlari.FindAsync(id);
        var durumVarMi = await _context.DurumReferanslari.AnyAsync(d => d.Id == yeniDurumId);

        if (kayit is not null && durumVarMi)
        {
            kayit.DurumId = yeniDurumId;
            await _context.SaveChangesAsync();
            TempData["BasariMesaji"] = "Kayıt durumu güncellendi.";
        }

        return RedirectToAction(nameof(DurumYonetimi));
    }


    [HttpGet]
    public async Task<IActionResult> KullaniciRolleri()
    {
        var roller = await _context.Roller.OrderBy(r => r.Id).ToListAsync();
        var kullanicilar = await _context.Kullanicilar
            .Include(k => k.Rol)
            .OrderBy(k => k.Id)
            .ToListAsync();

        var liste = kullanicilar.Select(k => new KullaniciRolSatirViewModel
        {
            KullaniciId = k.Id,
            AdSoyad = k.AdSoyad,
            Eposta = k.Eposta,
            MevcutRolAdi = k.Rol.RolAdi,
            SeciliRolId = k.RolId,
            Roller = roller.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.RolAdi
            }).ToList()
        }).ToList();

        return View(liste);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RolGuncelle(RolAtamaIstekViewModel istek)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(KullaniciRolleri));
        }

        var kullanici = await _context.Kullanicilar
            .Include(k => k.Rol)
            .FirstOrDefaultAsync(k => k.Id == istek.KullaniciId);

        var yeniRol = await _context.Roller.FindAsync(istek.YeniRolId);

        if (kullanici is null || yeniRol is null)
        {
            return RedirectToAction(nameof(KullaniciRolleri));
        }

        // Temel Yönetici Koruması: Admin kendi yöneticilik yetkisini kaldırmasın
        var aktifKullaniciIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(aktifKullaniciIdStr, out var aktifKullaniciId) &&
            aktifKullaniciId == kullanici.Id &&
            kullanici.Rol.RolAdi == "Admin" &&
            yeniRol.RolAdi != "Admin")
        {
            TempData["HataMesaji"] = "Kendi Admin yetkinizi kaldıramazsınız.";
            return RedirectToAction(nameof(KullaniciRolleri));
        }

        kullanici.RolId = yeniRol.Id;
        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = $"{kullanici.AdSoyad} kullanıcısının rolü '{yeniRol.RolAdi}' olarak güncellendi.";
        return RedirectToAction(nameof(KullaniciRolleri));
    }



    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SiparisYonetimi(int? durumId, string? arama)
    {
        var sorgu = _context.Siparisler
            .Include(s => s.Kullanici)
            .Include(s => s.TatliKaydi)
            .Include(s => s.PorsiyonBoyu)
            .Include(s => s.Durum)
            .Include(s => s.Belgeler)
             .Where(s => !s.IsDeleted)
            .AsQueryable();

        if (durumId.HasValue)
            sorgu = sorgu.Where(s => s.DurumId == durumId.Value);

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var aranan = arama.Trim().ToLower();
            sorgu = sorgu.Where(s =>
                (s.Kullanici != null && s.Kullanici.AdSoyad.ToLower().Contains(aranan)) ||
                (s.TatliKaydi != null && s.TatliKaydi.TatliAdi.ToLower().Contains(aranan)));
        }
        var durumlar = await _context.DurumReferanslari
            .OrderBy(d => d.Id)
            .ToListAsync();

        ViewBag.DurumListesi = durumlar
            .Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.DurumAdi
            })
            .ToList();

        var siparisler = await sorgu.OrderByDescending(s => s.Id).ToListAsync();
        return View(siparisler);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ExcelIndir(int? durumId, string? arama)
    {
        var sorgu = _context.Siparisler
            .Include(s => s.Kullanici)
            .Include(s => s.TatliKaydi)
            .Include(s => s.PorsiyonBoyu)
            .Include(s => s.Durum)
            .Include(s => s.Belgeler)
            .Where(s => !s.IsDeleted)
            .AsQueryable();

        // 1. Ekrandaki filtrelerle birebir aynı filtreleme
        if (durumId.HasValue)
            sorgu = sorgu.Where(s => s.DurumId == durumId.Value);

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var aranan = arama.Trim().ToLower();
            sorgu = sorgu.Where(s =>
                (s.Kullanici != null && s.Kullanici.AdSoyad.ToLower().Contains(aranan)) ||
                (s.TatliKaydi != null && s.TatliKaydi.TatliAdi.ToLower().Contains(aranan)));
        }

        var liste = await sorgu.OrderByDescending(s => s.Id).ToListAsync();

        // 2. ClosedXML ile Excel çalışma kitabı oluşturma
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Sipariş Listesi");

        // 3. Başlık satırı (1. satır)
        string[] basliklar = { "Sipariş No", "Müşteri", "Tatlı", "Porsiyon", "Açıklama", "Durum", "Belge Sayısı", "Tarih" };
        for (int i = 0; i < basliklar.Length; i++)
        {
            ws.Cell(1, i + 1).Value = basliklar[i];
        }

        // Başlık biçimlendirme: Kalın (Bold) + Arka plan rengi
        var baslikAlani = ws.Range(1, 1, 1, basliklar.Length);
        baslikAlani.Style.Font.Bold = true;
        baslikAlani.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;
        baslikAlani.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

       
        // 4. Veri Satırları
        int satir = 2;
        int siraNo = 1;
        foreach (var s in liste)
        {
            ws.Cell(satir, 1).Value = siraNo;
            ws.Cell(satir, 2).Value = s.Kullanici?.AdSoyad ?? "-";
            ws.Cell(satir, 3).Value = s.TatliKaydi?.TatliAdi ?? "-";
            ws.Cell(satir, 4).Value = s.PorsiyonBoyu?.BoyAdi ?? "-";
            ws.Cell(satir, 5).Value = string.IsNullOrWhiteSpace(s.Aciklama) ? "-" : s.Aciklama;
            ws.Cell(satir, 6).Value = s.Durum?.DurumAdi ?? "-";
            ws.Cell(satir, 7).Value = s.Belgeler?.Count ?? 0;
            ws.Cell(satir, 8).Value = s.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm");
            satir++;
            siraNo++;
        }

        // 5. Sütun genişliklerini içeriğe göre otomatik ayarla (AutoFit)
        ws.Columns().AdjustToContents();

        // 6. Dinamik tarihli dosya adıyla FileResult döndür
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        var icerik = stream.ToArray();

        var dosyaAdi = $"Kayit_Listesi_{DateTime.Now:yyyyMMdd}.xlsx";
        return File(
            icerik,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            dosyaAdi);
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SiparisDurumGuncelle(int id, int yeniDurumId)
    {
        var siparis = await _context.Siparisler.FindAsync(id);
        var durumVarMi = await _context.DurumReferanslari.AnyAsync(d => d.Id == yeniDurumId);

        if (siparis is not null && durumVarMi)
        {
            siparis.DurumId = yeniDurumId;
            await _context.SaveChangesAsync();
            TempData["BasariMesaji"] = "Sipariş durumu güncellendi.";
        }

        return RedirectToAction(nameof(SiparisYonetimi));
    }


    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> BelgeIndir(int belgeId)
    {
        var belge = await _context.SiparisBelgeleri.FindAsync(belgeId);
        if (belge is null)
            return NotFound();

        var relativePath = belge.DosyaYolu.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);

        if (!System.IO.File.Exists(fullPath))
            return NotFound();

        return PhysicalFile(fullPath, "application/octet-stream", belge.OrijinalDosyaAdi);
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SiparisSil(int id)
    {
        var siparis = await _context.Siparisler.FindAsync(id);
        if (siparis is null)
            return NotFound();

        siparis.IsDeleted = true;
        siparis.DeletedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = "Sipariş çöp kutusuna taşındı.";
        return RedirectToAction(nameof(SiparisYonetimi));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SilinenSiparisler()
    {
        var silinenler = await _context.Siparisler
            .Include(s => s.Kullanici)
            .Include(s => s.TatliKaydi)
            .Include(s => s.PorsiyonBoyu)
            .Include(s => s.Durum)
            .Where(s => s.IsDeleted)
           .OrderByDescending(s => s.DeletedAt ?? DateTime.MinValue)
            .ToListAsync();

        return View(silinenler);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SiparisGeriYukle(int id)
    {
        var siparis = await _context.Siparisler.FindAsync(id);
        if (siparis is null)
            return NotFound();

        siparis.IsDeleted = false;
        siparis.DeletedAt = null;
        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = "Sipariş geri yüklendi.";
        return RedirectToAction(nameof(SilinenSiparisler));
    }


}