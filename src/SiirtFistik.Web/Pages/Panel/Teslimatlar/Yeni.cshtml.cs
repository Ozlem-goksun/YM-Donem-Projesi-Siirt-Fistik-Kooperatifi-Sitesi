using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Teslimatlar;

/// <summary>Kantarda yeni tartım (teslimat) kaydı.</summary>
public class YeniModel(VeriTabani db, TimeProvider saat) : PageModel
{
    [BindProperty] public TartimGirdisi Girdi { get; set; } = new();
    public List<SelectListItem> Ureticiler { get; private set; } = [];

    public async Task OnGetAsync(int? ureticiId)
    {
        var simdi = Simdi();
        Girdi = new TartimGirdisi
        {
            UreticiId = ureticiId,
            TartimZamani = simdi,
            SiraNo = await BugunkuTeslimatSayisiAsync(simdi) + 1, // Öneri; personel değiştirebilir (KK-011).
        };
        await ListeYukleAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!Kilogram.Ayristir(Girdi.BrutKg, out var brut))
            ModelState.AddModelError("Girdi.BrutKg", "Brüt ağırlık geçerli bir sayı olmalıdır (ör. 1250,5).");
        if (!Kilogram.Ayristir(Girdi.DaraKg, out var dara))
            ModelState.AddModelError("Girdi.DaraKg", "Dara geçerli bir sayı olmalıdır (ör. 12,5).");

        var uretici = Girdi.UreticiId is int id ? await db.Ureticiler.FindAsync(id) : null;
        if (uretici is null)
            ModelState.AddModelError("Girdi.UreticiId", "Üretici seçilmelidir.");

        if (ModelState.IsValid)
        {
            var bilgi = new TeslimatBilgisi(Girdi.TartimZamani, Girdi.SiraNo, brut, dara, Girdi.Not, Girdi.UrunTuru);
            var sonuc = Teslimat.Olustur(uretici!, bilgi, Simdi(), User.KullaniciAdi());
            if (sonuc.BasariliMi)
            {
                db.Teslimatlar.Add(sonuc.Deger!);
                await db.SaveChangesAsync();
                TempData["Bilgi"] = $"Teslimat kaydedildi: {sonuc.Deger!.FisNo} · {Bicim.Tur(sonuc.Deger.UrunTuru)} · net {Bicim.Kg(sonuc.Deger.NetKg)}";
                return RedirectToPage("Fis", new { id = sonuc.Deger.Id });
            }
            ModelState.HatalariEkle(sonuc.Hatalar, nameof(Girdi));
        }

        await ListeYukleAsync();
        return Page();
    }

    private DateTime Simdi()
    {
        var z = saat.GetLocalNow().DateTime;
        return z.AddTicks(-(z.Ticks % TimeSpan.TicksPerMinute)); // Dakikaya yuvarla; form da dakika hassasiyetinde.
    }

    private async Task<int> BugunkuTeslimatSayisiAsync(DateTime simdi)
    {
        var bugun = simdi.Date;
        var yarin = bugun.AddDays(1);
        return await db.Teslimatlar.CountAsync(t => t.TartimZamani >= bugun && t.TartimZamani < yarin);
    }

    private async Task ListeYukleAsync()
    {
        var liste = await db.Ureticiler.AsNoTracking().OrderBy(u => u.AdSoyad).ToListAsync();
        Ureticiler = liste.Select(u => new SelectListItem(
            $"{u.AdSoyad} · {u.TcKimlikNo}{(u.OrtakMi ? " · ortak " + u.OrtakNo : "")}",
            u.Id.ToString())).ToList();
    }

    public class TartimGirdisi
    {
        [Display(Name = "Üretici")] public int? UreticiId { get; set; }
        [Display(Name = "Tartım zamanı")] public DateTime? TartimZamani { get; set; }
        [Display(Name = "Sıra no (bilgi amaçlı)")] public int? SiraNo { get; set; }

        // Önceden seçili gelmez: personel her tartımda bilinçli seçer (KK-029).
        [Display(Name = "Ürün türü")] public UrunTuru? UrunTuru { get; set; }

        // Ağırlıklar metin olarak alınır: virgüllü ondalık kültüre bağlı yanlış okunmasın diye
        // ayrıştırma çekirdekteki Kilogram.Ayristir ile yapılır.
        [Display(Name = "Brüt (kg)")] public string? BrutKg { get; set; }
        [Display(Name = "Dara (kg)")] public string? DaraKg { get; set; }
        [Display(Name = "Not")] public string? Not { get; set; }
    }
}
