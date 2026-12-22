using SiirtFistik.Cekirdek.Fiyatlar;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Cekirdek.Odemeler;

public enum OdemeListesiDurumu
{
    Hazirlandi = 1,
    Onaylandi = 2,
    GeriCevrildi = 3,
}

/// <summary>Ödeme listesinde bir üreticinin satırı. Hazırlandığı andaki değerler saklanır; sonradan değişmez.</summary>
public class OdemeSatiri
{
    private OdemeSatiri() { } // EF Core için

    internal OdemeSatiri(int ureticiId, string adSoyad, string tcKimlikNo, string iban, bool ortakMi,
        int teslimatSayisi, decimal odemeyeEsasKg, KesintiDokumu k, decimal avansMahsubu)
    {
        UreticiId = ureticiId; AdSoyad = adSoyad; TcKimlikNo = tcKimlikNo; Iban = iban; OrtakMi = ortakMi;
        TeslimatSayisi = teslimatSayisi; OdemeyeEsasKg = odemeyeEsasKg;
        Hakedis = k.Hakedis; Stopaj = k.Stopaj; BorsaTescil = k.BorsaTescil; BagKur = k.BagKur;
        AvansMahsubu = avansMahsubu;
        Net = k.NetDeger - avansMahsubu;
    }

    public int Id { get; private set; }
    public int OdemeListesiId { get; private set; }
    public int UreticiId { get; private set; }
    public string AdSoyad { get; private set; } = "";
    public string TcKimlikNo { get; private set; } = "";
    public string Iban { get; private set; } = "";
    public bool OrtakMi { get; private set; }
    public int TeslimatSayisi { get; private set; }
    public decimal OdemeyeEsasKg { get; private set; }
    public decimal Hakedis { get; private set; }
    public decimal Stopaj { get; private set; }
    public decimal BorsaTescil { get; private set; }
    public decimal BagKur { get; private set; }
    public decimal AvansMahsubu { get; private set; }

    /// <summary>Bankaya gönderilecek tutar: hakediş − kesintiler − avans mahsubu.</summary>
    public decimal Net { get; private set; }

    public decimal ToplamKesinti => Stopaj + BorsaTescil + BagKur;
}

/// <summary>Listeye alınamayan üretici ve nedeni (ör. IBAN yok).</summary>
public sealed record Atlanan(int UreticiId, string AdSoyad, string Neden);

public sealed record HazirlamaSonucu(OdemeListesi? Liste, IReadOnlyList<Atlanan> Atlananlar, int FiyatiOlmayanTeslimatSayisi);

/// <summary>
/// Toplu ödeme listesi (KK-036). Gerçek kooperatif uygulamasındaki gibi onay üretici başına değil, liste başına verilir.
/// <list type="number">
/// <item>Personel hazırlar: kalitesi belirlenmiş, tartım gününün fiyatı girilmiş, ödenmemiş tüm teslimatlar üretici üretici toplanır.</item>
/// <item>Yönetici onaylar (hazırlayan kişi onaylayamaz) ya da gerekçeyle geri çevirir.</item>
/// <item>Onayla teslimatlar "Ödendi" olur, avanslar kapanır. Bankaya gönderim sistem dışıdır; liste dışa aktarılır.</item>
/// </list>
/// </summary>
public class OdemeListesi
{
    public const int GerekceAzamiUzunluk = 300;

    private OdemeListesi() { } // EF Core için

    public int Id { get; private set; }
    public DateTime HazirlanmaZamani { get; private set; }
    public string Hazirlayan { get; private set; } = "";
    public OdemeListesiDurumu Durum { get; private set; }
    public string? KararVeren { get; private set; }
    public DateTime? KararZamani { get; private set; }
    public string? GeriCevirmeGerekcesi { get; private set; }

    public List<OdemeSatiri> Satirlar { get; private set; } = [];
    public List<Teslimat> Teslimatlar { get; private set; } = [];
    public List<Avans> Avanslar { get; private set; } = [];

    public string No => $"O{HazirlanmaZamani:yyyy}-{Id:D4}";
    public decimal ToplamHakedis => Satirlar.Sum(s => s.Hakedis);
    public decimal ToplamKesinti => Satirlar.Sum(s => s.ToplamKesinti);
    public decimal ToplamAvansMahsubu => Satirlar.Sum(s => s.AvansMahsubu);
    public decimal ToplamNet => Satirlar.Sum(s => s.Net);

    /// <summary>
    /// Listeyi hazırlar (KB-O-01…05). Adaylar "Kalite belirlendi" durumundaki teslimatlardır ve Uretici yüklü olmalıdır.
    /// Atlananlar: IBAN'ı olmayan üretici; açık avansı net değerini aşan üretici. Fiyatı girilmemiş günün teslimatları sayılır ama alınmaz.
    /// Alınacak satır yoksa liste oluşmaz.
    /// </summary>
    public static HazirlamaSonucu Hazirla(IEnumerable<Teslimat> adaylar, IEnumerable<Avans> acikAvanslar,
        Func<DateOnly, GunlukFiyat?> fiyatBul, KesintiAyarlari k, DateTime simdi, string hazirlayan)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hazirlayan);

        var liste = new OdemeListesi { HazirlanmaZamani = simdi, Hazirlayan = hazirlayan, Durum = OdemeListesiDurumu.Hazirlandi };
        var atlananlar = new List<Atlanan>();
        var fiyatsiz = 0;
        var avanslar = acikAvanslar.Where(a => a.Durum == AvansDurumu.Acik).ToLookup(a => a.UreticiId);

        var gruplar = adaylar
            .Where(t => t.Durum == TeslimatDurumu.KaliteBelirlendi)
            .GroupBy(t => t.UreticiId)
            .OrderBy(g => g.First().Uretici?.AdSoyad);

        foreach (var g in gruplar)
        {
            var uretici = g.First().Uretici ?? throw new InvalidOperationException("Teslimatın üreticisi yüklenmemiş.");

            var fiyatli = new List<(Teslimat T, decimal Fiyat)>();
            foreach (var t in g)
            {
                var f = fiyatBul(DateOnly.FromDateTime(t.TartimZamani));
                if (f is null) fiyatsiz++;
                else fiyatli.Add((t, f.BirimFiyat(t.UrunTuru, t.Sinif)));
            }
            if (fiyatli.Count == 0)
                continue;

            if (uretici.Iban is null)
            {
                atlananlar.Add(new(uretici.Id, uretici.AdSoyad, "IBAN kayıtlı değil"));
                continue;
            }

            var kesinti = KesintiDokumu.Topla(fiyatli.Select(x => KesintiHesabi.Hesapla(x.T.HakedisHesapla(x.Fiyat), k)));
            var avans = avanslar[uretici.Id].ToList();
            var mahsup = avans.Sum(a => a.Tutar);
            if (mahsup > kesinti.NetDeger)
            {
                atlananlar.Add(new(uretici.Id, uretici.AdSoyad, "Açık avans, ödenecek net değeri aşıyor"));
                continue;
            }

            foreach (var (t, fiyat) in fiyatli)
            {
                t.OdemeListesineAl(liste, fiyat);
                liste.Teslimatlar.Add(t);
            }
            foreach (var a in avans)
            {
                a.MahsupEt(liste);
                liste.Avanslar.Add(a);
            }
            liste.Satirlar.Add(new OdemeSatiri(uretici.Id, uretici.AdSoyad, uretici.TcKimlikNo, uretici.Iban, uretici.OrtakMi,
                fiyatli.Count, fiyatli.Sum(x => x.T.OdemeyeEsasKg!.Value), kesinti, mahsup));
        }

        return new HazirlamaSonucu(liste.Satirlar.Count > 0 ? liste : null, atlananlar, fiyatsiz);
    }

    /// <summary>Yönetici onayı (KB-O-06). Hazırlayan kişi kendi listesini onaylayamaz (iki imza ilkesi).</summary>
    public IReadOnlyList<Hata> Onayla(DateTime simdi, string yonetici)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(yonetici);
        if (Durum != OdemeListesiDurumu.Hazirlandi)
            return [new("", "Bu liste için karar zaten verildi.")];
        if (string.Equals(yonetici, Hazirlayan, StringComparison.OrdinalIgnoreCase))
            return [new("", "Listeyi hazırlayan kişi onaylayamaz; başka bir yönetici onaylamalıdır.")];

        foreach (var t in Teslimatlar) t.OdendiOlarakIsaretle();
        foreach (var a in Avanslar) a.Kapat();
        Durum = OdemeListesiDurumu.Onaylandi;
        KararVeren = yonetici;
        KararZamani = simdi;
        return [];
    }

    /// <summary>
    /// Banka talimatı için dışa aktarım (KB-O-09): yalnızca onaylanmış liste. Ayırıcı noktalı virgül, ondalık ayırıcı nokta,
    /// tutar kuruşlu ("1234.50"). Bankaya gönderim sistem dışıdır.
    /// </summary>
    public string BankaCsv()
    {
        if (Durum != OdemeListesiDurumu.Onaylandi)
            throw new InvalidOperationException("Yalnızca onaylanmış liste bankaya aktarılır.");
        var sb = new System.Text.StringBuilder("TCKimlikNo;AdSoyad;IBAN;Tutar\r\n");
        foreach (var s in Satirlar.OrderBy(s => s.AdSoyad))
            sb.Append($"{s.TcKimlikNo};{s.AdSoyad.Replace(';', ' ')};{s.Iban};{s.Net.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}\r\n");
        return sb.ToString();
    }

    /// <summary>Geri çevirme (KB-O-07): teslimatlar ve avanslar listeden çıkar, yeniden listeye alınabilir. Satırlar kayıt olarak kalır.</summary>
    public IReadOnlyList<Hata> GeriCevir(string? gerekce, DateTime simdi, string yonetici)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(yonetici);
        if (Durum != OdemeListesiDurumu.Hazirlandi)
            return [new("", "Bu liste için karar zaten verildi.")];
        var g = gerekce?.Trim();
        if (string.IsNullOrEmpty(g))
            return [new("Gerekce", "Geri çevirme gerekçesi yazılmalıdır.")];
        if (g.Length > GerekceAzamiUzunluk)
            return [new("Gerekce", $"Gerekçe en fazla {GerekceAzamiUzunluk} karakter olabilir.")];

        foreach (var t in Teslimatlar) t.OdemeListesindenCikar();
        foreach (var a in Avanslar) a.MahsubuGeriAl();
        Teslimatlar.Clear();
        Avanslar.Clear();
        Durum = OdemeListesiDurumu.GeriCevrildi;
        GeriCevirmeGerekcesi = g;
        KararVeren = yonetici;
        KararZamani = simdi;
        return [];
    }
}
