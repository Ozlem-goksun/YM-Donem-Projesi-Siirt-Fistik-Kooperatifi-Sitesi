using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Hesabim;

/// <summary>
/// Üreticinin kendi tartım fişi (KB-UG-07). Başka üreticinin fişi istenirse sayfa yokmuş gibi davranılır (KB-UG-06).
/// </summary>
public class FisModel(VeriTabani db, KesintiAyarlari kesinti) : PageModel
{
    public FisGorunumu Gorunum { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ureticiId = User.UreticiId();
        var t = await db.Teslimatlar.AsNoTracking().Include(x => x.Uretici).Include(x => x.OdemeListesi)
            .SingleOrDefaultAsync(x => x.Id == id && x.UreticiId == ureticiId);
        if (t is null)
            return NotFound();
        Gorunum = await FisGorunumu.HazirlaAsync(db, t, kesinti, panelMi: false);
        return Page();
    }
}
