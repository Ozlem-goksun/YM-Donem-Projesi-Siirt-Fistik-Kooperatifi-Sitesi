using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Kalite;

/// <summary>Eksper ekranı: kalitesi girilmemiş teslimatlar ve son kalite kayıtları (eksperiyle birlikte, KK-036).</summary>
public class IndexModel(VeriTabani db, KaliteAyarlari ayarlar) : PageModel
{
    public KaliteAyarlari Ayarlar => ayarlar;
    public List<Teslimat> Bekleyenler { get; private set; } = [];
    public List<Teslimat> SonKayitlar { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Bekleyenler = await db.Teslimatlar.AsNoTracking().Include(t => t.Uretici)
            .Where(t => t.Durum == TeslimatDurumu.Tartildi)
            .OrderBy(t => t.TartimZamani).ThenBy(t => t.Id).ToListAsync();
        SonKayitlar = await db.Teslimatlar.AsNoTracking().Include(t => t.Uretici)
            .Where(t => t.KaliteZamani != null)
            .OrderByDescending(t => t.KaliteZamani).Take(30).ToListAsync();
    }
}
