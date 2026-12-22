using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Fiyatlar;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Hesabim;

/// <summary>
/// Üreticinin kendi dökümü (KB-UG-07): bakiye özeti, teslimatlar, ödemeler, avanslar ve son ilan edilen fiyat.
/// Adreste üretici kimliği yoktur; oturumdaki üretici gösterilir (KB-UG-06). Yalnızca okunur.
/// </summary>
public class IndexModel(VeriTabani db, KesintiAyarlari kesinti, TimeProvider saat) : PageModel
{
    public UreticiDokumu Dokum { get; private set; } = null!;
    public GunlukFiyat? SonFiyat { get; private set; }
    public KesintiAyarlari Kesinti => kesinti;

    /// <summary>Geri çevrilen listelerdeki satırlar üreticiye gösterilmez; o teslimatlar yeniden listeye girer.</summary>
    public IEnumerable<(OdemeSatiri Satir, OdemeListesi Liste)> Odemeler =>
        Dokum.Odemeler.Where(x => x.Liste.Durum != OdemeListesiDurumu.GeriCevrildi);

    public async Task<IActionResult> OnGetAsync()
    {
        var d = await UreticiDokumu.YukleAsync(db, User.UreticiId(), kesinti);
        if (d is null)
            return NotFound();
        Dokum = d;
        var bugun = DateOnly.FromDateTime(saat.GetLocalNow().DateTime);
        SonFiyat = await db.GunlukFiyatlar.AsNoTracking().Where(f => f.Tarih <= bugun)
            .OrderByDescending(f => f.Tarih).FirstOrDefaultAsync();
        return Page();
    }
}
