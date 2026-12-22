using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Stok;

/// <summary>Partinin iç izlenebilirliği (KB-PT-03): hangi fişlerden oluştuğu ve hangi siparişlere gittiği. Yalnızca panelde.</summary>
public class PartiModel(VeriTabani db) : PageModel
{
    public Parti Parti { get; private set; } = null!;
    public decimal Kalan { get; private set; }
    public List<(StokHareketi Giris, Teslimat? Teslimat)> Kaynaklar { get; private set; } = [];
    public List<(Siparis Siparis, decimal Kg)> Siparisler { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var stok = await db.SatisStokuAsync();
        var p = stok.Partiler.SingleOrDefault(x => x.Id == id);
        if (p is null)
            return NotFound();
        Parti = p;
        Kalan = stok.PartiKalani(p);

        var girisler = await db.StokHareketleri.AsNoTracking().Where(h => h.PartiId == id).OrderBy(h => h.Zaman).ToListAsync();
        var tidler = girisler.Where(h => h.TeslimatId != null).Select(h => h.TeslimatId!.Value).ToList();
        var teslimatlar = await db.Teslimatlar.AsNoTracking().Include(t => t.Uretici).Where(t => tidler.Contains(t.Id)).ToDictionaryAsync(t => t.Id);
        Kaynaklar = girisler.Select(h => (h, h.TeslimatId is int t ? teslimatlar.GetValueOrDefault(t) : null)).ToList();

        var tahsisler = await db.SiparisTahsisleri.AsNoTracking().Where(t => t.PartiId == id)
            .Join(db.SiparisSatirlari, t => t.SiparisSatiriId, s => s.Id, (t, s) => new { t.Kg, s.SiparisId }).ToListAsync();
        var sidler = tahsisler.Select(t => t.SiparisId).Distinct().ToList();
        var siparisler = await db.Siparisler.AsNoTracking().Include(s => s.Musteri).Where(s => sidler.Contains(s.Id)).ToDictionaryAsync(s => s.Id);
        Siparisler = tahsisler.GroupBy(t => t.SiparisId).Select(g => (siparisler[g.Key], g.Sum(t => t.Kg)))
            .OrderByDescending(x => x.Item1.Zaman).ToList();
        return Page();
    }
}
