using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Web.Veri;

/// <summary>
/// Bir üreticinin dökümü: teslimatlar, hakedişler, avanslar, ödemeler ve bakiye (KB-B-01…03).
/// Paneldeki üretici sayfası ve üreticinin Hesabım sayfası aynı dökümü gösterir (KB-UG-07).
/// </summary>
public sealed class UreticiDokumu
{
    public required Uretici Uretici { get; init; }
    /// <summary>Yeniden eskiye.</summary>
    public required List<Teslimat> Teslimatlar { get; init; }
    /// <summary>İptaller hariç; ham ve kuru ayrı (KK-029).</summary>
    public required GunOzeti Ozet { get; init; }
    public required UreticiBakiyesi Bakiye { get; init; }
    public required List<Avans> Avanslar { get; init; }
    /// <summary>Yeniden eskiye.</summary>
    public required List<(OdemeSatiri Satir, OdemeListesi Liste)> Odemeler { get; init; }
    /// <summary>Teslimat kimliği → hakediş (dondurulmuş ya da tartım gününün fiyatıyla); fiyat yoksa yok.</summary>
    public required Dictionary<int, decimal> Hakedisler { get; init; }

    public static async Task<UreticiDokumu?> YukleAsync(VeriTabani db, int id, KesintiAyarlari kesinti)
    {
        var u = await db.Ureticiler.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        if (u is null)
            return null;

        var teslimatlar = await db.Teslimatlar.AsNoTracking()
            .Where(t => t.UreticiId == id)
            .OrderByDescending(t => t.TartimZamani)
            .ToListAsync();
        var avanslar = (await db.Avanslar.AsNoTracking().Where(a => a.UreticiId == id).ToListAsync())
            .OrderByDescending(a => a.Zaman).ToList();
        var odemeler = (await db.OdemeSatirlari.AsNoTracking().Where(s => s.UreticiId == id)
                .Join(db.OdemeListeleri.AsNoTracking(), s => s.OdemeListesiId, l => l.Id, (s, l) => new { s, l }).ToListAsync())
            .OrderByDescending(x => x.l.HazirlanmaZamani).Select(x => (x.s, x.l)).ToList();

        var fiyatBul = await db.FiyatBulucuAsync();
        var hakedisler = new Dictionary<int, decimal>();
        foreach (var t in teslimatlar.Where(t => t.OdemeyeEsasKg is not null && t.Durum != TeslimatDurumu.Iptal))
        {
            var f = t.BirimFiyatTlKg ?? fiyatBul(DateOnly.FromDateTime(t.TartimZamani))?.BirimFiyat(t.UrunTuru, t.Sinif);
            if (f is decimal fiyat)
                hakedisler[t.Id] = t.HakedisTl ?? t.HakedisHesapla(fiyat);
        }

        return new UreticiDokumu
        {
            Uretici = u,
            Teslimatlar = teslimatlar,
            Ozet = GunOzeti.Hesapla(teslimatlar),
            Bakiye = UreticiBakiyesi.Hesapla(teslimatlar, avanslar, odemeler.Select(x => (x.s, x.l.Durum)), fiyatBul, kesinti),
            Avanslar = avanslar,
            Odemeler = odemeler,
            Hakedisler = hakedisler,
        };
    }
}

/// <summary>Tartım fişinin hesap kısmı: birim fiyat ve kesintiler. Fiş panelde ve Hesabım'da aynıdır.</summary>
public sealed record FisGorunumu(Teslimat Teslimat, decimal? BirimFiyat, KesintiDokumu? Kesintiler, bool PanelMi)
{
    /// <summary>Birim fiyat: listeye alınmışsa dondurulmuş fiyat, değilse tartım gününün fiyatı (B-003). Yoksa boş.</summary>
    public static async Task<FisGorunumu> HazirlaAsync(VeriTabani db, Teslimat t, KesintiAyarlari kesinti, bool panelMi)
    {
        if (t.OdemeyeEsasKg is null || t.Durum == TeslimatDurumu.Iptal)
            return new(t, null, null, panelMi);
        var fiyat = t.BirimFiyatTlKg
            ?? (await db.GunlukFiyatlar.AsNoTracking().SingleOrDefaultAsync(f => f.Tarih == DateOnly.FromDateTime(t.TartimZamani)))
                ?.BirimFiyat(t.UrunTuru, t.Sinif);
        return new(t, fiyat, fiyat is decimal f ? KesintiHesabi.Hesapla(t.HakedisHesapla(f), kesinti) : null, panelMi);
    }
}
