using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Cekirdek.Satis;

/// <summary>
/// Siparişin durumları (KB-SA-06):
/// Ödeme bekleniyor → Hazırlanıyor → Kargoda ya da Teslime hazır → Teslim edildi; ayrıca İptal (yalnızca ödeme beklenirken).
/// </summary>
public enum SiparisDurumu
{
    OdemeBekleniyor = 1,
    Hazirlaniyor = 2,
    Kargoda = 3,
    TeslimeHazir = 4,
    TeslimEdildi = 5,
    Iptal = 9,
}

public enum TeslimSekli
{
    /// <summary>Adrese kargoyla; sabit kargo ücreti eklenir.</summary>
    Kargo = 1,
    /// <summary>Müşteri alım noktasından kendisi alır; ücret yok.</summary>
    GelAl = 2,
}

/// <summary>
/// Sipariş formundan gelen, henüz doğrulanmamış bilgiler. Satırlar: ürün kimliği, paket büyüklüğü (kg) ve adet
/// (boş ya da 0 ise alınmaz).
/// </summary>
public sealed record SiparisIstegi(
    IReadOnlyList<(int UrunId, decimal PaketKg, int? Adet)> Satirlar,
    TeslimSekli? Teslim,
    string? AliciAdi,
    string? Telefon,
    string? Adres,
    string? Not);

/// <summary>Siparişin bir partiden aldığı pay: müşteri ürünün hangi partiden geldiğini görür (KB-PT-03).</summary>
public class SiparisTahsisi
{
    private SiparisTahsisi() { } // EF Core için

    internal SiparisTahsisi(Parti parti, decimal kg)
    {
        Parti = parti;
        Kg = kg;
    }

    public int Id { get; private set; }
    public int SiparisSatiriId { get; private set; }
    public int PartiId { get; private set; }
    public Parti Parti { get; private set; } = null!;
    public decimal Kg { get; private set; }
}

/// <summary>Siparişin bir ürün satırı. Fiyat sipariş anında dondurulur (KB-SA-05).</summary>
public class SiparisSatiri
{
    private readonly List<SiparisTahsisi> _tahsisler = [];

    private SiparisSatiri() { } // EF Core için

    internal SiparisSatiri(SatisUrunu u, decimal paketKg, int adet, bool koli, IEnumerable<(Parti Parti, decimal Kg)> tahsisler)
    {
        UrunTuru = u.UrunTuru;
        Sinif = u.Sinif;
        Hal = u.Hal;
        UrunAdi = u.Ad;
        PaketKg = paketKg;
        Adet = adet;
        KoliMi = koli;
        Kg = paketKg * adet;
        BirimFiyatTlKg = u.BirimFiyat(koli);
        PaketFiyatiTl = u.PaketFiyati(paketKg, koli);
        TutarTl = PaketFiyatiTl * adet;
        _tahsisler.AddRange(tahsisler.Select(t => new SiparisTahsisi(t.Parti, t.Kg)));
    }

    public int Id { get; private set; }
    public int SiparisId { get; private set; }
    public UrunTuru UrunTuru { get; private set; }
    public KaliteSinifi? Sinif { get; private set; }
    public UrunHali Hal { get; private set; }
    public string UrunAdi { get; private set; } = "";
    /// <summary>Paketin ya da kolinin büyüklüğü, kg.</summary>
    public decimal PaketKg { get; private set; }
    public int Adet { get; private set; }
    /// <summary>Toptan koli mi (toptan fiyat), perakende paket mi (KB-SA-03).</summary>
    public bool KoliMi { get; private set; }
    /// <summary>Paket fiyatı: paket kg × kilo fiyatı, kuruşa yuvarlanmış. Satır tutarı paket fiyatı × adettir.</summary>
    public decimal PaketFiyatiTl { get; private set; }
    public decimal Kg { get; private set; }
    public decimal BirimFiyatTlKg { get; private set; }
    public decimal TutarTl { get; private set; }
    public IReadOnlyList<SiparisTahsisi> Tahsisler => _tahsisler;

    /// <summary>"500 g", "10 kg koli".</summary>
    public string PaketAdi => SatisAyarlari.PaketAdiYaz(PaketKg, KoliMi);

    public StokKalemi Kalem => new(UrunTuru, Sinif, Hal);
}

/// <summary>
/// Siteden verilen sipariş (KK-040). Ödeme havale/EFT ile yapılır; personel ödemeyi görünce onaylar ve ürün depodan çıkar.
/// Kart bilgisi alınmaz. Kayıt silinmez.
/// </summary>
public class Siparis
{
    public const int AliciAzamiUzunluk = 100;
    public const int AdresAzamiUzunluk = 300;
    public const int NotAzamiUzunluk = 300;
    public const int GerekceAzamiUzunluk = 200;
    public const int TakipNoAzamiUzunluk = 50;

    private readonly List<SiparisSatiri> _satirlar = [];

    private Siparis() { } // EF Core için

    public int Id { get; private set; }
    public int MusteriId { get; private set; }
    public Musteri? Musteri { get; private set; }
    public DateTime Zaman { get; private set; }
    public SiparisDurumu Durum { get; private set; }
    /// <summary>Siparişte toptan koli var mı (KB-SA-03).</summary>
    public bool ToptanMi { get; private set; }
    public TeslimSekli TeslimSekli { get; private set; }
    public string AliciAdi { get; private set; } = "";
    public string Telefon { get; private set; } = "";
    public string? Adres { get; private set; }
    public string? Not { get; private set; }
    public decimal AraToplamTl { get; private set; }
    public decimal KargoUcretiTl { get; private set; }
    public decimal ToplamTl { get; private set; }

    public DateTime? OdemeOnayZamani { get; private set; }
    public string? OdemeyiOnaylayan { get; private set; }
    public string? KargoTakipNo { get; private set; }
    public DateTime? GonderimZamani { get; private set; }
    public string? Gonderen { get; private set; }
    public DateTime? TeslimZamani { get; private set; }
    public string? TeslimEden { get; private set; }
    public string? IptalGerekcesi { get; private set; }
    public DateTime? IptalZamani { get; private set; }
    public string? IptalEden { get; private set; }

    public IReadOnlyList<SiparisSatiri> Satirlar => _satirlar;
    public decimal ToplamKg => _satirlar.Sum(s => s.Kg);
    public string No => $"S{Zaman:yyyy}-{Id:D6}";

    /// <summary>Ürün depodan çıktı mı (ödeme alındıktan sonraki durumlar).</summary>
    public bool DepodanCiktiMi => Durum is SiparisDurumu.Hazirlaniyor or SiparisDurumu.Kargoda
        or SiparisDurumu.TeslimeHazir or SiparisDurumu.TeslimEdildi;

    /// <summary>Formdaki adet alanının adı; hata bu alana yazılır. Ör. "Adet[3-250]" (ürün 3, 250 g paket).</summary>
    public static string AdetAlani(int urunId, decimal paketKg) => $"Adet[{urunId}-{paketKg * 1000:0}]";

    /// <summary>Ürünün bütün paketlerine ait hata (ör. stok yetmiyor).</summary>
    public static string UrunAlani(int urunId) => $"Urun[{urunId}]";

    public const int AzamiAdet = 999;

    /// <summary>
    /// Siparişi oluşturur (KB-SA-02…05). Miktar satılabilir stoğu aşamaz; miktar partilere en eskisinden başlanarak ayrılır.
    /// Hata varsa sipariş oluşmaz ve stok değişmez.
    /// </summary>
    public static Sonuc<Siparis> Olustur(Musteri musteri, SiparisIstegi ist, IReadOnlyList<SatisUrunu> urunler, SatisStoku stok,
        SatisAyarlari a, DateTime simdi)
    {
        ArgumentNullException.ThrowIfNull(musteri);
        var hatalar = new List<Hata>();
        var secilen = new List<(SatisUrunu Urun, decimal PaketKg, int Adet, bool Koli)>();

        foreach (var (urunId, paketKg, adet) in ist.Satirlar)
        {
            if (adet is null or 0)
                continue;
            var u = urunler.SingleOrDefault(x => x.Id == urunId);
            var alan = AdetAlani(urunId, paketKg);
            if (u is null || !u.SatistaMi)
                hatalar.Add(new(alan, "Bu ürün şu an satışta değil."));
            else if (!a.GecerliPaketMi(paketKg))
                hatalar.Add(new(alan, "Bu paket büyüklüğü satılmıyor."));
            else if (secilen.Any(s => s.Urun.Id == urunId && s.PaketKg == paketKg))
                hatalar.Add(new(alan, "Aynı paket siparişte iki kez yazılamaz."));
            else if (adet < 0)
                hatalar.Add(new(alan, "Adet eksi olamaz."));
            else if (adet > AzamiAdet)
                hatalar.Add(new(alan, $"Bir paketten en fazla {AzamiAdet} adet alınır."));
            else if (a.KoliMi(paketKg) && !musteri.ToptanAlabilirMi)
                hatalar.Add(new(alan, "Toptan koli yalnızca onaylı firmalara satılır."));
            else
                secilen.Add((u, paketKg, adet.Value, a.KoliMi(paketKg)));
        }
        // Bir ürünün bütün paketleri birlikte satılabilir stoğu aşamaz.
        foreach (var g in secilen.GroupBy(s => s.Urun))
        {
            var kg = g.Sum(s => s.PaketKg * s.Adet);
            var satilabilir = stok.Satilabilir(g.Key.Kalem);
            if (kg > satilabilir)
                hatalar.Add(new(UrunAlani(g.Key.Id),
                    $"{g.Key.Ad} için {kg:#,##0.##} kg istendi; satılabilir miktar {satilabilir:#,##0.##} kg."));
        }
        if (secilen.Count == 0 && hatalar.Count == 0)
            hatalar.Add(new("", "En az bir paketten adet girin."));

        if (ist.Teslim is null || !Enum.IsDefined(ist.Teslim.Value))
            hatalar.Add(new(nameof(ist.Teslim), "Teslim şeklini seçin."));

        var alici = Temizle(ist.AliciAdi);
        if (alici is null)
            hatalar.Add(new(nameof(ist.AliciAdi), "Teslim alacak kişinin adını yazın."));
        else if (alici.Length > AliciAzamiUzunluk)
            hatalar.Add(new(nameof(ist.AliciAdi), $"Ad en fazla {AliciAzamiUzunluk} karakter olabilir."));

        var telefon = Musteri.TelefonDuzenle(ist.Telefon);
        if (telefon.Length is not (10 or 11) || !telefon.All(char.IsAsciiDigit))
            hatalar.Add(new(nameof(ist.Telefon), "Telefon 10 veya 11 haneli olmalıdır."));

        var adres = Temizle(ist.Adres);
        if (ist.Teslim == TeslimSekli.Kargo && adres is null)
            hatalar.Add(new(nameof(ist.Adres), "Kargo için teslimat adresini yazın."));
        else if (adres is { Length: > AdresAzamiUzunluk })
            hatalar.Add(new(nameof(ist.Adres), $"Adres en fazla {AdresAzamiUzunluk} karakter olabilir."));

        var not = Temizle(ist.Not);
        if (not is { Length: > NotAzamiUzunluk })
            hatalar.Add(new(nameof(ist.Not), $"Not en fazla {NotAzamiUzunluk} karakter olabilir."));

        if (hatalar.Count > 0)
            return Sonuc<Siparis>.Basarisiz(hatalar);

        var toptan = secilen.Any(x => x.Koli);
        var s = new Siparis
        {
            MusteriId = musteri.Id,
            Musteri = musteri,
            Zaman = simdi,
            Durum = SiparisDurumu.OdemeBekleniyor,
            ToptanMi = toptan,
            TeslimSekli = ist.Teslim!.Value,
            AliciAdi = alici!,
            Telefon = telefon,
            Adres = ist.Teslim == TeslimSekli.Kargo ? adres : null,
            Not = not,
        };
        foreach (var (u, paketKg, adet, koli) in secilen.OrderBy(x => x.Urun.Id).ThenBy(x => x.PaketKg))
            s._satirlar.Add(new SiparisSatiri(u, paketKg, adet, koli, stok.Ayir(u.Kalem, paketKg * adet)));
        s.AraToplamTl = s._satirlar.Sum(x => x.TutarTl);
        s.KargoUcretiTl = s.TeslimSekli == TeslimSekli.Kargo ? a.KargoUcretiTl : 0m;
        s.ToplamTl = s.AraToplamTl + s.KargoUcretiTl;
        return Sonuc<Siparis>.Basarili(s);
    }

    /// <summary>
    /// Personel havalenin hesaba geçtiğini görünce onaylar (KB-SA-07): sipariş "Hazırlanıyor" olur,
    /// her satır için depodan çıkış hareketi döner. Çağıran hareketleri kaydeder.
    /// </summary>
    public Sonuc<IReadOnlyList<StokHareketi>> OdemeyiOnayla(DateTime simdi, string personel)
    {
        if (Durum != SiparisDurumu.OdemeBekleniyor)
            return Sonuc<IReadOnlyList<StokHareketi>>.Basarisiz([new("", "Yalnızca ödeme bekleyen siparişin ödemesi onaylanır.")]);
        Durum = SiparisDurumu.Hazirlaniyor;
        OdemeOnayZamani = simdi;
        OdemeyiOnaylayan = personel;
        IReadOnlyList<StokHareketi> hareketler = _satirlar
            .Select(x => StokHareketi.Yeni(StokHareketTuru.SiparisCikisi, x.Kalem, -x.Kg, simdi, personel,
                aciklama: $"Sipariş {No}", siparisId: Id))
            .ToList();
        return Sonuc<IReadOnlyList<StokHareketi>>.Basarili(hareketler);
    }

    /// <summary>Kargoyla gönderilecek sipariş kargoya verilir; takip numarası isteğe bağlıdır (KB-SA-08).</summary>
    public IReadOnlyList<Hata> KargoyaVer(string? takipNo, DateTime simdi, string personel)
    {
        if (Durum != SiparisDurumu.Hazirlaniyor || TeslimSekli != TeslimSekli.Kargo)
            return [new("", "Yalnızca hazırlanan ve kargoyla gönderilecek sipariş kargoya verilir.")];
        var t = Temizle(takipNo);
        if (t is { Length: > TakipNoAzamiUzunluk })
            return [new("TakipNo", $"Takip numarası en fazla {TakipNoAzamiUzunluk} karakter olabilir.")];
        Durum = SiparisDurumu.Kargoda;
        KargoTakipNo = t;
        GonderimZamani = simdi;
        Gonderen = personel;
        return [];
    }

    /// <summary>Alım noktasından alınacak sipariş hazırlanınca müşteriye "teslime hazır" görünür (KB-SA-08).</summary>
    public IReadOnlyList<Hata> TeslimeHazirla(DateTime simdi, string personel)
    {
        if (Durum != SiparisDurumu.Hazirlaniyor || TeslimSekli != TeslimSekli.GelAl)
            return [new("", "Yalnızca hazırlanan ve alım noktasından alınacak sipariş teslime hazır olur.")];
        Durum = SiparisDurumu.TeslimeHazir;
        GonderimZamani = simdi;
        Gonderen = personel;
        return [];
    }

    public IReadOnlyList<Hata> TeslimEt(DateTime simdi, string personel)
    {
        if (Durum is not (SiparisDurumu.Kargoda or SiparisDurumu.TeslimeHazir))
            return [new("", "Yalnızca kargodaki ya da teslime hazır sipariş teslim edildi olarak işaretlenir.")];
        Durum = SiparisDurumu.TeslimEdildi;
        TeslimZamani = simdi;
        TeslimEden = personel;
        return [];
    }

    /// <summary>
    /// Yalnızca ödeme beklenirken iptal edilir (KB-SA-09); partiden ayrılan miktar serbest kalır.
    /// Personel gerekçe yazar; müşteri kendi siparişini gerekçesiz iptal edebilir.
    /// </summary>
    public IReadOnlyList<Hata> IptalEt(string? gerekce, DateTime simdi, string iptalEden, bool musteriMi)
    {
        if (Durum == SiparisDurumu.Iptal)
            return [new("", "Bu sipariş zaten iptal edilmiş.")];
        if (Durum != SiparisDurumu.OdemeBekleniyor)
            return [new("", "Ödemesi alınmış sipariş iptal edilemez.")];
        var g = Temizle(gerekce);
        if (!musteriMi && g is null)
            return [new("Gerekce", "İptal gerekçesi yazılmalıdır.")];
        if (g is { Length: > GerekceAzamiUzunluk })
            return [new("Gerekce", $"Gerekçe en fazla {GerekceAzamiUzunluk} karakter olabilir.")];
        Durum = SiparisDurumu.Iptal;
        IptalGerekcesi = g ?? "Müşteri iptal etti.";
        IptalZamani = simdi;
        IptalEden = iptalEden;
        return [];
    }

    private static string? Temizle(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
