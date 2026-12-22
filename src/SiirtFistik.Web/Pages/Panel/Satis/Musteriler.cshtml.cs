using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Satis;

/// <summary>
/// Sitedeki müşteriler (KB-M-03). Firma başvurusunu yalnızca yönetici onaylar ya da reddeder;
/// onaylı firma eşiğin üstündeki siparişte toptan fiyattan alır.
/// </summary>
public class MusterilerModel(VeriTabani db, TimeProvider saat) : PageModel
{
    /// <summary>tumu (varsayılan) · bireysel · bekleyen · onayli · reddedilen</summary>
    [BindProperty(SupportsGet = true)] public string? Tur { get; set; }
    [BindProperty(SupportsGet = true)] public string? Ara { get; set; }
    [BindProperty] public string? Gerekce { get; set; }

    public List<(Musteri Musteri, int SiparisSayisi, decimal Toplam)> Satirlar { get; private set; } = [];
    public int BekleyenSayisi { get; private set; }

    public async Task OnGetAsync()
    {
        var musteriler = await db.Musteriler.AsNoTracking().ToListAsync();
        BekleyenSayisi = musteriler.Count(m => m.FirmaDurumu == FirmaDurumu.Bekliyor);
        var siparisler = await db.Siparisler.AsNoTracking().Where(s => s.Durum != SiparisDurumu.Iptal)
            .Select(s => new { s.MusteriId, s.ToplamTl }).ToListAsync();

        IEnumerable<Musteri> q = Tur switch
        {
            "bireysel" => musteriler.Where(m => m.Tur == MusteriTuru.Bireysel),
            "bekleyen" => musteriler.Where(m => m.FirmaDurumu == FirmaDurumu.Bekliyor),
            "onayli" => musteriler.Where(m => m.FirmaDurumu == FirmaDurumu.Onaylandi),
            "reddedilen" => musteriler.Where(m => m.FirmaDurumu == FirmaDurumu.Reddedildi),
            _ => musteriler,
        };
        var a = Ara?.Trim();
        if (!string.IsNullOrEmpty(a))
            q = q.Where(m => m.GorunenAd.Contains(a, StringComparison.CurrentCultureIgnoreCase)
                             || m.AdSoyad.Contains(a, StringComparison.CurrentCultureIgnoreCase)
                             || m.Eposta.Contains(a, StringComparison.OrdinalIgnoreCase)
                             || (m.VergiNo ?? "").Contains(a));

        Satirlar = q.OrderBy(m => m.FirmaDurumu == FirmaDurumu.Bekliyor ? 0 : 1).ThenByDescending(m => m.KayitZamani)
            .Select(m => (m, siparisler.Count(s => s.MusteriId == m.Id), siparisler.Where(s => s.MusteriId == m.Id).Sum(s => s.ToplamTl)))
            .ToList();
    }

    public Task<IActionResult> OnPostOnaylaAsync(int id) =>
        KararAsync(id, m => m.FirmaOnayla(saat.GetLocalNow().DateTime, User.KullaniciAdi()), "Firma onaylandı; eşiğin üstündeki siparişlerde toptan fiyat uygulanır.");

    public Task<IActionResult> OnPostReddetAsync(int id) =>
        KararAsync(id, m => m.FirmaReddet(Gerekce, saat.GetLocalNow().DateTime, User.KullaniciAdi()), "Firma başvurusu reddedildi.");

    private async Task<IActionResult> KararAsync(int id, Func<Musteri, IReadOnlyList<SiirtFistik.Cekirdek.Ortak.Hata>> islem, string bilgi)
    {
        if (!User.YoneticiMi())
            return Forbid();
        var m = await db.Musteriler.FindAsync(id);
        if (m is null)
            return NotFound();
        var hatalar = islem(m);
        if (hatalar.Count > 0)
            TempData["Hata"] = string.Join(" ", hatalar.Select(h => h.Mesaj));
        else
        {
            await db.SaveChangesAsync();
            TempData["Bilgi"] = $"{m.GorunenAd}: {bilgi}";
        }
        return RedirectToPage(new { Tur, Ara });
    }
}
