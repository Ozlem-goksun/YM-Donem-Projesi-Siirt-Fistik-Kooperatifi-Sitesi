using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Odemeler;

/// <summary>
/// Ödeme listesi hazırlama (KB-O-01…05). Önce önizleme gösterilir (hiçbir şey kaydedilmez);
/// personel onaylayınca aynı hesap yeniden yapılıp liste kaydedilir.
/// </summary>
public class HazirlaModel(VeriTabani db, TimeProvider saat, KesintiAyarlari kesinti) : PageModel
{
    public HazirlamaSonucu Onizleme { get; private set; } = null!;
    public KesintiAyarlari Kesinti => kesinti;

    public async Task OnGetAsync() =>
        Onizleme = await HesaplaAsync(izle: false);

    public async Task<IActionResult> OnPostAsync()
    {
        var sonuc = await HesaplaAsync(izle: true);
        if (sonuc.Liste is null)
        {
            TempData["Hata"] = "Listeye alınacak teslimat yok; liste oluşturulmadı.";
            return RedirectToPage("Index");
        }
        db.OdemeListeleri.Add(sonuc.Liste);
        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"{sonuc.Liste.No} hazırlandı: {sonuc.Liste.Satirlar.Count} üretici, net {Bicim.Tl(sonuc.Liste.ToplamNet)}. Yönetici onayı bekliyor.";
        return RedirectToPage("Detay", new { id = sonuc.Liste.Id });
    }

    /// <summary>Önizlemede nesneler izlenmez, böylece hesap veritabanına yazılmaz.</summary>
    private async Task<HazirlamaSonucu> HesaplaAsync(bool izle)
    {
        IQueryable<Teslimat> teslimatlar = db.Teslimatlar.Include(t => t.Uretici);
        IQueryable<Avans> avanslar = db.Avanslar;
        if (!izle)
        {
            teslimatlar = teslimatlar.AsNoTracking();
            avanslar = avanslar.AsNoTracking();
        }
        var adaylar = await teslimatlar.Where(t => t.Durum == TeslimatDurumu.KaliteBelirlendi).ToListAsync();
        var acik = await avanslar.Where(a => a.Durum == AvansDurumu.Acik).ToListAsync();
        return OdemeListesi.Hazirla(adaylar, acik, await db.FiyatBulucuAsync(), kesinti, saat.GetLocalNow().DateTime, User.KullaniciAdi());
    }
}
