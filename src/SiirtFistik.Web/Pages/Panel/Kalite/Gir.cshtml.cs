using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Kalite;

/// <summary>
/// Bir teslimatın nem ve çıtlak ölçümünü girme (KB-K-01…08). Sınıfı ve ödemeye esas ağırlığı sistem hesaplar.
/// Kaydı giren personel eksper olarak saklanır. Kalite bir kez girilir; yanlışsa teslimat iptal edilip yeniden tartılır.
/// </summary>
public class GirModel(VeriTabani db, TimeProvider saat, KaliteAyarlari ayarlar) : PageModel
{
    public KaliteAyarlari Ayarlar => ayarlar;
    public Teslimat Teslimat { get; private set; } = null!;

    [BindProperty, Display(Name = "Nem (%)")] public decimal? NemYuzde { get; set; }
    [BindProperty, Display(Name = "Çıtlak oranı (%)")] public decimal? CitlakYuzde { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var t = await YukleAsync(id);
        if (t is null)
            return NotFound();
        if (t.Durum != TeslimatDurumu.Tartildi)
            return RedirectToPage("/Panel/Teslimatlar/Fis", new { id });
        Teslimat = t;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var t = await YukleAsync(id);
        if (t is null)
            return NotFound();
        Teslimat = t;

        var simdi = saat.GetLocalNow().DateTime;
        var eksper = User.KullaniciAdi();
        var s = t.KaliteBelirle(NemYuzde, t.UrunTuru == UrunTuru.Kuru ? CitlakYuzde : null, ayarlar, simdi, eksper);
        if (!s.BasariliMi)
        {
            foreach (var h in s.Hatalar)
                ModelState.AddModelError(h.Alan, h.Mesaj);
            return Page();
        }

        var sonuc = s.Deger!;
        if (sonuc.ReddedildiMi)
            TempData["Hata"] = $"{t.FisNo} reddedildi: nem {Bicim.Yuzde(NemYuzde!.Value)}, red sınırı {Bicim.Yuzde(ayarlar.RedNemYuzde)}. Teslimat iptal edildi, ürün üreticiye iade edilir.";
        else
        {
            db.StokHareketleri.Add(Depo.TeslimatGirisi(t, simdi, eksper));
            TempData["Bilgi"] = t.UrunTuru == UrunTuru.Kuru
                ? $"{t.FisNo}: sınıf {sonuc.Sinif}, ödemeye esas {Bicim.Kg(sonuc.OdemeyeEsasKg)}."
                : $"{t.FisNo}: ham fıstık, ödemeye esas {Bicim.Kg(sonuc.OdemeyeEsasKg)}.";
        }
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }

    private Task<Teslimat?> YukleAsync(int id) =>
        db.Teslimatlar.Include(t => t.Uretici).SingleOrDefaultAsync(t => t.Id == id);
}
