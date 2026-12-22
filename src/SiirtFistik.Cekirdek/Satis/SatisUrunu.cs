using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Cekirdek.Satis;

/// <summary>
/// Sitede satılan ürün (KK-040, KK-041). Her stok kalemi (ham, kuru A/B/C, kavrulmuş A/B/C, iç) için en çok bir ürün vardır.
/// Perakende ve toptan kilo fiyatını yönetici girer; toptan fiyat perakendeden yüksek olamaz (KB-SA-01).
/// </summary>
public class SatisUrunu
{
    public const decimal AzamiFiyat = 100_000m;
    public const int AciklamaAzamiUzunluk = 300;

    private SatisUrunu() { } // EF Core için

    public int Id { get; private set; }
    public UrunTuru UrunTuru { get; private set; }
    public KaliteSinifi? Sinif { get; private set; }
    public UrunHali Hal { get; private set; }
    public string? Aciklama { get; private set; }
    public decimal PerakendeTlKg { get; private set; }
    public decimal ToptanTlKg { get; private set; }
    public bool SatistaMi { get; private set; }
    public DateTime GuncellemeZamani { get; private set; }
    public string Guncelleyen { get; private set; } = "";

    public StokKalemi Kalem => new(UrunTuru, Sinif, Hal);

    /// <summary>Sitede görünen ad (KK-041).</summary>
    public string Ad => Kalem.Hal switch
    {
        UrunHali.Kavrulmus => $"Kavrulmuş fıstık · {Sinif} sınıfı",
        UrunHali.Ic => "Fıstık içi",
        _ => UrunTuru == UrunTuru.Ham ? "Taze (ham) fıstık" : $"Çiğ kabuklu fıstık · {Sinif} sınıfı",
    };

    /// <summary>Gruplar sitede bu sırayla gösterilir: çiğ kabuklu, kavrulmuş, iç, taze (ham).</summary>
    public int GrupSirasi => Kalem.Hal switch { UrunHali.Kavrulmus => 1, UrunHali.Ic => 2, _ => UrunTuru == UrunTuru.Ham ? 3 : 0 };

    /// <summary>Ürünler sayfasındaki grup (KK-041).</summary>
    public string Grup => Kalem.Hal switch
    {
        UrunHali.Kavrulmus => "Kavrulmuş",
        UrunHali.Ic => "Fıstık içi",
        _ => UrunTuru == UrunTuru.Ham ? "Taze (ham)" : "Çiğ kabuklu",
    };

    /// <summary>Müşterinin bu siparişte ödeyeceği kilo fiyatı.</summary>
    public decimal BirimFiyat(bool toptan) => toptan ? ToptanTlKg : PerakendeTlKg;

    /// <summary>Paketin ya da kolinin fiyatı: ağırlık × kilo fiyatı, kuruşa yuvarlanmış (KB-SA-03).</summary>
    public decimal PaketFiyati(decimal paketKg, bool koli) => Para.Yuvarla(paketKg * BirimFiyat(koli));

    public static Sonuc<SatisUrunu> Olustur(StokKalemi kalem, decimal? perakende, decimal? toptan, bool satistaMi, string? aciklama,
        DateTime simdi, string yonetici)
    {
        if (!StokKalemi.Hepsi.Contains(kalem))
            return Sonuc<SatisUrunu>.Basarisiz([new("Kalem", "Geçersiz ürün.")]);
        var u = new SatisUrunu { UrunTuru = kalem.Tur, Sinif = kalem.Sinif, Hal = kalem.Hal };
        var hatalar = u.Guncelle(perakende, toptan, satistaMi, aciklama, simdi, yonetici);
        return hatalar.Count > 0 ? Sonuc<SatisUrunu>.Basarisiz(hatalar) : Sonuc<SatisUrunu>.Basarili(u);
    }

    /// <summary>
    /// Fiyatları ve satış durumunu günceller (KB-SA-01). Hata varsa hiçbir alan değişmez.
    /// Verilmiş siparişlerin fiyatı değişmez; sipariş satırı fiyatı dondurur (KB-SA-05).
    /// </summary>
    public IReadOnlyList<Hata> Guncelle(decimal? perakende, decimal? toptan, bool satistaMi, string? aciklama, DateTime simdi, string yonetici)
    {
        var hatalar = new List<Hata>();
        FiyatDenetle(perakende, nameof(PerakendeTlKg), "Perakende fiyat", hatalar);
        FiyatDenetle(toptan, nameof(ToptanTlKg), "Toptan fiyat", hatalar);
        if (hatalar.Count == 0 && toptan > perakende)
            hatalar.Add(new(nameof(ToptanTlKg), "Toptan fiyat perakende fiyattan yüksek olamaz."));
        var a = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim();
        if (a is { Length: > AciklamaAzamiUzunluk })
            hatalar.Add(new(nameof(Aciklama), $"Açıklama en fazla {AciklamaAzamiUzunluk} karakter olabilir."));
        if (hatalar.Count > 0)
            return hatalar;

        PerakendeTlKg = perakende!.Value;
        ToptanTlKg = toptan!.Value;
        SatistaMi = satistaMi;
        Aciklama = a;
        GuncellemeZamani = simdi;
        Guncelleyen = yonetici;
        return [];
    }

    private static void FiyatDenetle(decimal? f, string alan, string ad, List<Hata> hatalar)
    {
        if (f is null)
            hatalar.Add(new(alan, $"{ad} girilmelidir."));
        else if (f <= 0)
            hatalar.Add(new(alan, $"{ad} sıfırdan büyük olmalıdır."));
        else if (f > AzamiFiyat)
            hatalar.Add(new(alan, $"{ad} {AzamiFiyat:N0} ₺'yi geçemez."));
        else if (Kilogram.AnlamliOndalikBasamak(f.Value) > 2)
            hatalar.Add(new(alan, $"{ad} en fazla 2 ondalık basamak içerebilir."));
    }
}
