using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel;

/// <summary>Ana pano: bugünün özeti ve son tartımlar.</summary>
public class IndexModel(VeriTabani db, TimeProvider saat) : PageModel
{
    public GunOzeti Ozet { get; private set; } = null!;
    public List<Teslimat> SonTartimlar { get; private set; } = [];
    public int UreticiSayisi { get; private set; }
    public int OrtakSayisi { get; private set; }
    public int KaliteBekleyen { get; private set; }
    public int OnayBekleyenListe { get; private set; }
    public bool BugununFiyatiVar { get; private set; }

    public async Task OnGetAsync()
    {
        var bugun = await Teslimatlar.IndexModel.GunlukAsync(db, DateOnly.FromDateTime(saat.GetLocalNow().DateTime));
        Ozet = GunOzeti.Hesapla(bugun);
        SonTartimlar = bugun.OrderByDescending(t => t.TartimZamani).ThenByDescending(t => t.Id).Take(10).ToList();
        UreticiSayisi = await db.Ureticiler.CountAsync();
        OrtakSayisi = await db.Ureticiler.CountAsync(u => u.OrtakMi);
        KaliteBekleyen = await db.Teslimatlar.CountAsync(t => t.Durum == TeslimatDurumu.Tartildi);
        OnayBekleyenListe = await db.OdemeListeleri.CountAsync(l => l.Durum == SiirtFistik.Cekirdek.Odemeler.OdemeListesiDurumu.Hazirlandi);
        var gun = DateOnly.FromDateTime(saat.GetLocalNow().DateTime);
        BugununFiyatiVar = await db.GunlukFiyatlar.AnyAsync(f => f.Tarih == gun);
    }
}
