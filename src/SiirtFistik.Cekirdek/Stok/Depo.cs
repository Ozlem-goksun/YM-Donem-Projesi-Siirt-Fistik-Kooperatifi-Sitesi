using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Cekirdek.Stok;

public enum StokHareketTuru
{
    /// <summary>Kalitesi belirlenen teslimat stoka girer.</summary>
    TeslimatGirisi = 1,
    /// <summary>Kalitesi belirlenmiş teslimat iptal edilirse girişi geri alınır.</summary>
    TeslimatIptali = 2,
    /// <summary>Kooperatifin toptan satışı (KK-007).</summary>
    Satis = 3,
    /// <summary>İşlenmek üzere stoktan çıkış (soyma, kavurma, kırma).</summary>
    IslemeCikisi = 4,
    /// <summary>İşlemeden çıkan ürünün stoka girişi.</summary>
    IslemeGirisi = 5,
    /// <summary>Sitedeki siparişin ödemesi alınınca ürün depodan çıkar (KK-040).</summary>
    SiparisCikisi = 6,
}

/// <summary>
/// Fıstığın depodaki hâli (KK-041). Üreticiden alınan ham ve kuru fıstık çiğdir; kooperatif kuru fıstığı
/// kavurur ya da kırıp içini çıkarır. Teslimatın ürün türü (ham / kuru) bundan ayrıdır.
/// </summary>
public enum UrunHali
{
    Cig = 0,
    Kavrulmus = 1,
    Ic = 2,
}

/// <summary>Tesiste yapılan işlem (KB-DP-03, KB-DP-05).</summary>
public enum IslemTuru
{
    /// <summary>Ham fıstığın dış kabuğu soyulur, yıkanır ve kurutulur: ham → kuru (sınıfı seçilir).</summary>
    Soyma = 1,
    /// <summary>Kuru fıstık kavrulur: kuru X → kavrulmuş X (sınıfı korunur).</summary>
    Kavurma = 2,
    /// <summary>Kuru fıstığın sert kabuğu kırılır: kuru X → fıstık içi (içte sınıf yoktur).</summary>
    Kirma = 3,
}

/// <summary>
/// Stokta ayrı izlenen kalem: ham fıstık (sınıfsız), kuru fıstık A/B/C, kavrulmuş fıstık A/B/C ve fıstık içi (KK-041).
/// </summary>
public readonly record struct StokKalemi(UrunTuru Tur, KaliteSinifi? Sinif, UrunHali Hal = UrunHali.Cig)
{
    public static readonly StokKalemi Ham = new(UrunTuru.Ham, null);
    public static readonly StokKalemi Ic = new(UrunTuru.Kuru, null, UrunHali.Ic);
    public static StokKalemi Kuru(KaliteSinifi s) => new(UrunTuru.Kuru, s);
    public static StokKalemi Kavrulmus(KaliteSinifi s) => new(UrunTuru.Kuru, s, UrunHali.Kavrulmus);

    /// <summary>Üreticiden alınan kalemler: ham ve kuru A/B/C.</summary>
    public static readonly IReadOnlyList<StokKalemi> Alim =
        [Ham, Kuru(KaliteSinifi.A), Kuru(KaliteSinifi.B), Kuru(KaliteSinifi.C)];

    /// <summary>Depodaki bütün kalemler.</summary>
    public static readonly IReadOnlyList<StokKalemi> Hepsi =
    [
        .. Alim,
        Kavrulmus(KaliteSinifi.A), Kavrulmus(KaliteSinifi.B), Kavrulmus(KaliteSinifi.C),
        Ic,
    ];

    public string Ad => (Tur, Hal) switch
    {
        (UrunTuru.Ham, _) => "Ham fıstık",
        (_, UrunHali.Kavrulmus) => $"Kavrulmuş fıstık · {Sinif}",
        (_, UrunHali.Ic) => "Fıstık içi",
        _ => $"Kuru fıstık · {Sinif}",
    };
}

/// <summary>Depodaki bir giriş ya da çıkış. Kg girişte artı, çıkışta eksidir. Kayıt silinmez ve değişmez.</summary>
public class StokHareketi
{
    public const int AciklamaAzamiUzunluk = 200;

    private StokHareketi() { } // EF Core için

    public int Id { get; private set; }
    public DateTime Zaman { get; private set; }
    public StokHareketTuru Tur { get; private set; }
    public UrunTuru UrunTuru { get; private set; }
    public KaliteSinifi? Sinif { get; private set; }
    public UrunHali Hal { get; private set; }
    public decimal Kg { get; private set; }
    public int? TeslimatId { get; private set; }
    public string? Aciklama { get; private set; }
    public string Kaydeden { get; private set; } = "";
    /// <summary>Giriş hareketi bir satış partisine alındıysa o parti (KB-PT-01).</summary>
    public int? PartiId { get; private set; }
    public Parti? Parti { get; private set; }
    /// <summary>Sipariş çıkışında siparişin kimliği.</summary>
    public int? SiparisId { get; private set; }

    public StokKalemi Kalem => new(UrunTuru, Sinif, Hal);

    internal void PartiyeAl(Parti p) => Parti = p;

    internal static StokHareketi Yeni(StokHareketTuru tur, StokKalemi kalem, decimal kg, DateTime zaman, string kaydeden,
        int? teslimatId = null, string? aciklama = null, int? siparisId = null) => new()
    {
        Tur = tur, UrunTuru = kalem.Tur, Sinif = kalem.Sinif, Hal = kalem.Hal, Kg = kg, Zaman = zaman,
        Kaydeden = kaydeden, TeslimatId = teslimatId, Aciklama = aciklama, SiparisId = siparisId,
    };
}

/// <summary>
/// Depo stoku (KK-036). Stok hareketlerin toplamıdır; hiçbir kalem eksiye düşemez (KB-S-01).
/// Ağırlık ödemeye esas ağırlıktır (kuru fıstıkta fazla nem düşülmüş).
/// </summary>
public static class Depo
{
    public static IReadOnlyDictionary<StokKalemi, decimal> Durum(IEnumerable<StokHareketi> hareketler)
    {
        var d = StokKalemi.Hepsi.ToDictionary(k => k, _ => 0m);
        foreach (var h in hareketler)
            d[h.Kalem] = d.GetValueOrDefault(h.Kalem) + h.Kg;
        return d;
    }

    public static StokHareketi TeslimatGirisi(Teslimat t, DateTime simdi, string kaydeden)
    {
        if (t.Durum != TeslimatDurumu.KaliteBelirlendi || t.OdemeyeEsasKg is null)
            throw new InvalidOperationException("Yalnızca kalitesi belirlenmiş teslimat stoka girer.");
        return StokHareketi.Yeni(StokHareketTuru.TeslimatGirisi, new(t.UrunTuru, t.Sinif), t.OdemeyeEsasKg.Value, simdi, kaydeden, t.Id,
            $"Fiş {t.FisNo}");
    }

    /// <summary>
    /// Kalitesi belirlenmiş bir teslimat iptal edilecekse girişini geri alır. Stok yetmiyorsa iptal yapılamaz.
    /// Girişi bir satış partisine alınmış teslimat iptal edilemez (KB-PT-02).
    /// <paramref name="kullanilabilir"/> partiye ayrılmamış stoktur.
    /// </summary>
    public static Sonuc<StokHareketi> TeslimatIptali(Teslimat t, IReadOnlyDictionary<StokKalemi, decimal> kullanilabilir, DateTime simdi, string kaydeden,
        bool partideMi = false)
    {
        if (t.OdemeyeEsasKg is not decimal kg)
            throw new InvalidOperationException("Kalitesi belirlenmemiş teslimatın stok kaydı yoktur.");
        if (partideMi)
            return Sonuc<StokHareketi>.Basarisiz([new("", "Bu teslimatın fıstığı bir satış partisine alınmış; iptal edilemez.")]);
        var kalem = new StokKalemi(t.UrunTuru, t.Sinif);
        if (kullanilabilir.GetValueOrDefault(kalem) < kg)
            return Sonuc<StokHareketi>.Basarisiz([new("", $"{kalem.Ad} stoku bu teslimatın girişini geri almaya yetmiyor; ürün depodan çıkmış. İptal yapılamaz.")]);
        return Sonuc<StokHareketi>.Basarili(StokHareketi.Yeni(StokHareketTuru.TeslimatIptali, kalem, -kg, simdi, kaydeden, t.Id, $"Fiş {t.FisNo} iptal"));
    }

    /// <summary>
    /// Siteden dışarıda yapılan satışın çıkışı (KB-DP-02). Alıcı zorunlu; miktar stoku aşamaz.
    /// <paramref name="durum"/> partiye ayrılmamış (kullanılabilir) stoktur: satışa ayrılan parti başka işle çıkamaz (KB-PT-02).
    /// </summary>
    public static Sonuc<StokHareketi> Satis(IReadOnlyDictionary<StokKalemi, decimal> durum, StokKalemi? kalem, decimal? kg,
        string? alici, DateTime simdi, string kaydeden)
    {
        var hatalar = new List<Hata>();
        if (kalem is null || !StokKalemi.Hepsi.Contains(kalem.Value))
            hatalar.Add(new("Kalem", "Ürün seçilmelidir."));
        MiktarDenetle(kg, "Kg", "Miktar", hatalar);
        var a = alici?.Trim();
        if (string.IsNullOrEmpty(a))
            hatalar.Add(new("Alici", "Alıcı yazılmalıdır."));
        else if (a.Length > AciklamaAzamiUzunlugu)
            hatalar.Add(new("Alici", $"Alıcı en fazla {AciklamaAzamiUzunlugu} karakter olabilir."));
        if (hatalar.Count == 0 && kg > durum.GetValueOrDefault(kalem!.Value))
            hatalar.Add(new("Kg", $"Kullanılabilir stokta {durum.GetValueOrDefault(kalem!.Value):N2} kg {kalem.Value.Ad} var; daha fazlası çıkamaz."));
        if (hatalar.Count > 0)
            return Sonuc<StokHareketi>.Basarisiz(hatalar);

        return Sonuc<StokHareketi>.Basarili(StokHareketi.Yeni(StokHareketTuru.Satis, kalem!.Value, -kg!.Value, simdi, kaydeden, aciklama: $"Alıcı: {a}"));
    }

    /// <summary>
    /// Tesiste işleme (KB-DP-03, KB-DP-05). Girdi stoktan çıkar, çıktı stoka girer; iki hareket birlikte kaydedilir.
    /// Çıktı girdiyi aşamaz (kabuk, nem ve kavurma kaybı). Girdi kullanılabilir stoğu aşamaz.
    /// <list type="bullet">
    /// <item>Soyma: ham → kuru; <paramref name="sinif"/> çıkan kuru fıstığın sınıfıdır.</item>
    /// <item>Kavurma: kuru X → kavrulmuş X; <paramref name="sinif"/> kavrulan fıstığın sınıfıdır.</item>
    /// <item>Kırma: kuru X → fıstık içi; <paramref name="sinif"/> kırılan fıstığın sınıfıdır.</item>
    /// </list>
    /// </summary>
    public static Sonuc<IslemeKaydi> Isleme(IReadOnlyDictionary<StokKalemi, decimal> durum, IslemTuru? tur, decimal? girdiKg, decimal? ciktiKg,
        KaliteSinifi? sinif, DateTime simdi, string kaydeden)
    {
        var hatalar = new List<Hata>();
        if (tur is null || !Enum.IsDefined(tur.Value))
            hatalar.Add(new("Tur", "İşlem seçilmelidir."));
        MiktarDenetle(girdiKg, "GirdiKg", "İşlenen miktar", hatalar);
        MiktarDenetle(ciktiKg, "CiktiKg", "Çıkan miktar", hatalar);
        if (sinif is null || !Enum.IsDefined(sinif.Value))
            hatalar.Add(new("Sinif", tur == IslemTuru.Soyma ? "Çıkan kuru fıstığın sınıfı seçilmelidir." : "İşlenen kuru fıstığın sınıfı seçilmelidir."));
        if (hatalar.Count > 0)
            return Sonuc<IslemeKaydi>.Basarisiz(hatalar);

        var s = sinif!.Value;
        var (girdi, cikti) = tur switch
        {
            IslemTuru.Soyma => (StokKalemi.Ham, StokKalemi.Kuru(s)),
            IslemTuru.Kavurma => (StokKalemi.Kuru(s), StokKalemi.Kavrulmus(s)),
            _ => (StokKalemi.Kuru(s), StokKalemi.Ic),
        };
        if (ciktiKg > girdiKg)
            hatalar.Add(new("CiktiKg", $"Çıkan miktar işlenen miktardan fazla olamaz ({girdi.Ad} → {cikti.Ad})."));
        if (girdiKg > durum.GetValueOrDefault(girdi))
            hatalar.Add(new("GirdiKg", $"Kullanılabilir stokta {durum.GetValueOrDefault(girdi):N2} kg {girdi.Ad} var; daha fazlası işlenemez."));
        if (hatalar.Count > 0)
            return Sonuc<IslemeKaydi>.Basarisiz(hatalar);

        var randiman = Math.Round(ciktiKg!.Value / girdiKg!.Value * 100m, 1);
        var ad = tur switch { IslemTuru.Soyma => "Soyma", IslemTuru.Kavurma => "Kavurma", _ => "Kırma" };
        var aciklama = $"{ad}: {girdiKg:N2} kg {girdi.Ad} → {ciktiKg:N2} kg {cikti.Ad} (randıman %{randiman})";
        return Sonuc<IslemeKaydi>.Basarili(new IslemeKaydi(
            StokHareketi.Yeni(StokHareketTuru.IslemeCikisi, girdi, -girdiKg.Value, simdi, kaydeden, aciklama: aciklama),
            StokHareketi.Yeni(StokHareketTuru.IslemeGirisi, cikti, ciktiKg.Value, simdi, kaydeden, aciklama: aciklama),
            randiman));
    }

    private const int AciklamaAzamiUzunlugu = 150;

    private static void MiktarDenetle(decimal? kg, string alan, string ad, List<Hata> hatalar)
    {
        if (kg is null)
            hatalar.Add(new(alan, $"{ad} girilmelidir."));
        else if (kg <= 0)
            hatalar.Add(new(alan, $"{ad} sıfırdan büyük olmalıdır."));
        else if (Kilogram.AnlamliOndalikBasamak(kg.Value) > 2)
            hatalar.Add(new(alan, $"{ad} en fazla 2 ondalık basamak içerebilir."));
    }
}

public sealed record IslemeKaydi(StokHareketi Cikis, StokHareketi Giris, decimal RandimanYuzde);
