using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Duyurular;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Duyurular;

/// <summary>
/// Duyuru listesi. Ana liste arşivde olmayanları, arşiv görünümü (?arsiv=true) arşivdekileri gösterir.
/// Yayından kaldırma, arşivleme ve silmeyi her personel yapabilir (KK-033).
/// </summary>
public class IndexModel(VeriTabani db) : PageModel
{
    [BindProperty(SupportsGet = true)] public bool Arsiv { get; set; }
    public List<Duyuru> Liste { get; private set; } = [];
    public int ArsivdekiSayi { get; private set; }

    public async Task OnGetAsync()
    {
        Liste = await db.Duyurular.AsNoTracking()
            .Where(d => d.ArsivdeMi == Arsiv)
            .OrderByDescending(d => d.YayinZamani).ThenByDescending(d => d.Id).ToListAsync();
        ArsivdekiSayi = await db.Duyurular.CountAsync(d => d.ArsivdeMi);
    }

    public async Task<IActionResult> OnPostYayinAsync(int id, bool yayinda)
    {
        var d = await db.Duyurular.FindAsync(id);
        if (d is null)
            return NotFound();
        if (yayinda && d.ArsivdeMi)
        {
            TempData["Hata"] = "Arşivdeki duyuru yayımlanamaz; önce arşivden çıkarın.";
            return RedirectToPage(new { arsiv = true });
        }

        if (yayinda) d.Yayinla(); else d.YayindanKaldir();
        await db.SaveChangesAsync();
        TempData["Bilgi"] = yayinda ? $"\"{d.Baslik}\" yayımlandı." : $"\"{d.Baslik}\" yayından kaldırıldı.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostArsivAsync(int id, bool arsivle)
    {
        var d = await db.Duyurular.FindAsync(id);
        if (d is null)
            return NotFound();

        if (arsivle) d.Arsivle(); else d.ArsivdenCikar();
        await db.SaveChangesAsync();
        TempData["Bilgi"] = arsivle
            ? $"\"{d.Baslik}\" arşive kaldırıldı."
            : $"\"{d.Baslik}\" arşivden çıkarıldı; yayında değil olarak listede.";
        return RedirectToPage(new { arsiv = arsivle });
    }
}
