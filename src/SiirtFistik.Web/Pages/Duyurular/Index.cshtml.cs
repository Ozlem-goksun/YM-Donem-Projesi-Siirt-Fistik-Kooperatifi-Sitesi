using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Duyurular;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Duyurular;

public class IndexModel(VeriTabani db) : PageModel
{
    public List<Duyuru> Liste { get; private set; } = [];

    public async Task OnGetAsync() =>
        Liste = await db.Duyurular.AsNoTracking()
            .SitedeGorunenler()
            .ToListAsync();
}
