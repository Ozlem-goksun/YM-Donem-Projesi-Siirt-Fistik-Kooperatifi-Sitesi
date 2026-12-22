using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Teslimatlar;

/// <summary>Üreticiye verilen tartım fişi; kalite ve hakediş belliyse onlar da. Buradan iptal de yapılır.</summary>
public class FisModel(VeriTabani db, TimeProvider saat, KesintiAyarlari kesinti) : PageModel
{
    public Teslimat Teslimat => Gorunum.Teslimat;
    public FisGorunumu Gorunum { get; private set; } = null!;
    [BindProperty] public string? IptalGerekcesi { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var t = await YukleAsync(id);
        if (t is null)
            return NotFound();
        Gorunum = await FisGorunumu.HazirlaAsync(db, t, kesinti, panelMi: true);
        return Page();
    }

    public async Task<IActionResult> OnPostIptalAsync(int id)
    {
        var t = await YukleAsync(id);
        if (t is null)
            return NotFound();

        var hatalar = await db.TeslimatIptalEtAsync(t, IptalGerekcesi, kesinti, saat.GetLocalNow().DateTime, User.KullaniciAdi());
        if (hatalar.Count > 0)
        {
            foreach (var h in hatalar)
                ModelState.AddModelError(h.Alan, h.Mesaj);
            Gorunum = await FisGorunumu.HazirlaAsync(db, t, kesinti, panelMi: true);
            return Page();
        }

        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"{t.FisNo} iptal edildi.";
        return RedirectToPage(new { id });
    }

    private Task<Teslimat?> YukleAsync(int id) =>
        db.Teslimatlar.Include(t => t.Uretici).Include(t => t.OdemeListesi).SingleOrDefaultAsync(t => t.Id == id);
}
