using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TatliDukkaniMvc.Models;
using TatliDukkaniMvc.Veri;
using TatliDukkaniMvc.ViewModels;

namespace TatliDukkaniMvc.Controllers;

public class HesapController : Controller
{
    private readonly TatliDukkaniDbContext _context;
    private readonly PasswordHasher<Kullanici> _passwordHasher;

    public HesapController(TatliDukkaniDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<Kullanici>();
    }

    [HttpGet]
    public IActionResult KayitOl()
    {
        return View(new KayitViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]    //hatalıysa yada eksikse istek çaışmaz
    public async Task<IActionResult> KayitOl(KayitViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var epostaNormalize = model.Eposta.Trim().ToLowerInvariant();
        var kayitliMi = await _context.Kullanicilar
            .AnyAsync(k => k.Eposta.ToLower() == epostaNormalize);

        if (kayitliMi)
        {
            ModelState.AddModelError(nameof(model.Eposta), "Bu e-posta adresi ile zaten kayıtlı bir kullanıcı var.");
            return View(model);
        }

        var varsayilanRol = await _context.Roller.FirstOrDefaultAsync(r => r.RolAdi == "Uye");
        if (varsayilanRol is null)
        {
            ModelState.AddModelError(string.Empty, "Varsayılan kullanıcı rolü bulunamadı.");
            return View(model);
        }

        var yeniKullanici = new Kullanici
        {
            AdSoyad = model.AdSoyad.Trim(),
            Eposta = epostaNormalize,
            RolId = varsayilanRol.Id
        };
        yeniKullanici.SifreHash = _passwordHasher.HashPassword(yeniKullanici, model.Sifre);

        _context.Kullanicilar.Add(yeniKullanici);
        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = "Kaydınız başarıyla oluşturuldu. Giriş yapabilirsiniz.";
        return RedirectToAction(nameof(GirisYap));
    }

    [HttpGet]
    public IActionResult GirisYap()
    {
        return View(new GirisViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GirisYap(GirisViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var epostaNormalize = model.Eposta.Trim().ToLowerInvariant();
        var kullanici = await _context.Kullanicilar
            .Include(k => k.Rol)
            .FirstOrDefaultAsync(k => k.Eposta.ToLower() == epostaNormalize);

        if (kullanici is null)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        var sifreSonuc = _passwordHasher.VerifyHashedPassword(kullanici, kullanici.SifreHash, model.Sifre);
        if (sifreSonuc == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
            new(ClaimTypes.Name, kullanici.AdSoyad),
            new(ClaimTypes.Email, kullanici.Eposta),
            new(ClaimTypes.Role, kullanici.Rol.RolAdi)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = model.BeniHatirla });

        return RedirectToAction("Index", "AnaSayfa");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CikisYap()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(GirisYap));
    }

    [HttpGet]
    public IActionResult ErisimReddedildi()
    {
        return View();
    }
}