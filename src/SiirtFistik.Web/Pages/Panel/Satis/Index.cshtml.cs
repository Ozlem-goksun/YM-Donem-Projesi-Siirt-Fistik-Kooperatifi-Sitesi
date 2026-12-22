using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Satis;

/// <summary>Sitedeki siparişler (KK-040). Varsayılan görünüm: işlem bekleyenler (ödeme bekleyen ve hazırlanan).</summary>
public class IndexModel(VeriTabani db) : PageModel
{
    /// <summary>bekleyen (varsayılan) · tumu · ya da bir SiparisDurumu adı.</summary>
    [BindProperty(SupportsGet = true)] public string? Durum { get; set; }
    [BindProperty(SupportsGet = true)] public string? Ara { get; set; }

    public List<Siparis> Siparisler { get; private set; } = [];
    public Dictionary<SiparisDurumu, int> Sayilar { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var hepsi = await db.Siparisler.AsNoTracking().Include(s => s.Musteri).Include(s => s.Satirlar).ToListAsync();
        Sayilar = hepsi.GroupBy(s => s.Durum).ToDictionary(g => g.Key, g => g.Count());

        IEnumerable<Siparis> q = hepsi;
        if (Durum is null or "bekleyen")
            q = q.Where(s => s.Durum is SiparisDurumu.OdemeBekleniyor or SiparisDurumu.Hazirlaniyor);
        else if (Enum.TryParse<SiparisDurumu>(Durum, out var d))
            q = q.Where(s => s.Durum == d);

        var a = Ara?.Trim();
        if (!string.IsNullOrEmpty(a))
            q = q.Where(s => s.No.Contains(a, StringComparison.OrdinalIgnoreCase)
                             || s.Musteri!.GorunenAd.Contains(a, StringComparison.CurrentCultureIgnoreCase)
                             || s.Musteri.Eposta.Contains(a, StringComparison.OrdinalIgnoreCase));

        Siparisler = q.OrderByDescending(s => s.Zaman).ToList();
    }
}
