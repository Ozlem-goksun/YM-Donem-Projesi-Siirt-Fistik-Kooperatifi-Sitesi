using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Duyurular;
using SiirtFistik.Cekirdek.Fiyatlar;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Web.Veri;

public class VeriTabani(DbContextOptions<VeriTabani> options) : DbContext(options)
{
    public DbSet<Uretici> Ureticiler => Set<Uretici>();
    public DbSet<Teslimat> Teslimatlar => Set<Teslimat>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Duyuru> Duyurular => Set<Duyuru>();
    public DbSet<GunlukFiyat> GunlukFiyatlar => Set<GunlukFiyat>();
    public DbSet<Avans> Avanslar => Set<Avans>();
    public DbSet<OdemeListesi> OdemeListeleri => Set<OdemeListesi>();
    public DbSet<OdemeSatiri> OdemeSatirlari => Set<OdemeSatiri>();
    public DbSet<StokHareketi> StokHareketleri => Set<StokHareketi>();
    public DbSet<Parti> Partiler => Set<Parti>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<SatisUrunu> SatisUrunleri => Set<SatisUrunu>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisSatiri> SiparisSatirlari => Set<SiparisSatiri>();
    public DbSet<SiparisTahsisi> SiparisTahsisleri => Set<SiparisTahsisi>();

    /// <summary>Tüm günlük fiyatlar (az sayıda satır; tarih → fiyat).</summary>
    public async Task<Func<DateOnly, GunlukFiyat?>> FiyatBulucuAsync()
    {
        var sozluk = await GunlukFiyatlar.AsNoTracking().ToDictionaryAsync(f => f.Tarih);
        return gun => sozluk.GetValueOrDefault(gun);
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Uretici>(e =>
        {
            e.Property(u => u.TcKimlikNo).HasMaxLength(11);
            e.Property(u => u.AdSoyad).HasMaxLength(Uretici.AdSoyadAzamiUzunluk);
            e.Property(u => u.Koy).HasMaxLength(Uretici.KoyAzamiUzunluk);
            e.Property(u => u.OrtakNo).HasMaxLength(Uretici.OrtakNoAzamiUzunluk);
            e.Property(u => u.EskiOrtakNo).HasMaxLength(Uretici.OrtakNoAzamiUzunluk);
            e.Property(u => u.OrtaklikBitisAciklamasi).HasMaxLength(Uretici.OrtaklikBitisAciklamasiAzamiUzunluk);
            e.Property(u => u.Iban).HasMaxLength(Iban.Uzunluk);
            e.HasIndex(u => u.TcKimlikNo).IsUnique();
            e.HasIndex(u => u.OrtakNo).IsUnique().HasFilter("OrtakNo IS NOT NULL");
        });

        mb.Entity<Teslimat>(e =>
        {
            e.Ignore(t => t.NetKg);
            e.Ignore(t => t.FisNo);
            e.Property(t => t.Not).HasMaxLength(Teslimat.NotAzamiUzunluk);
            e.HasOne(t => t.Uretici).WithMany().HasForeignKey(t => t.UreticiId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(t => t.OdemeListesi).WithMany(l => l.Teslimatlar).HasForeignKey(t => t.OdemeListesiId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(t => t.TartimZamani);
            e.HasIndex(t => t.Durum);
        });

        mb.Entity<GunlukFiyat>(e => e.HasIndex(f => f.Tarih).IsUnique());

        mb.Entity<Avans>(e =>
        {
            e.Property(a => a.Aciklama).HasMaxLength(Avans.AciklamaAzamiUzunluk);
            e.HasOne<Uretici>().WithMany().HasForeignKey(a => a.UreticiId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.OdemeListesi).WithMany(l => l.Avanslar).HasForeignKey(a => a.OdemeListesiId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(a => new { a.UreticiId, a.Durum });
        });

        mb.Entity<OdemeListesi>(e =>
        {
            e.Ignore(l => l.No);
            e.Ignore(l => l.ToplamHakedis);
            e.Ignore(l => l.ToplamKesinti);
            e.Ignore(l => l.ToplamAvansMahsubu);
            e.Ignore(l => l.ToplamNet);
            e.Property(l => l.GeriCevirmeGerekcesi).HasMaxLength(OdemeListesi.GerekceAzamiUzunluk);
            e.HasMany(l => l.Satirlar).WithOne().HasForeignKey(s => s.OdemeListesiId).OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<OdemeSatiri>(e =>
        {
            e.Ignore(s => s.ToplamKesinti);
            e.HasIndex(s => s.UreticiId);
        });

        mb.Entity<StokHareketi>(e =>
        {
            e.Ignore(h => h.Kalem);
            e.Property(h => h.Aciklama).HasMaxLength(StokHareketi.AciklamaAzamiUzunluk);
            e.HasIndex(h => h.Zaman);
            e.HasOne(h => h.Parti).WithMany(p => p.Girisler).HasForeignKey(h => h.PartiId).OnDelete(DeleteBehavior.Restrict);
        });

        // Satış (KK-040)
        mb.Entity<Parti>(e =>
        {
            e.Ignore(p => p.No);
            e.Ignore(p => p.Kalem);
            e.Navigation(p => p.Girisler).HasField("_girisler");
        });

        mb.Entity<Musteri>(e =>
        {
            e.Ignore(m => m.ToptanAlabilirMi);
            e.Ignore(m => m.GorunenAd);
            e.Property(m => m.AdSoyad).HasMaxLength(Musteri.AdSoyadAzamiUzunluk);
            e.Property(m => m.Eposta).HasMaxLength(Musteri.EpostaAzamiUzunluk);
            e.Property(m => m.Telefon).HasMaxLength(11);
            e.Property(m => m.FirmaUnvani).HasMaxLength(Musteri.UnvanAzamiUzunluk);
            e.Property(m => m.VergiNo).HasMaxLength(10);
            e.Property(m => m.VergiDairesi).HasMaxLength(Musteri.VergiDairesiAzamiUzunluk);
            e.Property(m => m.FirmaRetGerekcesi).HasMaxLength(Musteri.GerekceAzamiUzunluk);
            e.HasIndex(m => m.Eposta).IsUnique();
        });

        mb.Entity<SatisUrunu>(e =>
        {
            e.Ignore(u => u.Kalem);
            e.Ignore(u => u.Ad);
            e.Property(u => u.Aciklama).HasMaxLength(SatisUrunu.AciklamaAzamiUzunluk);
            e.HasIndex(u => new { u.UrunTuru, u.Sinif, u.Hal }).IsUnique();
        });

        mb.Entity<Siparis>(e =>
        {
            e.Ignore(s => s.No);
            e.Ignore(s => s.ToplamKg);
            e.Ignore(s => s.DepodanCiktiMi);
            e.Property(s => s.AliciAdi).HasMaxLength(Siparis.AliciAzamiUzunluk);
            e.Property(s => s.Telefon).HasMaxLength(11);
            e.Property(s => s.Adres).HasMaxLength(Siparis.AdresAzamiUzunluk);
            e.Property(s => s.Not).HasMaxLength(Siparis.NotAzamiUzunluk);
            e.Property(s => s.IptalGerekcesi).HasMaxLength(Siparis.GerekceAzamiUzunluk);
            e.Property(s => s.KargoTakipNo).HasMaxLength(Siparis.TakipNoAzamiUzunluk);
            e.HasOne(s => s.Musteri).WithMany().HasForeignKey(s => s.MusteriId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(s => s.Satirlar).WithOne().HasForeignKey(x => x.SiparisId).OnDelete(DeleteBehavior.Cascade);
            e.Navigation(s => s.Satirlar).HasField("_satirlar");
            e.HasIndex(s => s.Durum);
        });

        mb.Entity<SiparisSatiri>(e =>
        {
            e.Ignore(x => x.Kalem);
            e.HasMany(x => x.Tahsisler).WithOne().HasForeignKey(t => t.SiparisSatiriId).OnDelete(DeleteBehavior.Cascade);
            e.Navigation(x => x.Tahsisler).HasField("_tahsisler");
        });

        mb.Entity<SiparisTahsisi>(e =>
            e.HasOne(t => t.Parti).WithMany().HasForeignKey(t => t.PartiId).OnDelete(DeleteBehavior.Restrict));

        mb.Entity<Duyuru>(e =>
        {
            e.Property(d => d.Baslik).HasMaxLength(Duyuru.BaslikAzamiUzunluk);
            e.Property(d => d.Metin).HasMaxLength(Duyuru.MetinAzamiUzunluk);
            e.HasIndex(d => new { d.YayindaMi, d.YayinZamani });
        });

        mb.Entity<Personel>(e =>
        {
            e.HasIndex(p => p.KullaniciAdi).IsUnique();
        });
    }
}
