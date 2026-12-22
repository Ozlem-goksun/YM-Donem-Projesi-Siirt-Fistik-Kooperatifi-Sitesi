using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Duyurular;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Duyurular;

public class DetayModel(VeriTabani db) : PageModel
{
    public Duyuru Duyuru { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Yayında olmayan duyuru sitede yokmuş gibi davranır (KB-D-03).
        var d = await db.Duyurular.AsNoTracking().SitedeGorunenler().SingleOrDefaultAsync(x => x.Id == id);
        if (d is null)
            return NotFound();
        Duyuru = d;
        return Page();
    }
}
