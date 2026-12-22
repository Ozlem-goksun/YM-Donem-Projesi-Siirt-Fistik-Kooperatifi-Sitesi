using SiirtFistik.Cekirdek.Fiyatlar;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Cekirdek.Odemeler;

/// <summary>
/// Bir üreticinin kooperatifle hesabı (KB-B-01). Tutarlar TL.
/// <para>Alacak = ödenmemiş net değer − açık avans. Hiçbir zaman eksi olmaz (avans sınırı, KB-A-02).</para>
/// </summary>
public sealed record UreticiBakiyesi(
    int KaliteBekleyenSayisi,
    int FiyatBekleyenSayisi,
    decimal OdenmemisHakedis,
    decimal OdenmemisNetDeger,
    decimal ListedeOdemeBekleyen,
    decimal OdenenHakedis,
    decimal OdenenKesinti,
    decimal OdenenNet,
    decimal AcikAvans,
    decimal ToplamVerilenAvans)
{
    /// <summary>Kooperatifin bu üreticiye bugün borcu (ödeme listesine girmemiş kısım).</summary>
    public decimal Alacak => OdenmemisNetDeger - AcikAvans;

    /// <summary>
    /// Hesaplar. Ödenen kısım onaylı ödeme satırlarından, listede bekleyen kısım hazırlanmış satırlardan,
    /// ödenmemiş kısım "Kalite belirlendi" durumundaki teslimatlardan ve tartım gününün fiyatından gelir.
    /// </summary>
    public static UreticiBakiyesi Hesapla(IEnumerable<Teslimat> teslimatlar, IEnumerable<Avans> avanslar,
        IEnumerable<(OdemeSatiri Satir, OdemeListesiDurumu Durum)> satirlar, Func<DateOnly, GunlukFiyat?> fiyatBul, KesintiAyarlari k)
    {
        var t = teslimatlar.ToList();
        var kaliteBekleyen = t.Count(x => x.Durum == TeslimatDurumu.Tartildi);

        var fiyatBekleyen = 0;
        var odenmemis = new List<KesintiDokumu>();
        foreach (var x in t.Where(x => x.Durum == TeslimatDurumu.KaliteBelirlendi))
        {
            var f = fiyatBul(DateOnly.FromDateTime(x.TartimZamani));
            if (f is null) fiyatBekleyen++;
            else odenmemis.Add(KesintiHesabi.Hesapla(x.HakedisHesapla(f.BirimFiyat(x.UrunTuru, x.Sinif)), k));
        }
        var toplam = KesintiDokumu.Topla(odenmemis);

        var s = satirlar.ToList();
        var onayli = s.Where(x => x.Durum == OdemeListesiDurumu.Onaylandi).Select(x => x.Satir).ToList();
        var bekleyen = s.Where(x => x.Durum == OdemeListesiDurumu.Hazirlandi).Select(x => x.Satir).ToList();
        var a = avanslar.ToList();

        return new UreticiBakiyesi(
            kaliteBekleyen,
            fiyatBekleyen,
            toplam.Hakedis,
            toplam.NetDeger,
            bekleyen.Sum(x => x.Net),
            onayli.Sum(x => x.Hakedis),
            onayli.Sum(x => x.ToplamKesinti),
            onayli.Sum(x => x.Net),
            a.Where(x => x.Durum == AvansDurumu.Acik).Sum(x => x.Tutar),
            a.Sum(x => x.Tutar));
    }
}
