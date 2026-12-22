using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Cekirdek.Fiyatlar;

/// <summary>Yöneticinin formdan girdiği dört fiyat (TL/kg), henüz doğrulanmamış.</summary>
public sealed record FiyatBilgisi(decimal? HamTlKg, decimal? KuruATlKg, decimal? KuruBTlKg, decimal? KuruCTlKg);

/// <summary>
/// Bir günün ilan edilen alış fiyatları (KK-036): ham fıstık tek fiyat, kuru fıstık A/B/C.
/// Teslimatın hakedişi tartım gününün fiyatıyla hesaplanır (B-003). Her gün için tek kayıt vardır.
/// O günün bir teslimatı ödeme listesine girdiyse fiyat kilitlenir; değiştirilemez.
/// </summary>
public class GunlukFiyat
{
    public const decimal AzamiTlKg = 100_000m;

    private GunlukFiyat() { } // EF Core için

    public int Id { get; private set; }
    public DateOnly Tarih { get; private set; }
    public decimal HamTlKg { get; private set; }
    public decimal KuruATlKg { get; private set; }
    public decimal KuruBTlKg { get; private set; }
    public decimal KuruCTlKg { get; private set; }
    public string Giren { get; private set; } = "";
    public DateTime GirisZamani { get; private set; }

    public static Sonuc<GunlukFiyat> Olustur(DateOnly tarih, FiyatBilgisi b, DateTime simdi, string giren)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(giren);
        var f = new GunlukFiyat { Tarih = tarih };
        var hatalar = new List<Hata>();
        if (tarih > DateOnly.FromDateTime(simdi))
            hatalar.Add(new("Tarih", "İleri bir tarihin fiyatı girilemez."));
        hatalar.AddRange(f.Uygula(b, simdi, giren, dene: hatalar.Count == 0));
        return hatalar.Count == 0 ? Sonuc<GunlukFiyat>.Basarili(f) : Sonuc<GunlukFiyat>.Basarisiz(hatalar);
    }

    /// <summary>Fiyatı düzeltir. Kilitliyse (o günün teslimatı ödeme listesindeyse) hiçbir şey değişmez.</summary>
    public IReadOnlyList<Hata> Guncelle(FiyatBilgisi b, bool kilitli, DateTime simdi, string giren)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(giren);
        if (kilitli)
            return [new("", "Bu günün teslimatları ödeme listesine alındı; fiyat artık değiştirilemez.")];
        return Uygula(b, simdi, giren, dene: true);
    }

    /// <summary>Ürün türü ve sınıfa göre birim fiyat. Kuru fıstıkta sınıf zorunludur.</summary>
    public decimal BirimFiyat(UrunTuru tur, KaliteSinifi? sinif) => (tur, sinif) switch
    {
        (UrunTuru.Ham, _) => HamTlKg,
        (UrunTuru.Kuru, KaliteSinifi.A) => KuruATlKg,
        (UrunTuru.Kuru, KaliteSinifi.B) => KuruBTlKg,
        (UrunTuru.Kuru, KaliteSinifi.C) => KuruCTlKg,
        _ => throw new ArgumentException("Kuru fıstığın fiyatı için kalite sınıfı gerekir."),
    };

    private List<Hata> Uygula(FiyatBilgisi b, DateTime simdi, string giren, bool dene)
    {
        var hatalar = new List<Hata>();
        Denetle(b.HamTlKg, nameof(b.HamTlKg), "Ham fıstık fiyatı", hatalar);
        Denetle(b.KuruATlKg, nameof(b.KuruATlKg), "Kuru A fiyatı", hatalar);
        Denetle(b.KuruBTlKg, nameof(b.KuruBTlKg), "Kuru B fiyatı", hatalar);
        Denetle(b.KuruCTlKg, nameof(b.KuruCTlKg), "Kuru C fiyatı", hatalar);

        if (hatalar.Count == 0)
        {
            // Üst sınıf alt sınıftan ucuz olamaz; eşit olabilir.
            if (b.KuruBTlKg > b.KuruATlKg)
                hatalar.Add(new(nameof(b.KuruBTlKg), "Kuru B fiyatı, Kuru A fiyatından yüksek olamaz."));
            if (b.KuruCTlKg > b.KuruBTlKg)
                hatalar.Add(new(nameof(b.KuruCTlKg), "Kuru C fiyatı, Kuru B fiyatından yüksek olamaz."));
        }

        if (hatalar.Count > 0 || !dene)
            return hatalar;

        HamTlKg = b.HamTlKg!.Value;
        KuruATlKg = b.KuruATlKg!.Value;
        KuruBTlKg = b.KuruBTlKg!.Value;
        KuruCTlKg = b.KuruCTlKg!.Value;
        Giren = giren;
        GirisZamani = simdi;
        return hatalar;
    }

    private static void Denetle(decimal? tl, string alan, string ad, List<Hata> hatalar)
    {
        if (tl is null)
            hatalar.Add(new(alan, $"{ad} girilmelidir."));
        else if (tl <= 0)
            hatalar.Add(new(alan, $"{ad} sıfırdan büyük olmalıdır."));
        else if (tl > AzamiTlKg)
            hatalar.Add(new(alan, $"{ad} {AzamiTlKg:N0} TL'yi geçemez."));
        else if (Kilogram.AnlamliOndalikBasamak(tl.Value) > 2)
            hatalar.Add(new(alan, $"{ad} en fazla 2 ondalık basamak (kuruş) içerebilir."));
    }
}
