using SiirtFistik.Cekirdek.Ortak;

namespace SiirtFistik.Cekirdek.Ureticiler;

/// <summary>
/// Personelin formdan girdiği üretici bilgileri (henüz doğrulanmamış).
/// Ortaklık bu bilgilerde yoktur: ortaklığa kabulü yalnızca yönetici yapar (KK-037, KB-U-04).
/// </summary>
public sealed record UreticiBilgisi(
    string? TcKimlikNo,
    string? AdSoyad,
    string? Telefon,
    string? Koy,
    string? Iban = null);

/// <summary>
/// Kooperatife ürün getiren üretici. Ortak olabilir ya da olmayabilir (KK-009).
/// Kaydı personel tutar; üretici kendi hesabına giriş yapıp kayıtlarını görebilir (KK-037, bkz. UreticiGirisi.cs).
/// </summary>
public partial class Uretici
{
    public const int AdSoyadAzamiUzunluk = 100;
    public const int KoyAzamiUzunluk = 100;
    public const int OrtakNoAzamiUzunluk = 20;

    /// <summary>IBAN'ı üreticinin kendisi değiştirdiğinde "değiştiren" alanına yazılan değer (KB-UG-08).</summary>
    public const string UreticininKendisi = "üretici";

    private Uretici() { } // EF Core için

    public int Id { get; private set; }
    public string TcKimlikNo { get; private set; } = "";
    public string AdSoyad { get; private set; } = "";
    public string? Telefon { get; private set; }
    public string? Koy { get; private set; }
    public bool OrtakMi { get; private set; }

    /// <summary>Kooperatif ortak numarası. Yalnızca ortaklarda dolu olur; yönetici kabul ederken sistem verir (KB-U-04).</summary>
    public string? OrtakNo { get; private set; }

    /// <summary>Ortaklığa giriş (yönetim kurulu kabul) tarihi. Yalnızca ortaklarda dolu olur (KB-U-09).</summary>
    public DateOnly? OrtaklikTarihi { get; private set; }

    /// <summary>Ortaklığa kabulü işleyen yöneticinin kullanıcı adı.</summary>
    public string? OrtakligaKabulEden { get; private set; }

    /// <summary>Ortaklıktan çıkmış üreticinin son ortak numarası. Bu numara başka üreticiye verilmez (KB-U-12).</summary>
    public string? EskiOrtakNo { get; private set; }

    /// <summary>Ortaklığın sona erdiği tarih, nedeni, açıklaması ve işleyen yönetici. Yeniden kabulde temizlenir.</summary>
    public DateOnly? OrtaklikBitisTarihi { get; private set; }
    public OrtaklikBitisNedeni? OrtaklikBitisNedeni { get; private set; }
    public string? OrtaklikBitisAciklamasi { get; private set; }
    public string? OrtakliktanCikaran { get; private set; }

    public const int OrtaklikBitisAciklamasiAzamiUzunluk = 200;

    /// <summary>Ödemenin yapılacağı hesap. Boş olabilir; boşsa üretici ödeme listesine alınmaz (KK-036).</summary>
    public string? Iban { get; private set; }

    /// <summary>IBAN'ın son değiştiği an ve değiştiren (personel kullanıcı adı ya da <see cref="UreticininKendisi"/>). İlk kayıtta boştur.</summary>
    public DateTime? IbanDegisimZamani { get; private set; }
    public string? IbanDegistiren { get; private set; }

    public DateTime KayitZamani { get; private set; }

    /// <summary>Yeni üretici her zaman "ortak değil" olarak kaydedilir (KB-U-04).</summary>
    public static Sonuc<Uretici> Olustur(UreticiBilgisi bilgi, DateTime simdi)
    {
        var uretici = new Uretici { KayitZamani = simdi };
        var hatalar = uretici.Uygula(bilgi, simdi, degistiren: null);
        return hatalar.Count == 0 ? Sonuc<Uretici>.Basarili(uretici) : Sonuc<Uretici>.Basarisiz(hatalar);
    }

    /// <summary>
    /// Bilgileri değiştirir. Hata varsa hiçbir alan değişmez (KB-U-07).
    /// IBAN değişirse değişim zamanı ve değiştiren kaydedilir (KB-UG-08).
    /// </summary>
    public IReadOnlyList<Hata> Guncelle(UreticiBilgisi bilgi, DateTime simdi, string degistiren) =>
        Uygula(bilgi, simdi, degistiren);

    /// <summary>
    /// Ortaklığa kabul (KB-U-04, KB-U-09). Yalnızca yöneticinin yaptığı bir işlemdir; yetki denetimi arayüzdedir.
    /// Numarayı sistem önerir (<see cref="OrtakNumarasi.Sonraki"/>); yönetici kâğıttaki eski numarayı da girebilir (KB-U-05, KB-U-12).
    /// Geçmiş teslimatlardaki ortaklık bilgisi değişmez (KB-U-08).
    /// </summary>
    public IReadOnlyList<Hata> OrtakligaKabulEt(string? ortakNo, DateOnly? kabulTarihi, DateTime simdi, string yonetici,
        IEnumerable<string?>? kullanilmisNumaralar = null)
    {
        var hatalar = new List<Hata>();
        if (OrtakMi)
            hatalar.Add(new("", $"{AdSoyad} zaten ortak (no {OrtakNo})."));

        var no = OrtakNumarasi.Duzenle(ortakNo);
        if (no.Length == 0)
            hatalar.Add(new(nameof(OrtakNo), "Ortak numarası boş olamaz."));
        else if (no.Length > OrtakNoAzamiUzunluk)
            hatalar.Add(new(nameof(OrtakNo), $"Ortak numarası en fazla {OrtakNoAzamiUzunluk} karakter olabilir."));
        else if (!no.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '/'))
            hatalar.Add(new(nameof(OrtakNo), "Ortak numarasında yalnızca harf, rakam, tire (-) ve eğik çizgi (/) olabilir."));
        // Bir numara başka bir üreticide kullanıldıysa (ortaklıktan çıkmış olsa bile) yeniden verilmez (KB-U-12).
        // Üreticinin kendi eski numarası yeniden verilebilir.
        else if (kullanilmisNumaralar is not null
                 && !OrtakNumarasi.AyniMi(no, EskiOrtakNo)
                 && kullanilmisNumaralar.Any(k => OrtakNumarasi.AyniMi(no, k)))
            hatalar.Add(new(nameof(OrtakNo), $"{no} numarası başka bir üreticiye verilmiş."));

        if (kabulTarihi is null)
            hatalar.Add(new(nameof(OrtaklikTarihi), "Ortaklığa kabul tarihi girilmelidir."));
        else if (kabulTarihi > DateOnly.FromDateTime(simdi))
            hatalar.Add(new(nameof(OrtaklikTarihi), "Ortaklığa kabul tarihi ileri bir tarih olamaz."));
        else if (OrtaklikBitisTarihi is { } bitis && kabulTarihi < bitis)
            hatalar.Add(new(nameof(OrtaklikTarihi), $"Yeniden kabul tarihi önceki ortaklığın bittiği tarihten ({bitis:dd.MM.yyyy}) önce olamaz."));

        if (hatalar.Count > 0)
            return hatalar;

        OrtakMi = true;
        OrtakNo = no;
        OrtaklikTarihi = kabulTarihi;
        OrtakligaKabulEden = yonetici;
        OrtaklikBitisTarihi = null;
        OrtaklikBitisNedeni = null;
        OrtaklikBitisAciklamasi = null;
        OrtakliktanCikaran = null;
        return hatalar;
    }

    /// <summary>
    /// Ortaklığın sona ermesi: çıkma, çıkarılma ya da ölüm (KB-U-12). Yalnızca yöneticinin yaptığı bir işlemdir.
    /// Üretici kaydı ve geçmişi silinmez; ürün teslimine "ortak değil" olarak devam edebilir.
    /// Numara <see cref="EskiOrtakNo"/>'ya taşınır ve başka üreticiye verilmez. Geçmiş teslimatlardaki ortaklık bilgisi değişmez (KB-U-08).
    /// </summary>
    public IReadOnlyList<Hata> OrtakliktanCikar(DateOnly? bitisTarihi, OrtaklikBitisNedeni? neden, string? aciklama, DateTime simdi, string yonetici)
    {
        var hatalar = new List<Hata>();
        if (!OrtakMi)
            hatalar.Add(new("", $"{AdSoyad} ortak değil."));

        if (bitisTarihi is null)
            hatalar.Add(new(nameof(OrtaklikBitisTarihi), "Ortaklığın bittiği tarih girilmelidir."));
        else if (bitisTarihi > DateOnly.FromDateTime(simdi))
            hatalar.Add(new(nameof(OrtaklikBitisTarihi), "Ortaklığın bittiği tarih ileri bir tarih olamaz."));
        else if (OrtaklikTarihi is { } kabul && bitisTarihi < kabul)
            hatalar.Add(new(nameof(OrtaklikBitisTarihi), $"Bitiş tarihi ortaklığa kabul tarihinden ({kabul:dd.MM.yyyy}) önce olamaz."));

        if (neden is null || !Enum.IsDefined(neden.Value))
            hatalar.Add(new(nameof(OrtaklikBitisNedeni), "Ortaklığın bitiş nedeni seçilmelidir."));

        var a = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim();
        if (a is { Length: > OrtaklikBitisAciklamasiAzamiUzunluk })
            hatalar.Add(new(nameof(OrtaklikBitisAciklamasi), $"Açıklama en fazla {OrtaklikBitisAciklamasiAzamiUzunluk} karakter olabilir."));
        else if (neden == Ureticiler.OrtaklikBitisNedeni.Cikarilma && a is null)
            hatalar.Add(new(nameof(OrtaklikBitisAciklamasi), "Çıkarılmada yönetim kurulu kararı açıklamaya yazılmalıdır."));

        if (hatalar.Count > 0)
            return hatalar;

        OrtakMi = false;
        EskiOrtakNo = OrtakNo;
        OrtakNo = null;
        OrtaklikBitisTarihi = bitisTarihi;
        OrtaklikBitisNedeni = neden;
        OrtaklikBitisAciklamasi = a;
        OrtakliktanCikaran = yonetici;
        return hatalar;
    }

    /// <summary>
    /// Üreticinin IBAN'ını kendisinin değiştirmesi (KB-UG-08). IBAN boş bırakılamaz.
    /// Mevcut parolanın doğruluğu arayüzde denetlenir.
    /// </summary>
    public IReadOnlyList<Hata> IbaniKendisiDegistir(string? iban, DateTime simdi)
    {
        if (string.IsNullOrWhiteSpace(iban))
            return [new(nameof(Iban), "Yeni IBAN girilmelidir.")];
        var yeni = Ureticiler.Iban.Duzenle(iban);
        if (!Ureticiler.Iban.GecerliMi(yeni))
            return [new(nameof(Iban), "Geçerli bir IBAN girilmelidir (TR ile başlayan 26 karakter).")];
        if (yeni == Iban)
            return [new(nameof(Iban), "Girdiğiniz IBAN kayıtlı IBAN'ınızla aynı.")];
        IbanAta(yeni, simdi, UreticininKendisi);
        return [];
    }

    private void IbanAta(string? iban, DateTime simdi, string? degistiren)
    {
        if (iban == Iban)
            return;
        Iban = iban;
        if (degistiren is not null) // İlk kayıtta değişiklik sayılmaz.
        {
            IbanDegisimZamani = simdi;
            IbanDegistiren = degistiren;
        }
    }

    private List<Hata> Uygula(UreticiBilgisi b, DateTime simdi, string? degistiren)
    {
        var hatalar = new List<Hata>();

        var tc = b.TcKimlikNo?.Trim() ?? "";
        if (!Ureticiler.TcKimlikNo.GecerliMi(tc))
            hatalar.Add(new(nameof(b.TcKimlikNo), "Geçerli bir T.C. kimlik numarası girilmelidir."));

        var ad = Bosluklari(b.AdSoyad);
        if (ad.Length == 0)
            hatalar.Add(new(nameof(b.AdSoyad), "Ad soyad girilmelidir."));
        else if (ad.Length > AdSoyadAzamiUzunluk)
            hatalar.Add(new(nameof(b.AdSoyad), $"Ad soyad en fazla {AdSoyadAzamiUzunluk} karakter olabilir."));

        string? telefon = null;
        if (!string.IsNullOrWhiteSpace(b.Telefon))
        {
            telefon = new string(b.Telefon.Where(c => !" ()-".Contains(c)).ToArray());
            if (!telefon.All(char.IsAsciiDigit) || telefon.Length is not (10 or 11))
                hatalar.Add(new(nameof(b.Telefon), "Telefon 10 veya 11 haneli olmalıdır (ör. 05xx xxx xx xx)."));
        }

        var koy = NullIfEmpty(Bosluklari(b.Koy));
        if (koy is { Length: > KoyAzamiUzunluk })
            hatalar.Add(new(nameof(b.Koy), $"Köy/mahalle en fazla {KoyAzamiUzunluk} karakter olabilir."));

        string? iban = null;
        if (!string.IsNullOrWhiteSpace(b.Iban))
        {
            iban = Ureticiler.Iban.Duzenle(b.Iban);
            if (!Ureticiler.Iban.GecerliMi(iban))
                hatalar.Add(new(nameof(b.Iban), "Geçerli bir IBAN girilmelidir (TR ile başlayan 26 karakter)."));
        }

        if (hatalar.Count > 0)
            return hatalar;

        TcKimlikNo = tc;
        AdSoyad = ad;
        Telefon = telefon;
        Koy = koy;
        IbanAta(iban, simdi, degistiren);
        return hatalar;
    }

    private static string Bosluklari(string? s) =>
        string.Join(' ', (s ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

    private static string? NullIfEmpty(string? s) => string.IsNullOrEmpty(s) ? null : s;
}

/// <summary>Ortaklığın sona erme nedeni (4572 sayılı Kanun ve ana sözleşme: çıkma, çıkarılma, ölüm).</summary>
public enum OrtaklikBitisNedeni
{
    /// <summary>Ortağın kendi isteğiyle çıkması.</summary>
    Cikma = 1,
    /// <summary>Yönetim kurulu kararıyla çıkarılma.</summary>
    Cikarilma = 2,
    Olum = 3,
}

/// <summary>Ortak numarası (KB-U-04): sistem kayıtlı en büyük sayısal numaranın bir fazlasını önerir, en az 4 hane.</summary>
public static class OrtakNumarasi
{
    /// <summary>
    /// Elle girilen numarayı düzenler: boşluklar atılır, harfler büyür; yalnızca rakamsa dört haneye tamamlanır
    /// ("13" → "0013"). Kâğıtta numarası olan ortaklar bu numarayla aktarılabilir (B-012).
    /// </summary>
    public static string Duzenle(string? no)
    {
        var s = (no ?? "").Trim().ToUpperInvariant();
        return s.Length is > 0 and < 4 && s.All(char.IsAsciiDigit) ? s.PadLeft(4, '0') : s;
    }

    public static string Sonraki(IEnumerable<string?> mevcutNumaralar)
    {
        var enBuyuk = mevcutNumaralar
            .Select(n => int.TryParse(n?.Trim(), out var x) ? x : 0)
            .DefaultIfEmpty(0)
            .Max();
        return (enBuyuk + 1).ToString("D4");
    }

    /// <summary>Girişte yazılan numara kayıtlıyla aynı mı? Boşluk ve baştaki sıfırlar önemsenmez ("13" = "0013").</summary>
    public static bool AyniMi(string? girilen, string? kayitli)
    {
        if (string.IsNullOrWhiteSpace(girilen) || string.IsNullOrWhiteSpace(kayitli))
            return false;
        static string Sade(string s) { var t = s.Trim().TrimStart('0'); return t.Length == 0 ? "0" : t; }
        return string.Equals(Sade(girilen), Sade(kayitli), StringComparison.OrdinalIgnoreCase);
    }
}
