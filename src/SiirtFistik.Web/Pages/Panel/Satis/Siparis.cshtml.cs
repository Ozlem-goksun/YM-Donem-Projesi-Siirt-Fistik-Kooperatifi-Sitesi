using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Web.Veri;
using SiparisKaydi = SiirtFistik.Cekirdek.Satis.Siparis;

namespace SiirtFistik.Web.Pages.Panel.Satis;

/// <summary>Siparişin ayrıntısı ve işlemleri (KB-SA-06…09): ödemeyi onayla, kargoya ver, teslime hazırla, teslim et, iptal et.</summary>
public class SiparisModel(VeriTabani db, TimeProvider saat, SatisAyarlari ayarlar) : PageModel
{
    public SiparisKaydi Siparis { get; private set; } = null!;
    public SatisAyarlari Ayarlar => ayarlar;

    [BindProperty] public string? TakipNo { get; set; }
    [BindProperty] public string? Gerekce { get; set; }

    public async Task<IActionResult> OnGetAsync(int id) => await YukleAsync(id) ? Page() : NotFound();

    public Task<IActionResult> OnPostOdemeAsync(int id) => IsleAsync(id, s =>
    {
        var r = s.OdemeyiOnayla(Simdi, User.KullaniciAdi());
        if (r.BasariliMi)
            db.StokHareketleri.AddRange(r.Deger!);
        return (r.Hatalar, "Ödeme onaylandı; ürün depodan çıktı. Sipariş hazırlanıyor.");
    });

    public Task<IActionResult> OnPostKargoAsync(int id) =>
        IsleAsync(id, s => (s.KargoyaVer(TakipNo, Simdi, User.KullaniciAdi()), "Sipariş kargoya verildi."));

    public Task<IActionResult> OnPostHazirAsync(int id) =>
        IsleAsync(id, s => (s.TeslimeHazirla(Simdi, User.KullaniciAdi()), "Sipariş teslime hazır; müşteri alım noktasından alabilir."));

    public Task<IActionResult> OnPostTeslimAsync(int id) =>
        IsleAsync(id, s => (s.TeslimEt(Simdi, User.KullaniciAdi()), "Sipariş teslim edildi olarak işaretlendi."));

    public Task<IActionResult> OnPostIptalAsync(int id) =>
        IsleAsync(id, s => (s.IptalEt(Gerekce, Simdi, User.KullaniciAdi(), musteriMi: false), "Sipariş iptal edildi; ayrılan miktar satışa döndü."));

    private DateTime Simdi => saat.GetLocalNow().DateTime;

    private async Task<IActionResult> IsleAsync(int id, Func<SiparisKaydi, (IReadOnlyList<Hata> Hatalar, string Bilgi)> islem)
    {
        if (!await YukleAsync(id, izle: true))
            return NotFound();
        var (hatalar, bilgi) = islem(Siparis);
        if (hatalar.Count > 0)
        {
            foreach (var h in hatalar)
                ModelState.AddModelError(h.Alan, h.Mesaj);
            return Page();
        }
        await db.SaveChangesAsync();
        TempData["Bilgi"] = bilgi;
        return RedirectToPage(new { id });
    }

    private async Task<bool> YukleAsync(int id, bool izle = false)
    {
        var q = db.Siparisler.Include(s => s.Musteri).Include(s => s.Satirlar).ThenInclude(x => x.Tahsisler).ThenInclude(t => t.Parti);
        var s = izle ? await q.SingleOrDefaultAsync(x => x.Id == id) : await q.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        if (s is null)
            return false;
        Siparis = s;
        return true;
    }
}
