using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Odemeler;

/// <summary>Ödeme listeleri ve açık avanslar (KK-036).</summary>
public class IndexModel(VeriTabani db) : PageModel
{
    public List<OdemeListesi> Listeler { get; private set; } = [];
    public List<(Avans Avans, string AdSoyad)> AcikAvanslar { get; private set; } = [];
    public int OdemeBekleyenTeslimat { get; private set; }

    public async Task OnGetAsync()
    {
        Listeler = await db.OdemeListeleri.AsNoTracking().Include(l => l.Satirlar)
            .OrderByDescending(l => l.HazirlanmaZamani).ToListAsync();
        AcikAvanslar = (await db.Avanslar.AsNoTracking().Where(a => a.Durum != AvansDurumu.Kapandi)
                .Join(db.Ureticiler, a => a.UreticiId, u => u.Id, (a, u) => new { a, u.AdSoyad })
                .OrderBy(x => x.a.Zaman).ToListAsync())
            .Select(x => (x.a, x.AdSoyad)).ToList();
        OdemeBekleyenTeslimat = await db.Teslimatlar.CountAsync(t => t.Durum == TeslimatDurumu.KaliteBelirlendi);
    }
}
