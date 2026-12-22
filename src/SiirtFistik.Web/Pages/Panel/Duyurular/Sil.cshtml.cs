using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SiirtFistik.Cekirdek.Duyurular;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Duyurular;

/// <summary>
/// Duyuruyu kalıcı olarak siler (KB-D-09). Silmeden önce ayrı bir onay sayfası gösterilir;
/// geri alınabilir bir yol isteyen arşivlemeyi kullanır (KK-033).
/// </summary>
public class SilModel(VeriTabani db) : PageModel
{
    public Duyuru Duyuru { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var d = await db.Duyurular.FindAsync(id);
        if (d is null)
            return NotFound();
        Duyuru = d;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var d = await db.Duyurular.FindAsync(id);
        if (d is null)
            return NotFound();

        var arsivdeydi = d.ArsivdeMi;
        db.Duyurular.Remove(d);
        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"\"{d.Baslik}\" kalıcı olarak silindi.";
        return RedirectToPage("Index", new { arsiv = arsivdeydi });
    }
}
