using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Siparislerim;

/// <summary>Müşterinin siparişleri (KB-M-05). Adreste müşteri kimliği yoktur; müşteri yalnızca kendi siparişlerini görür.</summary>
public class IndexModel(VeriTabani db) : PageModel
{
    public Musteri Musteri { get; private set; } = null!;
    public List<Siparis> Siparisler { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        var id = User.MusteriId();
        var m = await db.Musteriler.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        if (m is null)
            return NotFound();
        Musteri = m;
        Siparisler = (await db.Siparisler.AsNoTracking().Include(s => s.Satirlar).Where(s => s.MusteriId == id).ToListAsync())
            .OrderByDescending(s => s.Zaman).ToList();
        return Page();
    }
}
