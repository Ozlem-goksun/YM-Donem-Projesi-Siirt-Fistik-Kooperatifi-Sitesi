using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Web.Veri;

/// <summary>
/// Sayfaların ortak kullandığı veri yükleme işleri. Kural yazılmaz; çekirdekteki hesaplara veri hazırlanır.
/// SQLite ondalık sayılarda toplama ve sıralama yapamadığı için hesaplar bellekte yapılır.
/// </summary>
public static class Hesaplar
{
    public static async Task<UreticiBakiyesi> UreticiBakiyesiAsync(this VeriTabani db, int ureticiId, KesintiAyarlari k, int? haricTeslimatId = null)
    {
        var teslimatlar = await db.Teslimatlar.AsNoTracking()
            .Where(t => t.UreticiId == ureticiId && t.Id != haricTeslimatId).ToListAsync();
        var avanslar = await db.Avanslar.AsNoTracking().Where(a => a.UreticiId == ureticiId).ToListAsync();
        var satirlar = await db.OdemeSatirlari.AsNoTracking().Where(s => s.UreticiId == ureticiId)
            .Join(db.OdemeListeleri, s => s.OdemeListesiId, l => l.Id, (s, l) => new { s, l.Durum }).ToListAsync();
        return UreticiBakiyesi.Hesapla(teslimatlar, avanslar, satirlar.Select(x => (x.s, x.Durum)), await db.FiyatBulucuAsync(), k);
    }

    public static async Task<IReadOnlyDictionary<StokKalemi, decimal>> StokDurumuAsync(this VeriTabani db) =>
        Depo.Durum(await db.StokHareketleri.AsNoTracking().ToListAsync());

    /// <summary>
    /// Satış stoğu (KK-040): partiler, iptal edilmemiş siparişlerin parti tahsisleri ve depo durumu.
    /// Partiler izlenen (tracked) nesnelerdir; sipariş oluştururken tahsis bunlara bağlanır.
    /// </summary>
    public static async Task<SatisStoku> SatisStokuAsync(this VeriTabani db)
    {
        var partiler = await db.Partiler.ToListAsync();
        var sozluk = partiler.ToDictionary(p => p.Id);
        var tahsisler = await db.SiparisTahsisleri.AsNoTracking()
            .Join(db.SiparisSatirlari, t => t.SiparisSatiriId, s => s.Id, (t, s) => new { t.PartiId, t.Kg, s.SiparisId })
            .Join(db.Siparisler, x => x.SiparisId, s => s.Id, (x, s) => new { x.PartiId, x.Kg, s.Durum })
            .Where(x => x.Durum != SiparisDurumu.Iptal)
            .ToListAsync();
        var depodanCikan = new[] { SiparisDurumu.Hazirlaniyor, SiparisDurumu.Kargoda, SiparisDurumu.TeslimeHazir, SiparisDurumu.TeslimEdildi };
        return new SatisStoku(partiler,
            tahsisler.Select(x => new TahsisBilgisi(sozluk[x.PartiId], x.Kg, depodanCikan.Contains(x.Durum))),
            await db.StokDurumuAsync());
    }

    /// <summary>
    /// Teslimatı iptal eder. Kalitesi belirlenmişse stok girişi geri alınır (KB-T-19) ve
    /// iptal, üreticinin açık avansını ürün değerinin üstüne çıkaracaksa yapılmaz (KB-T-20).
    /// Kaydetmez; çağıran SaveChanges yapar.
    /// </summary>
    public static async Task<IReadOnlyList<Hata>> TeslimatIptalEtAsync(this VeriTabani db, Teslimat t, string? gerekce,
        KesintiAyarlari k, DateTime simdi, string personel)
    {
        StokHareketi? geriAlma = null;
        if (t.Durum == TeslimatDurumu.KaliteBelirlendi)
        {
            var sonra = await db.UreticiBakiyesiAsync(t.UreticiId, k, haricTeslimatId: t.Id);
            if (Avans.TeslimatIptaliEngeli(sonra.OdenmemisNetDeger, sonra.AcikAvans) is { } engel)
                return [engel];
            var partide = await db.StokHareketleri.AnyAsync(h =>
                h.TeslimatId == t.Id && h.Tur == StokHareketTuru.TeslimatGirisi && h.PartiId != null);
            var stok = await db.SatisStokuAsync();
            var s = Depo.TeslimatIptali(t, stok.KullanilabilirDepo, simdi, personel, partide);
            if (!s.BasariliMi)
                return s.Hatalar;
            geriAlma = s.Deger;
        }

        var hatalar = t.IptalEt(gerekce, simdi, personel);
        if (hatalar.Count == 0 && geriAlma is not null)
            db.StokHareketleri.Add(geriAlma);
        return hatalar;
    }
}
