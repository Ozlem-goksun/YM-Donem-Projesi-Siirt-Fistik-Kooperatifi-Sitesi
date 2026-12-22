using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Web.Veri;
using SiparisKaydi = SiirtFistik.Cekirdek.Satis.Siparis;

namespace SiirtFistik.Web.Pages.Siparislerim;

/// <summary>
/// Müşterinin sipariş ayrıntısı (KB-M-05, KB-SA-10): ürünlerin partisi, ödeme bilgisi ve durum geçmişi.
/// Başkasının siparişi istenirse "bulunamadı" döner; varlığı bile belli edilmez.
/// </summary>
public class DetayModel(VeriTabani db, TimeProvider saat, SatisAyarlari ayarlar) : PageModel
{
    public Musteri Musteri { get; private set; } = null!;
    public SiparisKaydi Siparis { get; private set; } = null!;
    public SatisAyarlari Ayarlar => ayarlar;

    public async Task<IActionResult> OnGetAsync(int id) => await YukleAsync(id) ? Page() : NotFound();

    /// <summary>Müşteri, ödemesi alınmamış siparişini gerekçe yazmadan iptal edebilir (KB-SA-09).</summary>
    public async Task<IActionResult> OnPostIptalAsync(int id)
    {
        if (!await YukleAsync(id, izle: true))
            return NotFound();
        var hatalar = Siparis.IptalEt(null, saat.GetLocalNow().DateTime, Musteri.Eposta, musteriMi: true);
        if (hatalar.Count > 0)
        {
            foreach (var h in hatalar)
                ModelState.AddModelError(h.Alan, h.Mesaj);
            return Page();
        }
        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"{Siparis.No} numaralı sipariş iptal edildi.";
        return RedirectToPage(new { id });
    }

    private async Task<bool> YukleAsync(int id, bool izle = false)
    {
        var mid = User.MusteriId();
        var m = await db.Musteriler.AsNoTracking().SingleOrDefaultAsync(x => x.Id == mid);
        if (m is null)
            return false;
        var q = db.Siparisler.Include(s => s.Satirlar).ThenInclude(x => x.Tahsisler).ThenInclude(t => t.Parti)
            .Where(s => s.Id == id && s.MusteriId == mid);
        var s = izle ? await q.SingleOrDefaultAsync() : await q.AsNoTracking().SingleOrDefaultAsync();
        if (s is null)
            return false;
        Musteri = m;
        Siparis = s;
        return true;
    }
}
