using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Cekirdek.Teslimatlar;

public enum TeslimatDurumu
{
    Tartildi = 1,
    KaliteBelirlendi = 2,
    OdemeListesinde = 3,
    Odendi = 4,
    Iptal = 9,
}

/// <summary>Kantarda girilen, henüz doğrulanmamış tartım bilgileri.</summary>
public sealed record TeslimatBilgisi(
    DateTime? TartimZamani,
    int? SiraNo,
    decimal? BrutKg,
    decimal? DaraKg,
    string? Not,
    UrunTuru? UrunTuru);

/// <summary>
/// Bir üreticinin bir seferde kantara getirdiği ürün.
/// Kayıt silinmez ve tartım değerleri değiştirilmez; hata varsa gerekçeyle iptal edilir, yenisi girilir.
/// </summary>
public class Teslimat
{
    /// <summary>Kantar üst sınırı. Yazım hatalarını yakalamak için (TASLAK varsayım).</summary>
    public const decimal AzamiBrutKg = 40_000m;
    public const int AzamiOndalikBasamak = 2;
    public const int NotAzamiUzunluk = 500;

    private Teslimat() { } // EF Core için

    public int Id { get; private set; }
    public int UreticiId { get; private set; }
    public Uretici? Uretici { get; private set; }

    public DateTime TartimZamani { get; private set; }

    /// <summary>Geliş sırası. Yalnızca bilgi amaçlıdır; hiçbir kural buna bağlı değildir (KK-011).</summary>
    public int? SiraNo { get; private set; }

    /// <summary>Tartım anındaki ortaklık durumu. Üretici sonradan ortak olsa da değişmez (KK-009).</summary>
    public bool UreticiOrtakMiydi { get; private set; }

    public decimal BrutKg { get; private set; }
    public decimal DaraKg { get; private set; }
    public decimal NetKg => BrutKg - DaraKg;

    /// <summary>Ham ya da kuru (KK-029). Kayıttan sonra değişmez; yanlışsa kayıt iptal edilip yenisi girilir (KB-T-17).</summary>
    public UrunTuru UrunTuru { get; private set; }

    public string? Not { get; private set; }
    public TeslimatDurumu Durum { get; private set; }
    public string KaydedenPersonel { get; private set; } = "";

    public string? IptalGerekcesi { get; private set; }
    public DateTime? IptalZamani { get; private set; }
    public string? IptalEdenPersonel { get; private set; }

    // --- Kalite (KK-036) ---

    /// <summary>Eksperin ölçtüğü nem (%). Kalite girilmeden boştur.</summary>
    public decimal? NemYuzde { get; private set; }

    /// <summary>Eksperin ölçtüğü çıtlak oranı (%). Yalnızca kuru fıstıkta.</summary>
    public decimal? CitlakYuzde { get; private set; }

    /// <summary>Kuru fıstığın sınıfı. Ham fıstıkta her zaman boştur.</summary>
    public KaliteSinifi? Sinif { get; private set; }

    /// <summary>Fazla nem düşüldükten sonra ödemeye ve stoka esas ağırlık. Hamda net ağırlıktır.</summary>
    public decimal? OdemeyeEsasKg { get; private set; }

    public decimal? NemDusumuKg { get; private set; }

    /// <summary>Ölçümü yapan eksper. Resmî eksper raporunda olduğu gibi, itirazda kimin ölçtüğü bilinsin diye saklanır.</summary>
    public string? Eksper { get; private set; }

    public DateTime? KaliteZamani { get; private set; }

    // --- Ödeme (KK-036) ---

    public int? OdemeListesiId { get; private set; }
    public OdemeListesi? OdemeListesi { get; private set; }

    /// <summary>Ödeme listesine alınırken dondurulan tartım günü fiyatı. Sonradan değişmez.</summary>
    public decimal? BirimFiyatTlKg { get; private set; }

    /// <summary>Ödeme listesine alınırken dondurulan hakediş (ödemeye esas kg × birim fiyat, kuruşa yuvarlı).</summary>
    public decimal? HakedisTl { get; private set; }

    /// <summary>Bu birim fiyatla hakediş. Kalite belirlenmeden hesaplanamaz.</summary>
    public decimal HakedisHesapla(decimal birimFiyat) =>
        OdemeyeEsasKg is decimal kg
            ? Para.Yuvarla(kg * birimFiyat)
            : throw new InvalidOperationException("Kalitesi belirlenmemiş teslimatın hakedişi hesaplanamaz.");

    /// <summary>
    /// Eksperin ölçümünü kaydeder ve sınıfı hesaplar (KB-K-01…06). Yalnızca "Tartıldı" durumunda yapılır ve bir kez yapılır.
    /// Kuru fıstıkta nem red sınırını aşarsa teslimat gerekçeyle iptal edilir (alım reddi).
    /// </summary>
    public Sonuc<KaliteSonucu> KaliteBelirle(decimal? nemYuzde, decimal? citlakYuzde, KaliteAyarlari ayarlar, DateTime simdi, string eksper)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eksper);

        if (Durum == TeslimatDurumu.Iptal)
            return Sonuc<KaliteSonucu>.Basarisiz([new("", "İptal edilmiş teslimatın kalitesi girilemez.")]);
        if (Durum != TeslimatDurumu.Tartildi)
            return Sonuc<KaliteSonucu>.Basarisiz([new("", "Bu teslimatın kalitesi zaten belirlendi; değiştirilemez.")]);

        var hatalar = new List<Hata>();
        YuzdeDenetle(nemYuzde, "NemYuzde", "Nem", hatalar, ustDahil: false);
        if (UrunTuru == UrunTuru.Kuru)
            YuzdeDenetle(citlakYuzde, "CitlakYuzde", "Çıtlak oranı", hatalar, ustDahil: true);
        else if (citlakYuzde is not null)
            hatalar.Add(new("CitlakYuzde", "Ham fıstıkta çıtlak oranı girilmez; sınıf yalnızca kuru fıstıkta verilir."));
        if (hatalar.Count > 0)
            return Sonuc<KaliteSonucu>.Basarisiz(hatalar);

        var sonuc = KaliteHesabi.Hesapla(UrunTuru, nemYuzde!.Value, citlakYuzde, NetKg, ayarlar);

        NemYuzde = nemYuzde;
        CitlakYuzde = UrunTuru == UrunTuru.Kuru ? citlakYuzde : null;
        Eksper = eksper;
        KaliteZamani = simdi;

        if (sonuc.ReddedildiMi)
        {
            Durum = TeslimatDurumu.Iptal;
            IptalGerekcesi = $"Kalite reddi: nem %{nemYuzde:0.##}, red sınırı %{ayarlar.RedNemYuzde:0.##}'nin üstünde.";
            IptalZamani = simdi;
            IptalEdenPersonel = eksper;
            return Sonuc<KaliteSonucu>.Basarili(sonuc);
        }

        Sinif = sonuc.Sinif;
        OdemeyeEsasKg = sonuc.OdemeyeEsasKg;
        NemDusumuKg = sonuc.NemDusumuKg;
        Durum = TeslimatDurumu.KaliteBelirlendi;
        return Sonuc<KaliteSonucu>.Basarili(sonuc);
    }

    internal void OdemeListesineAl(OdemeListesi liste, decimal birimFiyat)
    {
        if (Durum != TeslimatDurumu.KaliteBelirlendi)
            throw new InvalidOperationException($"{FisNo} ödeme listesine alınamaz: durum {Durum}.");
        BirimFiyatTlKg = birimFiyat;
        HakedisTl = HakedisHesapla(birimFiyat);
        OdemeListesi = liste;
        Durum = TeslimatDurumu.OdemeListesinde;
    }

    internal void OdemeListesindenCikar()
    {
        if (Durum != TeslimatDurumu.OdemeListesinde)
            throw new InvalidOperationException($"{FisNo} ödeme listesinde değil.");
        BirimFiyatTlKg = null;
        HakedisTl = null;
        OdemeListesi = null;
        OdemeListesiId = null;
        Durum = TeslimatDurumu.KaliteBelirlendi;
    }

    internal void OdendiOlarakIsaretle()
    {
        if (Durum != TeslimatDurumu.OdemeListesinde)
            throw new InvalidOperationException($"{FisNo} ödeme listesinde değil.");
        Durum = TeslimatDurumu.Odendi;
    }

    private static void YuzdeDenetle(decimal? deger, string alan, string ad, List<Hata> hatalar, bool ustDahil)
    {
        if (deger is null)
            hatalar.Add(new(alan, $"{ad} girilmelidir."));
        else if (deger < 0 || deger > 100 || (!ustDahil && deger == 100))
            hatalar.Add(new(alan, ustDahil ? $"{ad} 0 ile 100 arasında olmalıdır." : $"{ad} 0 ile 100 arasında (100 hariç) olmalıdır."));
        else if (Kilogram.AnlamliOndalikBasamak(deger.Value) > 2)
            hatalar.Add(new(alan, $"{ad} en fazla 2 ondalık basamak içerebilir."));
    }

    public string FisNo => $"T{TartimZamani:yyyy}-{Id:D6}";

    public static Sonuc<Teslimat> Olustur(Uretici uretici, TeslimatBilgisi b, DateTime simdi, string kaydedenPersonel)
    {
        ArgumentNullException.ThrowIfNull(uretici);
        ArgumentException.ThrowIfNullOrWhiteSpace(kaydedenPersonel);

        var hatalar = new List<Hata>();
        var zaman = b.TartimZamani ?? simdi;

        if (zaman > simdi)
            hatalar.Add(new(nameof(b.TartimZamani), "Tartım zamanı ileri bir tarih olamaz."));

        if (b.UrunTuru is null)
            hatalar.Add(new(nameof(b.UrunTuru), "Ürün türü seçilmelidir."));
        else if (!Enum.IsDefined(b.UrunTuru.Value))
            hatalar.Add(new(nameof(b.UrunTuru), "Geçersiz ürün türü."));

        if (b.SiraNo is < 1)
            hatalar.Add(new(nameof(b.SiraNo), "Sıra numarası 1 veya daha büyük olmalıdır."));

        var brutGecerli = AgirlikDenetle(b.BrutKg, nameof(b.BrutKg), "Brüt ağırlık", sifirOlabilir: false, hatalar);
        var daraGecerli = AgirlikDenetle(b.DaraKg, nameof(b.DaraKg), "Dara", sifirOlabilir: true, hatalar);

        if (brutGecerli && b.BrutKg > AzamiBrutKg)
            hatalar.Add(new(nameof(b.BrutKg), $"Brüt ağırlık {AzamiBrutKg:N0} kg'ı geçemez."));

        if (brutGecerli && daraGecerli && b.DaraKg >= b.BrutKg)
            hatalar.Add(new(nameof(b.DaraKg), "Dara, brüt ağırlıktan küçük olmalıdır."));

        var not = string.IsNullOrWhiteSpace(b.Not) ? null : b.Not.Trim();
        if (not is { Length: > NotAzamiUzunluk })
            hatalar.Add(new(nameof(b.Not), $"Not en fazla {NotAzamiUzunluk} karakter olabilir."));

        if (hatalar.Count > 0)
            return Sonuc<Teslimat>.Basarisiz(hatalar);

        return Sonuc<Teslimat>.Basarili(new Teslimat
        {
            UreticiId = uretici.Id,
            Uretici = uretici,
            UreticiOrtakMiydi = uretici.OrtakMi,
            TartimZamani = zaman,
            SiraNo = b.SiraNo,
            UrunTuru = b.UrunTuru!.Value,
            BrutKg = b.BrutKg!.Value,
            DaraKg = b.DaraKg!.Value,
            Not = not,
            Durum = TeslimatDurumu.Tartildi,
            KaydedenPersonel = kaydedenPersonel,
        });
    }

    public IReadOnlyList<Hata> IptalEt(string? gerekce, DateTime simdi, string personel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(personel);

        if (Durum == TeslimatDurumu.Iptal)
            return [new("", "Bu teslimat zaten iptal edilmiş.")];
        if (Durum is TeslimatDurumu.OdemeListesinde or TeslimatDurumu.Odendi)
            return [new("", "Ödeme listesine alınmış ya da ödenmiş teslimat iptal edilemez.")];
        if (string.IsNullOrWhiteSpace(gerekce))
            return [new(nameof(IptalGerekcesi), "İptal gerekçesi yazılmalıdır.")];

        Durum = TeslimatDurumu.Iptal;
        IptalGerekcesi = gerekce.Trim();
        IptalZamani = simdi;
        IptalEdenPersonel = personel;
        return [];
    }

    private static bool AgirlikDenetle(decimal? kg, string alan, string ad, bool sifirOlabilir, List<Hata> hatalar)
    {
        if (kg is null)
        {
            hatalar.Add(new(alan, sifirOlabilir ? $"{ad} girilmelidir (yoksa 0 yazın)." : $"{ad} girilmelidir."));
            return false;
        }
        if (kg < 0 || (!sifirOlabilir && kg == 0))
        {
            hatalar.Add(new(alan, sifirOlabilir ? $"{ad} negatif olamaz." : $"{ad} sıfırdan büyük olmalıdır."));
            return false;
        }
        if (Kilogram.AnlamliOndalikBasamak(kg.Value) > AzamiOndalikBasamak)
        {
            hatalar.Add(new(alan, $"{ad} en fazla {AzamiOndalikBasamak} ondalık basamak içerebilir."));
            return false;
        }
        return true;
    }
}
