using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Web.Veri;

public static class Bicim
{
    internal static readonly CultureInfo Tr = new("tr-TR");

    public static string Kg(decimal kg) => kg.ToString("#,##0.##", Tr) + " kg";
    public static string Zaman(DateTime z) => z.ToString("dd.MM.yyyy HH:mm", Tr);
    public static string Tarih(DateTime z) => z.ToString("dd.MM.yyyy", Tr);

    /// <summary>Kilo fiyatının rakam kısmı, ör. 1.000 (birim ayrı yazılır).</summary>
    public static string Fiyat(decimal tl) => tl.ToString("#,##0.##", Tr);

    /// <summary>Ürün türünün tam adı: fiş ve formlarda (KK-029).</summary>
    public static string Tur(UrunTuru t) => t switch
    {
        UrunTuru.Ham => "Ham (yaş) fıstık",
        UrunTuru.Kuru => "Kuru fıstık",
        _ => t.ToString(),
    };

    /// <summary>Personel rolünün görünen adı (KK-033).</summary>
    public static string Rol(SiirtFistik.Cekirdek.Personeller.PersonelRolu r) =>
        r == SiirtFistik.Cekirdek.Personeller.PersonelRolu.Yonetici ? "Yönetici" : "Personel";

    /// <summary>Para tutarı, kuruşlu: 1.234,50 ₺</summary>
    public static string Tl(decimal tl) => tl.ToString("#,##0.00", Tr) + " ₺";

    public static string Tarih(DateOnly g) => g.ToString("dd.MM.yyyy", Tr);
    public static string Yuzde(decimal y) => "%" + y.ToString("0.##", Tr);

    /// <summary>Kalite sınıfı; ham fıstıkta sınıf yoktur.</summary>
    public static string Sinif(SiirtFistik.Cekirdek.Kalite.KaliteSinifi? s) => s?.ToString() ?? "—";

    /// <summary>Stok kalemi ya da teslimatın kısa ürün adı: "Ham", "Kuru A".</summary>
    public static string Kalem(UrunTuru t, SiirtFistik.Cekirdek.Kalite.KaliteSinifi? s) => s is null ? TurKisa(t) : $"{TurKisa(t)} {s}";

    public static string Durum(TeslimatDurumu d) => d switch
    {
        TeslimatDurumu.Tartildi => "Kalite bekliyor",
        TeslimatDurumu.KaliteBelirlendi => "Ödeme bekliyor",
        TeslimatDurumu.OdemeListesinde => "Ödeme listesinde",
        TeslimatDurumu.Odendi => "Ödendi",
        TeslimatDurumu.Iptal => "İptal",
        _ => d.ToString(),
    };

    public static string ListeDurumu(SiirtFistik.Cekirdek.Odemeler.OdemeListesiDurumu d) => d switch
    {
        SiirtFistik.Cekirdek.Odemeler.OdemeListesiDurumu.Hazirlandi => "Onay bekliyor",
        SiirtFistik.Cekirdek.Odemeler.OdemeListesiDurumu.Onaylandi => "Onaylandı",
        SiirtFistik.Cekirdek.Odemeler.OdemeListesiDurumu.GeriCevrildi => "Geri çevrildi",
        _ => d.ToString(),
    };

    public static string AvansDurumu(SiirtFistik.Cekirdek.Odemeler.AvansDurumu d) => d switch
    {
        SiirtFistik.Cekirdek.Odemeler.AvansDurumu.Acik => "Açık",
        SiirtFistik.Cekirdek.Odemeler.AvansDurumu.Mahsupta => "Listede mahsupta",
        SiirtFistik.Cekirdek.Odemeler.AvansDurumu.Kapandi => "Mahsup edildi",
        _ => d.ToString(),
    };

    public static string StokHareketi(SiirtFistik.Cekirdek.Stok.StokHareketTuru t) => t switch
    {
        SiirtFistik.Cekirdek.Stok.StokHareketTuru.TeslimatGirisi => "Teslimat girişi",
        SiirtFistik.Cekirdek.Stok.StokHareketTuru.TeslimatIptali => "Teslimat iptali",
        SiirtFistik.Cekirdek.Stok.StokHareketTuru.Satis => "Satış",
        SiirtFistik.Cekirdek.Stok.StokHareketTuru.IslemeCikisi => "İşlemeye çıkış",
        SiirtFistik.Cekirdek.Stok.StokHareketTuru.IslemeGirisi => "İşlemeden giriş",
        SiirtFistik.Cekirdek.Stok.StokHareketTuru.SiparisCikisi => "Sipariş çıkışı",
        _ => t.ToString(),
    };

    /// <summary>Siparişin durumu; müşteriye ve personele aynı ad (KB-SA-06).</summary>
    public static string SiparisDurumu(SiirtFistik.Cekirdek.Satis.SiparisDurumu d) => d switch
    {
        SiirtFistik.Cekirdek.Satis.SiparisDurumu.OdemeBekleniyor => "Ödeme bekleniyor",
        SiirtFistik.Cekirdek.Satis.SiparisDurumu.Hazirlaniyor => "Hazırlanıyor",
        SiirtFistik.Cekirdek.Satis.SiparisDurumu.Kargoda => "Kargoda",
        SiirtFistik.Cekirdek.Satis.SiparisDurumu.TeslimeHazir => "Teslime hazır",
        SiirtFistik.Cekirdek.Satis.SiparisDurumu.TeslimEdildi => "Teslim edildi",
        SiirtFistik.Cekirdek.Satis.SiparisDurumu.Iptal => "İptal",
        _ => d.ToString(),
    };

    public static string TeslimSekli(SiirtFistik.Cekirdek.Satis.TeslimSekli t) =>
        t == SiirtFistik.Cekirdek.Satis.TeslimSekli.Kargo ? "Kargo" : "Alım noktasından teslim";

    public static string FirmaDurumu(SiirtFistik.Cekirdek.Satis.FirmaDurumu? d) => d switch
    {
        SiirtFistik.Cekirdek.Satis.FirmaDurumu.Bekliyor => "Onay bekliyor",
        SiirtFistik.Cekirdek.Satis.FirmaDurumu.Onaylandi => "Onaylı firma",
        SiirtFistik.Cekirdek.Satis.FirmaDurumu.Reddedildi => "Reddedildi",
        _ => "Bireysel",
    };

    /// <summary>IBAN dört haneli gruplarla; yoksa tire.</summary>
    public static string Iban(string? iban) => iban is null ? "—" : SiirtFistik.Cekirdek.Ureticiler.Iban.Bicimle(iban);

    /// <summary>Üreticiye gösterilen IBAN: yalnızca ilk 4 ve son 4 karakter açık (KB-UG-07).</summary>
    public static string IbanMaskeli(string? iban) =>
        iban is not { Length: > 8 } ? "—" : SiirtFistik.Cekirdek.Ureticiler.Iban.Bicimle(iban[..4] + new string('•', iban.Length - 8) + iban[^4..]);

    /// <summary>Ödeme listesinin durumu, üreticinin anlayacağı dille (Hesabım).</summary>
    public static string UreticiOdemeDurumu(SiirtFistik.Cekirdek.Odemeler.OdemeListesiDurumu d) => d switch
    {
        SiirtFistik.Cekirdek.Odemeler.OdemeListesiDurumu.Hazirlandi => "ödeme hazırlanıyor, yönetici onayı bekleniyor",
        SiirtFistik.Cekirdek.Odemeler.OdemeListesiDurumu.Onaylandi => "ödeme onaylandı, bankaya gönderildi",
        SiirtFistik.Cekirdek.Odemeler.OdemeListesiDurumu.GeriCevrildi => "liste geri çevrildi, yeniden hazırlanacak",
        _ => d.ToString(),
    };

    public static string HesapDurumu(SiirtFistik.Cekirdek.Ureticiler.UreticiHesapDurumu d) => d switch
    {
        SiirtFistik.Cekirdek.Ureticiler.UreticiHesapDurumu.Yok => "Giriş kodu verilmedi",
        SiirtFistik.Cekirdek.Ureticiler.UreticiHesapDurumu.KodVerildi => "Giriş kodu verildi, parola belirlenmedi",
        SiirtFistik.Cekirdek.Ureticiler.UreticiHesapDurumu.KodSuresiDoldu => "Giriş kodunun süresi doldu",
        SiirtFistik.Cekirdek.Ureticiler.UreticiHesapDurumu.Etkin => "Giriş yapabiliyor",
        _ => d.ToString(),
    };

    public static string OrtaklikBitisNedeni(SiirtFistik.Cekirdek.Ureticiler.OrtaklikBitisNedeni n) => n switch
    {
        SiirtFistik.Cekirdek.Ureticiler.OrtaklikBitisNedeni.Cikma => "Kendi isteğiyle çıkma",
        SiirtFistik.Cekirdek.Ureticiler.OrtaklikBitisNedeni.Cikarilma => "Çıkarılma",
        SiirtFistik.Cekirdek.Ureticiler.OrtaklikBitisNedeni.Olum => "Ölüm",
        _ => n.ToString(),
    };

    /// <summary>Üretici listesinde hesap durumunun kısa adı.</summary>
    public static string HesapDurumuKisa(SiirtFistik.Cekirdek.Ureticiler.UreticiHesapDurumu d) => d switch
    {
        SiirtFistik.Cekirdek.Ureticiler.UreticiHesapDurumu.Yok => "Yok",
        SiirtFistik.Cekirdek.Ureticiler.UreticiHesapDurumu.KodVerildi => "Kod verildi",
        SiirtFistik.Cekirdek.Ureticiler.UreticiHesapDurumu.KodSuresiDoldu => "Kodun süresi doldu",
        SiirtFistik.Cekirdek.Ureticiler.UreticiHesapDurumu.Etkin => "Açık",
        _ => d.ToString(),
    };

    /// <summary>Ürün türünün kısa adı: tablolarda.</summary>
    public static string TurKisa(UrunTuru t) => t == UrunTuru.Ham ? "Ham" : "Kuru";

    /// <summary>Çekirdek katmanın hatalarını form alanlarına bağlar.</summary>
    public static void HatalariEkle(this ModelStateDictionary ms, IEnumerable<Hata> hatalar, string onek)
    {
        foreach (var h in hatalar)
            ms.AddModelError(h.Alan == "" ? "" : $"{onek}.{h.Alan}", h.Mesaj);
    }
}
