using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Personeller;

namespace SiirtFistik.Cekirdek.Ureticiler;

/// <summary>Üreticinin hesabının durumu (panelde gösterilir).</summary>
public enum UreticiHesapDurumu
{
    /// <summary>Hiç giriş kodu verilmedi.</summary>
    Yok = 1,
    /// <summary>Giriş kodu verildi, üretici henüz parola belirlemedi.</summary>
    KodVerildi = 2,
    /// <summary>Verilen kodun süresi doldu; yeni kod gerekir.</summary>
    KodSuresiDoldu = 3,
    /// <summary>Üretici parolasını belirledi, giriş yapabilir.</summary>
    Etkin = 4,
}

/// <summary>
/// Üretici girişinin kuralları (KK-037, KB-UG). Parola ve giriş kodu yalnızca özet (hash) olarak saklanır;
/// özet hesaplama ve doğrulama arayüz katmanındadır, burada yalnızca sonucu kullanılır.
/// </summary>
public static class UreticiGirisKurallari
{
    public const int KodUzunlugu = 8;
    public const int KodGecerlilikGunu = 7;
    public const int AzamiHataliDeneme = 5;
    public const int KilitDakikasi = 15;
    public const int AsgariParolaUzunlugu = PersonelKurallari.AsgariParolaUzunlugu;

    /// <summary>Karıştırılabilecek karakterler (0/O, 1/I/L, 8/B) yok; kod telefonda da kolay okunur.</summary>
    public const string KodAlfabesi = "ACDEFGHJKMNPRSTUVYZ2345679";

    /// <summary>Hangi bilginin yanlış olduğu söylenmez; kayıtlı olup olmadığı da anlaşılmaz (KB-UG-02).</summary>
    public const string GirisHatasi = "Giriş bilgileri hatalı. T.C. kimlik no, ortaklık seçimi, ortak no ve parolanızı kontrol edin.";
    public const string KodHatasi = "T.C. kimlik no ya da giriş kodu hatalı veya kodun süresi dolmuş. Kooperatiften yeni kod isteyin.";

    /// <summary>Rastgele giriş kodu. <paramref name="rastgele"/> 0 ile verilen üst sınır arasında güvenli rastgele sayı vermelidir.</summary>
    public static string KodUret(Func<int, int> rastgele) =>
        new(Enumerable.Range(0, KodUzunlugu).Select(_ => KodAlfabesi[rastgele(KodAlfabesi.Length)]).ToArray());

    /// <summary>Kodu karşılaştırmadan önce düzenler: boşluk ve tire atılır, büyük harfe çevrilir.</summary>
    public static string KoduDuzenle(string? kod) =>
        new string((kod ?? "").Where(c => c is not (' ' or '-')).ToArray()).ToUpperInvariant();

    /// <summary>Gösterim: ABCD-EFGH.</summary>
    public static string KoduBicimle(string kod) => kod.Length == KodUzunlugu ? $"{kod[..4]}-{kod[4..]}" : kod;

    /// <summary>İlk girişte yeni parola (KB-UG-04): en az 8 karakter ve tekrarıyla aynı.</summary>
    public static IReadOnlyList<Hata> YeniParolaHatalari(string? yeni, string? yeniTekrar)
    {
        var hatalar = new List<Hata>();
        if (string.IsNullOrEmpty(yeni))
            hatalar.Add(new("Yeni", "Yeni parola girilmelidir."));
        else if (yeni.Length < AsgariParolaUzunlugu)
            hatalar.Add(new("Yeni", $"Yeni parola en az {AsgariParolaUzunlugu} karakter olmalıdır."));
        if (!string.IsNullOrEmpty(yeni) && yeni != yeniTekrar)
            hatalar.Add(new("YeniTekrar", "Parolalar eşleşmiyor."));
        return hatalar;
    }

    /// <summary>Hesabım'da parola değişikliği: personelle aynı kural (KB-UG-09, KB-P-09).</summary>
    public static IReadOnlyList<Hata> ParolaDegisikligiHatalari(bool mevcutParolaDogru, string? mevcut, string? yeni, string? yeniTekrar) =>
        PersonelKurallari.ParolaDegisikligiHatalari(mevcutParolaDogru, mevcut, yeni, yeniTekrar);
}

public partial class Uretici
{
    /// <summary>Üreticinin parolasının özeti. Boşsa üretici giriş yapamaz.</summary>
    public string? ParolaOzeti { get; private set; }
    /// <summary>Personelin verdiği bir kerelik giriş kodunun özeti (KB-UG-03).</summary>
    public string? GirisKoduOzeti { get; private set; }
    public DateTime? GirisKoduSonGecerlilik { get; private set; }
    public DateTime? GirisKoduVerilmeZamani { get; private set; }
    public string? GirisKoduVeren { get; private set; }

    public int HataliGirisSayisi { get; private set; }
    public DateTime? KilitBitisi { get; private set; }
    public DateTime? SonGirisZamani { get; private set; }

    /// <summary>
    /// Açık oturumların geçerliliği. Yeni giriş kodu verilince ya da parola değişince yenilenir;
    /// eski damgalı oturumlar bir sonraki istekte kapanır (KB-UG-03).
    /// </summary>
    public string OturumDamgasi { get; private set; } = Guid.NewGuid().ToString("N");

    public UreticiHesapDurumu HesapDurumu(DateTime simdi) =>
        ParolaOzeti is not null ? UreticiHesapDurumu.Etkin
        : GirisKoduOzeti is null ? UreticiHesapDurumu.Yok
        : simdi <= GirisKoduSonGecerlilik ? UreticiHesapDurumu.KodVerildi
        : UreticiHesapDurumu.KodSuresiDoldu;

    public bool KilitliMi(DateTime simdi) => KilitBitisi is { } k && simdi < k;

    /// <summary>
    /// Bir kerelik giriş kodu verir (KB-UG-03). Varsa eski kod ve parola geçersiz olur, açık oturumlar kapanır,
    /// kilit kalkar. Kodun kendisi saklanmaz; arayüz onu yalnızca bir kez gösterir.
    /// </summary>
    public void GirisKoduVer(string kodOzeti, DateTime simdi, string veren)
    {
        GirisKoduOzeti = kodOzeti;
        GirisKoduVerilmeZamani = simdi;
        GirisKoduSonGecerlilik = simdi.AddDays(UreticiGirisKurallari.KodGecerlilikGunu);
        GirisKoduVeren = veren;
        ParolaOzeti = null;
        HataliGirisSayisi = 0;
        KilitBitisi = null;
        OturumDamgasi = Guid.NewGuid().ToString("N");
    }

    /// <summary>
    /// Parolayla giriş denemesi (KB-UG-02, KB-UG-05). Başarılıysa null döner.
    /// Ortak, "ortağım" seçip ortak numarasını da yazmalıdır; ortak olmayan "ortak değilim" seçer.
    /// Hata mesajı hangi bilginin yanlış olduğunu söylemez. Hatalı denemeler sayılır; sınır aşılınca hesap kilitlenir.
    /// </summary>
    public Hata? GirisDene(bool ortakOlarakGiris, string? ortakNo, bool parolaDogru, DateTime simdi)
    {
        if (KilitliMi(simdi))
            return KilitHatasi();

        var dogru = ParolaOzeti is not null
                    && parolaDogru
                    && ortakOlarakGiris == OrtakMi
                    && (!OrtakMi || OrtakNumarasi.AyniMi(ortakNo, OrtakNo));
        if (!dogru)
            return HataliDeneme(simdi) ?? new("", UreticiGirisKurallari.GirisHatasi);

        HataliGirisSayisi = 0;
        KilitBitisi = null;
        SonGirisZamani = simdi;
        return null;
    }

    /// <summary>
    /// İlk giriş (KB-UG-04): giriş koduyla kendi parolasını belirler. Kod doğru ve süresi geçmemiş olmalı.
    /// Başarılıysa parola kaydedilir, kod silinir ve giriş yapılmış sayılır. Hatalıysa hiçbir şey değişmez
    /// (hatalı kod denemesi sayılır).
    /// </summary>
    public IReadOnlyList<Hata> IlkParolayiBelirle(bool kodDogru, string? yeni, string? yeniTekrar, Func<string, string> ozetle, DateTime simdi)
    {
        if (KilitliMi(simdi))
            return [KilitHatasi()];
        if (!kodDogru || HesapDurumu(simdi) != UreticiHesapDurumu.KodVerildi)
            return [HataliDeneme(simdi) ?? new("", UreticiGirisKurallari.KodHatasi)];

        var hatalar = UreticiGirisKurallari.YeniParolaHatalari(yeni, yeniTekrar);
        if (hatalar.Count > 0)
            return hatalar;

        ParolaOzeti = ozetle(yeni!);
        GirisKoduOzeti = null;
        GirisKoduSonGecerlilik = null;
        HataliGirisSayisi = 0;
        KilitBitisi = null;
        SonGirisZamani = simdi;
        OturumDamgasi = Guid.NewGuid().ToString("N");
        return [];
    }

    /// <summary>Hesabım'da parola değişikliği (KB-UG-09). Diğer açık oturumlar kapanır.</summary>
    public IReadOnlyList<Hata> ParolaDegistir(bool mevcutDogru, string? mevcut, string? yeni, string? yeniTekrar, Func<string, string> ozetle)
    {
        var hatalar = UreticiGirisKurallari.ParolaDegisikligiHatalari(mevcutDogru, mevcut, yeni, yeniTekrar);
        if (hatalar.Count > 0)
            return hatalar;
        ParolaOzeti = ozetle(yeni!);
        OturumDamgasi = Guid.NewGuid().ToString("N");
        return [];
    }

    /// <summary>Hatalı denemeyi sayar. Sınıra ulaşıldıysa hesabı kilitler ve kilit hatasını döner.</summary>
    private Hata? HataliDeneme(DateTime simdi)
    {
        HataliGirisSayisi++;
        if (HataliGirisSayisi < UreticiGirisKurallari.AzamiHataliDeneme)
            return null;
        HataliGirisSayisi = 0;
        KilitBitisi = simdi.AddMinutes(UreticiGirisKurallari.KilitDakikasi);
        return KilitHatasi();
    }

    private Hata KilitHatasi() =>
        new("", $"Çok sayıda hatalı deneme yapıldı. Güvenliğiniz için giriş {KilitBitisi:HH\\:mm} saatine kadar kapalı.");
}
