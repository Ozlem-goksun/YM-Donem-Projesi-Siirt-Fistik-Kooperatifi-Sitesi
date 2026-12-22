using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Odemeler;

/// <summary>Ödeme listesi: satırlar, teslimatlar, yönetici kararı (KB-O-06…08) ve banka dışa aktarımı (KB-O-09).</summary>
public class DetayModel(VeriTabani db, TimeProvider saat) : PageModel
{
    public OdemeListesi Liste { get; private set; } = null!;
    [BindProperty] public string? Gerekce { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var l = await YukleAsync(id, izle: false);
        if (l is null)
            return NotFound();
        Liste = l;
        return Page();
    }

    public async Task<IActionResult> OnGetCsvAsync(int id)
    {
        var l = await YukleAsync(id, izle: false);
        if (l is null)
            return NotFound();
        if (l.Durum != OdemeListesiDurumu.Onaylandi)
            return BadRequest();
        // Excel Türkçe karakterleri doğru açsın diye UTF-8 BOM ile.
        var icerik = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(l.BankaCsv())).ToArray();
        return File(icerik, "text/csv; charset=utf-8", $"{l.No}-banka.csv");
    }

    public Task<IActionResult> OnPostOnaylaAsync(int id) =>
        KararAsync(id, (l, simdi, kim) => l.Onayla(simdi, kim), l => $"{l.No} onaylandı. Teslimatlar ödendi olarak işaretlendi.");

    public Task<IActionResult> OnPostGeriCevirAsync(int id) =>
        KararAsync(id, (l, simdi, kim) => l.GeriCevir(Gerekce, simdi, kim), l => $"{l.No} geri çevrildi. Teslimatlar yeniden ödeme bekliyor.");

    private async Task<IActionResult> KararAsync(int id,
        Func<OdemeListesi, DateTime, string, IReadOnlyList<SiirtFistik.Cekirdek.Ortak.Hata>> karar, Func<OdemeListesi, string> mesaj)
    {
        if (!User.YoneticiMi())
            return Forbid();
        var l = await YukleAsync(id, izle: true);
        if (l is null)
            return NotFound();

        var hatalar = karar(l, saat.GetLocalNow().DateTime, User.KullaniciAdi());
        if (hatalar.Count > 0)
        {
            foreach (var h in hatalar)
                ModelState.AddModelError(h.Alan == "Gerekce" ? nameof(Gerekce) : "", h.Mesaj);
            Liste = l;
            return Page();
        }
        await db.SaveChangesAsync();
        TempData["Bilgi"] = mesaj(l);
        return RedirectToPage(new { id });
    }

    private Task<OdemeListesi?> YukleAsync(int id, bool izle)
    {
        var q = db.OdemeListeleri.Include(l => l.Satirlar).Include(l => l.Teslimatlar).ThenInclude(t => t.Uretici).Include(l => l.Avanslar)
            .AsSplitQuery();
        return (izle ? q : q.AsNoTracking()).SingleOrDefaultAsync(l => l.Id == id);
    }
}
