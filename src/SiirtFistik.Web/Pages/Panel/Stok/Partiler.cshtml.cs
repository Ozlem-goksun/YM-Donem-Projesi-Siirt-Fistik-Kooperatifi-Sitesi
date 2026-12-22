using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Stok;

/// <summary>
/// Satış partileri (KB-PT-01…03). Personel, aynı kalemin stok girişlerini (teslimat fişleri, işleme kayıtları) seçerek parti oluşturur.
/// Sitede yalnızca partiye alınmış fıstık satılır.
/// </summary>
public class PartilerModel(VeriTabani db, TimeProvider saat) : PageModel
{
    /// <summary>Seçili kalem: StokKalemi.Hepsi içindeki sıra.</summary>
    [BindProperty(SupportsGet = true)] public int? Kalem { get; set; }
    [BindProperty] public List<int> Secilenler { get; set; } = [];

    public SatisStoku Stok { get; private set; } = null!;
    public IReadOnlyList<StokHareketi> Adaylar { get; private set; } = [];
    /// <summary>Seçili kalemin partiye alınmamış depo stoğu (KB-PT-02).</summary>
    public decimal Kullanilabilir { get; private set; }
    /// <summary>Sayfa ilk açıldığında seçili girişler: en eskisinden başlayarak kullanılabilir stoğu aşmayanlar.</summary>
    public HashSet<int> VarsayilanSecim { get; private set; } = [];
    public StokKalemi? SeciliKalem => Kalem is int i && i >= 0 && i < StokKalemi.Hepsi.Count ? StokKalemi.Hepsi[i] : null;

    public async Task OnGetAsync() => await HazirlaAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        var hareketler = await db.StokHareketleri.ToListAsync();
        var stok = await db.SatisStokuAsync();
        var kullanilabilir = SeciliKalem is { } k ? stok.KullanilabilirDepo.GetValueOrDefault(k) : 0m;
        var s = Parti.Olustur(SeciliKalem, Secilenler, hareketler, kullanilabilir, saat.GetLocalNow().DateTime, User.KullaniciAdi());
        if (!s.BasariliMi)
        {
            foreach (var h in s.Hatalar)
                ModelState.AddModelError("", h.Mesaj);
            await HazirlaAsync();
            return Page();
        }
        db.Partiler.Add(s.Deger!);
        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"Parti {s.Deger!.No} oluşturuldu: {Bicim.Kg(s.Deger.Kg)} {s.Deger.Kalem.Ad}. Sitede satışa açıldı.";
        return RedirectToPage("/Panel/Stok/Parti", new { id = s.Deger.Id });
    }

    private async Task HazirlaAsync()
    {
        Stok = await db.SatisStokuAsync();
        if (SeciliKalem is { } k)
        {
            Adaylar = Parti.Adaylar(k, await db.StokHareketleri.AsNoTracking().ToListAsync());
            Kullanilabilir = Stok.KullanilabilirDepo.GetValueOrDefault(k);
            var toplam = 0m;
            foreach (var h in Adaylar)
            {
                if (toplam + h.Kg > Kullanilabilir) break;
                toplam += h.Kg;
                VarsayilanSecim.Add(h.Id);
            }
        }
    }
}
