using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using TatliDukkaniMvc.Models;

namespace TatliDukkaniMvc.Veri;

public class TatliDukkaniDbContext : DbContext
{
    public TatliDukkaniDbContext(DbContextOptions<TatliDukkaniDbContext> options) : base(options)
    {
    }

    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Rol> Roller => Set<Rol>();
    public DbSet<DurumReferans> DurumReferanslari => Set<DurumReferans>();
    public DbSet<TatliKategorisi> TatliKategorileri => Set<TatliKategorisi>();
    public DbSet<PorsiyonBoyu> PorsiyonBoylari => Set<PorsiyonBoyu>();
    public DbSet<TatliKaydi> TatliKayitlari => Set<TatliKaydi>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisBelgesi> SiparisBelgeleri => Set<SiparisBelgesi>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Rol>()
            .HasIndex(r => r.RolAdi)
            .IsUnique();

        modelBuilder.Entity<Kullanici>()
            .HasIndex(k => k.Eposta)
            .IsUnique();

        modelBuilder.Entity<Kullanici>()
            .HasOne(k => k.Rol)
            .WithMany(r => r.Kullanicilar)
            .HasForeignKey(k => k.RolId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TatliKaydi>()
            .Property(t => t.Fiyat)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<TatliKaydi>()
            .HasOne(t => t.Durum)
            .WithMany(d => d.TatliKayitlari)
            .HasForeignKey(t => t.DurumId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TatliKaydi>()
            .HasOne(t => t.TatliKategorisi)
            .WithMany(k => k.TatliKayitlari)
            .HasForeignKey(t => t.TatliKategorisiId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TatliKaydi>()
            .HasOne(t => t.PorsiyonBoyu)
            .WithMany(p => p.TatliKayitlari)
            .HasForeignKey(t => t.PorsiyonBoyuId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TatliKaydi>()
            .HasOne(t => t.OlusturanKullanici)
            .WithMany(k => k.TatliKayitlari)
            .HasForeignKey(t => t.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.SetNull);

        // Roller (Seed)
        modelBuilder.Entity<Rol>().HasData(
            new Rol { Id = 1, RolAdi = "Admin" },
            new Rol { Id = 2, RolAdi = "Uye" }
        );

        // Durum Referans Tablosu (Seed: 1-4)
        modelBuilder.Entity<DurumReferans>().HasData(
            new DurumReferans { Id = 1, DurumAdi = "Beklemede", Aciklama = "Yeni oluşturuldu, onay bekliyor." },
            new DurumReferans { Id = 2, DurumAdi = "İnceleniyor", Aciklama = "Yönetici tarafından inceleniyor." },
            new DurumReferans { Id = 3, DurumAdi = "Onaylandı", Aciklama = "Onaylandı ve aktif." },
            new DurumReferans { Id = 4, DurumAdi = "Reddedildi", Aciklama = "Uygun bulunmadığı için reddedildi." }
        );

        // Yardımcı Tablo 1: Tatlı Kategorileri (Seed)
        modelBuilder.Entity<TatliKategorisi>().HasData(
            new TatliKategorisi { Id = 1, KategoriAdi = "Sütlü Tatlılar", AktifMi = true },
            new TatliKategorisi { Id = 2, KategoriAdi = "Şerbetli Tatlılar", AktifMi = true },
            new TatliKategorisi { Id = 3, KategoriAdi = "Pastalar & Kekler", AktifMi = true }
        );

        // Yardımcı Tablo 2: Porsiyon Boyları (Seed)
        // Yardımcı Tablo 2: Porsiyon Boyları (Seed)
        modelBuilder.Entity<PorsiyonBoyu>().HasData(
            new PorsiyonBoyu { Id = 1, BoyAdi = "Tek Porsiyon", AktifMi = true },
            new PorsiyonBoyu { Id = 2, BoyAdi = "2 Kişilik", AktifMi = true },
            new PorsiyonBoyu { Id = 3, BoyAdi = "Tepsi / Aile", AktifMi = true }
        );

        // Varsayılan Admin Kullanıcısı (Seed)
        // Varsayılan Admin Kullanıcısı (Seed)
        modelBuilder.Entity<Kullanici>().HasData(
            new Kullanici
            {
                Id = 1,
                AdSoyad = "Dükkan Yöneticisi",
                Eposta = "admin@tatlidukkani.local",
                RolId = 1,
                SifreHash = "AQAAAAIAAYagAAAAEJH7k7m2k8m4v9x2z1c5b7n3q8w0e4r6t2y9u1i3o5p7a9s2d4f6g8h0j2k4l6=="
            }
        );
        modelBuilder.Entity<Siparis>(entity =>
        {
            entity.ToTable("Siparisler");

            entity.HasOne(s => s.TatliKaydi)
                .WithMany()
                .HasForeignKey(s => s.TatliKaydiId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Kullanici)
                .WithMany()
                .HasForeignKey(s => s.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.PorsiyonBoyu)
                .WithMany()
                .HasForeignKey(s => s.PorsiyonBoyuId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Durum)
                .WithMany()
                .HasForeignKey(s => s.DurumId)
                .OnDelete(DeleteBehavior.Restrict);
        });

    }
}