using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Teslimatlar;

/// <summary>Seçilen günün teslimatları; ortak ve ortak dışı toplamlar ayrı (KK-009).</summary>
public class IndexModel(VeriTabani db, TimeProvider saat) : PageModel
{
    [BindProperty(SupportsGet = true)] public DateOnly? Tarih { get; set; }

    public DateOnly Gun { get; private set; }
    public List<Teslimat> Liste { get; private set; } = [];
    public GunOzeti Ozet { get; private set; } = null!;

    public async Task OnGetAsync()
    {
        Gun = Tarih ?? DateOnly.FromDateTime(saat.GetLocalNow().DateTime);
        Liste = await GunlukAsync(db, Gun);
        Ozet = GunOzeti.Hesapla(Liste);
    }

    public static async Task<List<Teslimat>> GunlukAsync(VeriTabani db, DateOnly gun)
    {
        var bas = gun.ToDateTime(TimeOnly.MinValue);
        var son = bas.AddDays(1);
        return await db.Teslimatlar.AsNoTracking().Include(t => t.Uretici)
            .Where(t => t.TartimZamani >= bas && t.TartimZamani < son)
            .OrderBy(t => t.TartimZamani).ThenBy(t => t.Id)
            .ToListAsync();
    }
}
