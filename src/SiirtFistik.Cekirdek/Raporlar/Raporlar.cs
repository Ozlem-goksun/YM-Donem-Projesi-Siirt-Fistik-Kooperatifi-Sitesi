using SiirtFistik.Cekirdek.Fiyatlar;
using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Cekirdek.Raporlar;

/// <summary>Onaylanmış ödeme listelerinin toplamları.</summary>
public sealed record OdemeToplami(int ListeSayisi, int SatirSayisi, decimal Hakedis, decimal Stopaj, decimal BorsaTescil,
    decimal BagKur, decimal AvansMahsubu, decimal Net);

/// <summary>Dönem raporu (KB-R-01, KB-R-02). Aralığın iki ucu dahildir.</summary>
public sealed record DonemRaporu(DateOnly Baslangic, DateOnly Bitis, GunOzeti Alim,
    IReadOnlyDictionary<StokKalemi, decimal> KaliteDagilimi, int KaliteBekleyenSayisi, OdemeToplami Odemeler)
{
    public static DonemRaporu Hesapla(DateOnly bas, DateOnly bit, IEnumerable<Teslimat> teslimatlar, IEnumerable<OdemeListesi> listeler)
    {
        if (bit < bas)
            throw new ArgumentException("Bitiş başlangıçtan önce olamaz.");

        bool Aralikta(DateTime z) { var g = DateOnly.FromDateTime(z); return g >= bas && g <= bit; }

        var donem = teslimatlar.Where(t => Aralikta(t.TartimZamani)).ToList();
        var dagilim = StokKalemi.Alim.ToDictionary(k => k, _ => 0m);
        foreach (var t in donem.Where(t => t.Durum != TeslimatDurumu.Iptal && t.OdemeyeEsasKg is not null))
            dagilim[new(t.UrunTuru, t.Sinif)] += t.OdemeyeEsasKg!.Value;

        var onayli = listeler.Where(l => l.Durum == OdemeListesiDurumu.Onaylandi && l.KararZamani is DateTime z && Aralikta(z)).ToList();
        var satirlar = onayli.SelectMany(l => l.Satirlar).ToList();

        return new DonemRaporu(bas, bit, GunOzeti.Hesapla(donem), dagilim,
            donem.Count(t => t.Durum == TeslimatDurumu.Tartildi),
            new OdemeToplami(onayli.Count, satirlar.Count, satirlar.Sum(s => s.Hakedis), satirlar.Sum(s => s.Stopaj),
                satirlar.Sum(s => s.BorsaTescil), satirlar.Sum(s => s.BagKur), satirlar.Sum(s => s.AvansMahsubu), satirlar.Sum(s => s.Net)));
    }
}

/// <summary>Borsa tescil listesinin bir satırı: bir alım (teslimat).</summary>
public sealed record BorsaTescilSatiri(DateTime TartimZamani, string FisNo, string TcKimlikNo, string AdSoyad, UrunTuru Tur,
    KaliteSinifi? Sinif, decimal Kg, decimal BirimFiyat, decimal Tutar, decimal TescilUcreti);

/// <summary>
/// Borsa tescil listesi (KB-R-03): tartım tarihi aralıktaki, kalitesi ve fiyatı belli teslimatlar.
/// Ödeme listesine alınmış teslimatta dondurulmuş fiyat, alınmamışta tartım gününün fiyatı kullanılır.
/// Tescil ücreti ödeme listesindeki kesintiyle aynı kuralla hesaplanır, kuruş farkı olmaz.
/// </summary>
public static class BorsaTescilListesi
{
    public static IReadOnlyList<BorsaTescilSatiri> Hazirla(DateOnly bas, DateOnly bit, IEnumerable<Teslimat> teslimatlar,
        Func<DateOnly, GunlukFiyat?> fiyatBul, KesintiAyarlari k)
    {
        var satirlar = new List<BorsaTescilSatiri>();
        foreach (var t in teslimatlar.Where(t => t.Durum != TeslimatDurumu.Iptal && t.OdemeyeEsasKg is not null).OrderBy(t => t.TartimZamani))
        {
            var gun = DateOnly.FromDateTime(t.TartimZamani);
            if (gun < bas || gun > bit)
                continue;
            var fiyat = t.BirimFiyatTlKg ?? fiyatBul(gun)?.BirimFiyat(t.UrunTuru, t.Sinif);
            if (fiyat is null)
                continue;
            var tutar = t.HakedisHesapla(fiyat.Value);
            satirlar.Add(new(t.TartimZamani, t.FisNo, t.Uretici?.TcKimlikNo ?? "", t.Uretici?.AdSoyad ?? "", t.UrunTuru, t.Sinif,
                t.OdemeyeEsasKg!.Value, fiyat.Value, tutar, KesintiHesabi.Hesapla(tutar, k).BorsaTescil));
        }
        return satirlar;
    }
}
