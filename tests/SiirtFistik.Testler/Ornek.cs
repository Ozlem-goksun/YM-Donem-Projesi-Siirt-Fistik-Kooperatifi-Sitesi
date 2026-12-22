using SiirtFistik.Cekirdek.Fiyatlar;
using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Testler;

/// <summary>Kalite, fiyat, ödeme ve stok testleri için ortak örnek nesneler.</summary>
internal static class Ornek
{
    public static readonly DateTime Simdi = new(2026, 12, 11, 16, 0, 0);
    public static readonly DateOnly Bugun = DateOnly.FromDateTime(Simdi);
    public static readonly KaliteAyarlari Kalite = new();   // standart nem %7, red %12, A ≥ 80, B ≥ 60
    public static readonly KesintiAyarlari Kesinti = new(); // stopaj %2, borsa %0,2, Bağ-Kur %1, avans %50

    /// <summary>Bilinen geçerli bir Türkiye IBAN'ı (yaygın kullanılan örnek).</summary>
    public const string GecerliIban = "TR330006100519786457841326";

    private static int _sonId;

    /// <summary>Kimliği atanmış üretici (gruplama kimlikle yapıldığı için her üretici ayrı kimlik alır).</summary>
    public static Uretici Uretici(string ad = "Kadri Uyar", bool ortak = false, string? iban = GecerliIban)
    {
        var u = Cekirdek.Ureticiler.Uretici.Olustur(new UreticiBilgisi(UreticiTestleri.GecerliTc, ad, null, null, iban), Simdi).Deger!;
        if (ortak)
            Assert.Empty(u.OrtakligaKabulEt("0001", new DateOnly(2020, 1, 1), Simdi, "yonetici"));
        typeof(Uretici).GetProperty(nameof(Cekirdek.Ureticiler.Uretici.Id))!.SetValue(u, Interlocked.Increment(ref _sonId));
        return u;
    }

    public static Teslimat Tartim(Uretici u, UrunTuru tur, decimal netKg, DateTime? zaman = null) =>
        Teslimat.Olustur(u, new TeslimatBilgisi(zaman ?? Simdi.AddHours(-6), null, netKg, 0m, null, tur), Simdi, "kantar").Deger!;

    /// <summary>Tartılmış ve kalitesi belirlenmiş teslimat. Varsayılan ölçüm: nem %7, çıtlak %85 → kuru A, düşüm yok.</summary>
    public static Teslimat Kaliteli(Uretici u, UrunTuru tur, decimal netKg, decimal nem = 7m, decimal citlak = 85m, DateTime? zaman = null)
    {
        var t = Tartim(u, tur, netKg, zaman);
        var s = t.KaliteBelirle(nem, tur == UrunTuru.Kuru ? citlak : null, Kalite, Simdi, "eksper");
        Assert.True(s.BasariliMi, string.Join(", ", s.Hatalar.Select(h => h.Mesaj)));
        return t;
    }

    public static GunlukFiyat Fiyat(DateOnly? tarih = null, decimal ham = 400m, decimal a = 1000m, decimal b = 900m, decimal c = 800m) =>
        GunlukFiyat.Olustur(tarih ?? Bugun, new FiyatBilgisi(ham, a, b, c), Simdi, "yonetici").Deger!;

    public static Func<DateOnly, GunlukFiyat?> FiyatBul(params GunlukFiyat[] fiyatlar) =>
        gun => fiyatlar.FirstOrDefault(f => f.Tarih == gun);

    public static Avans Avans(Uretici u, decimal tutar) =>
        Cekirdek.Odemeler.Avans.Ver(u.Id, tutar, null, decimal.MaxValue, Simdi, "yonetici").Deger!;

    public static HazirlamaSonucu Hazirla(IEnumerable<Teslimat> t, IEnumerable<Avans>? a = null, Func<DateOnly, GunlukFiyat?>? fiyat = null) =>
        OdemeListesi.Hazirla(t, a ?? [], fiyat ?? FiyatBul(Fiyat()), Kesinti, Simdi, "muhasebe");
}
