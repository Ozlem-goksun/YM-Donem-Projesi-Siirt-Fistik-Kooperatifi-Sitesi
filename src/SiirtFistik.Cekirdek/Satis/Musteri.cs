using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Personeller;
using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Cekirdek.Satis;

public enum MusteriTuru
{
    /// <summary>Kendisi için alan tüketici; her zaman perakende fiyatla alır.</summary>
    Bireysel = 1,
    /// <summary>Dükkân, şirket. Yönetici onaylarsa eşiğin üstünde toptan fiyattan alır.</summary>
    Firma = 2,
}

public enum FirmaDurumu
{
    Bekliyor = 1,
    Onaylandi = 2,
    Reddedildi = 3,
}

/// <summary>Kayıt formundan gelen, henüz doğrulanmamış bilgiler.</summary>
public sealed record MusteriBilgisi(
    MusteriTuru? Tur,
    string? AdSoyad,
    string? Eposta,
    string? Telefon,
    string? Parola,
    string? ParolaTekrar,
    string? FirmaUnvani = null,
    string? VergiNo = null,
    string? VergiDairesi = null);

/// <summary>
/// Siteden alışveriş yapan müşteri (KK-040). Kendisi kaydolur, e-posta ve parolayla girer.
/// Firma olarak kaydolan, yönetici onaylayana kadar perakende fiyatla alır (KB-M-03).
/// </summary>
public class Musteri
{
    public const int AdSoyadAzamiUzunluk = 100;
    public const int EpostaAzamiUzunluk = 150;
    public const int UnvanAzamiUzunluk = 150;
    public const int VergiDairesiAzamiUzunluk = 100;
    public const int GerekceAzamiUzunluk = 200;

    /// <summary>Hangi bilginin yanlış olduğu ve e-postanın kayıtlı olup olmadığı söylenmez (KB-M-04).</summary>
    public const string GirisHatasi = "E-posta adresi ya da parola hatalı.";

    private Musteri() { } // EF Core için

    public int Id { get; private set; }
    public MusteriTuru Tur { get; private set; }
    public string AdSoyad { get; private set; } = "";
    /// <summary>Küçük harfe çevrilmiş e-posta; giriş adıdır ve tekildir.</summary>
    public string Eposta { get; private set; } = "";
    public string Telefon { get; private set; } = "";
    public string ParolaOzeti { get; private set; } = "";
    public DateTime KayitZamani { get; private set; }

    public string? FirmaUnvani { get; private set; }
    public string? VergiNo { get; private set; }
    public string? VergiDairesi { get; private set; }
    public FirmaDurumu? FirmaDurumu { get; private set; }
    public DateTime? FirmaKararZamani { get; private set; }
    public string? FirmaKarariVeren { get; private set; }
    public string? FirmaRetGerekcesi { get; private set; }

    public int HataliGirisSayisi { get; private set; }
    public DateTime? KilitBitisi { get; private set; }
    public DateTime? SonGirisZamani { get; private set; }
    public string OturumDamgasi { get; private set; } = Guid.NewGuid().ToString("N");

    /// <summary>Toptan fiyattan alabilir mi: yalnızca onaylı firma (KB-M-03).</summary>
    public bool ToptanAlabilirMi => Tur == MusteriTuru.Firma && FirmaDurumu == Satis.FirmaDurumu.Onaylandi;

    /// <summary>Listede ve siparişte görünen ad: firmada unvan.</summary>
    public string GorunenAd => Tur == MusteriTuru.Firma && FirmaUnvani is not null ? FirmaUnvani : AdSoyad;

    public bool KilitliMi(DateTime simdi) => KilitBitisi is { } k && simdi < k;

    /// <summary>E-postayı karşılaştırma için düzenler: boşluk atılır, küçük harfe çevrilir.</summary>
    public static string EpostaDuzenle(string? eposta) => (eposta ?? "").Trim().ToLowerInvariant();

    /// <summary>
    /// Yeni müşteri kaydı (KB-M-01, KB-M-02). <paramref name="epostaKullanimda"/> veritabanında aynı e-postanın olup olmadığıdır.
    /// Firma "onay bekliyor" olarak kaydedilir.
    /// </summary>
    public static Sonuc<Musteri> Kaydet(MusteriBilgisi b, bool epostaKullanimda, Func<string, string> ozetle, DateTime simdi)
    {
        var hatalar = new List<Hata>();

        if (b.Tur is null || !Enum.IsDefined(b.Tur.Value))
            hatalar.Add(new(nameof(b.Tur), "Bireysel mi firma mı olduğunuzu seçin."));

        var ad = BosluklariTemizle(b.AdSoyad);
        if (ad.Length == 0)
            hatalar.Add(new(nameof(b.AdSoyad), "Ad soyad girilmelidir."));
        else if (ad.Length > AdSoyadAzamiUzunluk)
            hatalar.Add(new(nameof(b.AdSoyad), $"Ad soyad en fazla {AdSoyadAzamiUzunluk} karakter olabilir."));

        var eposta = EpostaDuzenle(b.Eposta);
        if (eposta.Length == 0)
            hatalar.Add(new(nameof(b.Eposta), "E-posta adresi girilmelidir."));
        else if (eposta.Length > EpostaAzamiUzunluk || !EpostaGecerliMi(eposta))
            hatalar.Add(new(nameof(b.Eposta), "Geçerli bir e-posta adresi girin (ör. ad@ornek.com)."));
        else if (epostaKullanimda)
            hatalar.Add(new(nameof(b.Eposta), "Bu e-posta adresiyle açılmış bir hesap var. Giriş yapmayı deneyin."));

        var telefon = TelefonDuzenle(b.Telefon);
        if (telefon.Length == 0)
            hatalar.Add(new(nameof(b.Telefon), "Telefon girilmelidir; sipariş için size ulaşılır."));
        else if (telefon.Length is not (10 or 11) || !telefon.All(char.IsAsciiDigit))
            hatalar.Add(new(nameof(b.Telefon), "Telefon 10 veya 11 haneli olmalıdır (ör. 05xx xxx xx xx)."));

        hatalar.AddRange(UreticiGirisKurallari.YeniParolaHatalari(b.Parola, b.ParolaTekrar)
            .Select(h => h with { Alan = h.Alan == "Yeni" ? nameof(b.Parola) : nameof(b.ParolaTekrar) }));

        string? unvan = null, vergiNo = null, vergiDairesi = null;
        if (b.Tur == MusteriTuru.Firma)
        {
            unvan = BosluklariTemizle(b.FirmaUnvani);
            if (unvan.Length == 0)
                hatalar.Add(new(nameof(b.FirmaUnvani), "Firma unvanı girilmelidir."));
            else if (unvan.Length > UnvanAzamiUzunluk)
                hatalar.Add(new(nameof(b.FirmaUnvani), $"Firma unvanı en fazla {UnvanAzamiUzunluk} karakter olabilir."));

            vergiNo = new string((b.VergiNo ?? "").Where(c => c != ' ').ToArray());
            if (vergiNo.Length != 10 || !vergiNo.All(char.IsAsciiDigit))
                hatalar.Add(new(nameof(b.VergiNo), "Vergi numarası 10 rakam olmalıdır."));

            vergiDairesi = BosluklariTemizle(b.VergiDairesi);
            if (vergiDairesi.Length == 0)
                hatalar.Add(new(nameof(b.VergiDairesi), "Vergi dairesi girilmelidir."));
            else if (vergiDairesi.Length > VergiDairesiAzamiUzunluk)
                hatalar.Add(new(nameof(b.VergiDairesi), $"Vergi dairesi en fazla {VergiDairesiAzamiUzunluk} karakter olabilir."));
        }

        if (hatalar.Count > 0)
            return Sonuc<Musteri>.Basarisiz(hatalar);

        var firma = b.Tur == MusteriTuru.Firma;
        return Sonuc<Musteri>.Basarili(new Musteri
        {
            Tur = b.Tur!.Value,
            AdSoyad = ad,
            Eposta = eposta,
            Telefon = telefon,
            ParolaOzeti = ozetle(b.Parola!),
            KayitZamani = simdi,
            FirmaUnvani = unvan,
            VergiNo = vergiNo,
            VergiDairesi = vergiDairesi,
            FirmaDurumu = firma ? Satis.FirmaDurumu.Bekliyor : null,
        });
    }

    /// <summary>Firma başvurusunu onaylar (KB-M-03). Yalnızca yönetici yapar; bunu arayüz denetler.</summary>
    public IReadOnlyList<Hata> FirmaOnayla(DateTime simdi, string yonetici)
    {
        if (Tur != MusteriTuru.Firma)
            return [new("", "Bireysel müşteri için firma onayı yapılmaz.")];
        if (FirmaDurumu == Satis.FirmaDurumu.Onaylandi)
            return [new("", "Bu firma zaten onaylı.")];
        FirmaDurumu = Satis.FirmaDurumu.Onaylandi;
        FirmaKararZamani = simdi;
        FirmaKarariVeren = yonetici;
        FirmaRetGerekcesi = null;
        return [];
    }

    /// <summary>Firma başvurusunu gerekçeyle reddeder; müşteri perakende fiyatla almaya devam eder (KB-M-03).</summary>
    public IReadOnlyList<Hata> FirmaReddet(string? gerekce, DateTime simdi, string yonetici)
    {
        if (Tur != MusteriTuru.Firma)
            return [new("", "Bireysel müşteri için firma kararı verilmez.")];
        if (FirmaDurumu == Satis.FirmaDurumu.Reddedildi)
            return [new("", "Bu başvuru zaten reddedilmiş.")];
        var g = gerekce?.Trim();
        if (string.IsNullOrEmpty(g))
            return [new("Gerekce", "Ret gerekçesi yazılmalıdır.")];
        if (g.Length > GerekceAzamiUzunluk)
            return [new("Gerekce", $"Gerekçe en fazla {GerekceAzamiUzunluk} karakter olabilir.")];
        FirmaDurumu = Satis.FirmaDurumu.Reddedildi;
        FirmaKararZamani = simdi;
        FirmaKarariVeren = yonetici;
        FirmaRetGerekcesi = g;
        return [];
    }

    /// <summary>
    /// Parolayla giriş denemesi (KB-M-04). Üretici girişiyle aynı kilit kuralı: 5 hatalı denemede 15 dakika kapanır.
    /// Başarılıysa null döner.
    /// </summary>
    public Hata? GirisDene(bool parolaDogru, DateTime simdi)
    {
        if (KilitliMi(simdi))
            return KilitHatasi();
        if (!parolaDogru)
        {
            HataliGirisSayisi++;
            if (HataliGirisSayisi < UreticiGirisKurallari.AzamiHataliDeneme)
                return new("", GirisHatasi);
            HataliGirisSayisi = 0;
            KilitBitisi = simdi.AddMinutes(UreticiGirisKurallari.KilitDakikasi);
            return KilitHatasi();
        }
        HataliGirisSayisi = 0;
        KilitBitisi = null;
        SonGirisZamani = simdi;
        return null;
    }

    /// <summary>Parola değişikliği: personelle aynı kural (KB-P-09). Diğer açık oturumlar kapanır.</summary>
    public IReadOnlyList<Hata> ParolaDegistir(bool mevcutDogru, string? mevcut, string? yeni, string? yeniTekrar, Func<string, string> ozetle)
    {
        var hatalar = PersonelKurallari.ParolaDegisikligiHatalari(mevcutDogru, mevcut, yeni, yeniTekrar);
        if (hatalar.Count > 0)
            return hatalar;
        ParolaOzeti = ozetle(yeni!);
        OturumDamgasi = Guid.NewGuid().ToString("N");
        return [];
    }

    private Hata KilitHatasi() =>
        new("", $"Çok sayıda hatalı deneme yapıldı. Güvenliğiniz için giriş {KilitBitisi:HH\\:mm} saatine kadar kapalı.");

    /// <summary>Basit biçim denetimi: tek @, öncesinde ve sonrasında metin, alan adında nokta, boşluk yok.</summary>
    internal static bool EpostaGecerliMi(string e)
    {
        var at = e.IndexOf('@');
        if (at <= 0 || at != e.LastIndexOf('@') || e.Any(char.IsWhiteSpace))
            return false;
        var alan = e[(at + 1)..];
        var nokta = alan.LastIndexOf('.');
        return nokta > 0 && nokta < alan.Length - 2;
    }

    internal static string TelefonDuzenle(string? t) => new((t ?? "").Where(c => !" ()-".Contains(c)).ToArray());

    private static string BosluklariTemizle(string? s) =>
        string.Join(' ', (s ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
}
