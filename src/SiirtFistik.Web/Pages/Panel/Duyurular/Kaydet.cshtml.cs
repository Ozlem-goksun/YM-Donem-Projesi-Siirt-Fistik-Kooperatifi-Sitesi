using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SiirtFistik.Cekirdek.Duyurular;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Duyurular;

/// <summary>Yeni duyuru yazma ve var olanı düzenleme (id verilirse). Yeni duyuru hemen yayımlanır.</summary>
public class KaydetModel(VeriTabani db, TimeProvider saat) : PageModel
{
    [BindProperty(SupportsGet = true)] public int? Id { get; set; }
    [BindProperty] public DuyuruGirdisi Girdi { get; set; } = new();

    public bool YeniMi => Id is null;

    public async Task<IActionResult> OnGetAsync()
    {
        if (YeniMi)
            return Page();

        var d = await db.Duyurular.FindAsync(Id);
        if (d is null)
            return NotFound();

        Girdi = new DuyuruGirdisi { Baslik = d.Baslik, Metin = d.Metin };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var bilgi = new DuyuruBilgisi(Girdi.Baslik, Girdi.Metin);
        IReadOnlyList<Hata> hatalar;
        Duyuru? duyuru;

        if (YeniMi)
        {
            var sonuc = Duyuru.Olustur(bilgi, saat.GetLocalNow().DateTime, User.KullaniciAdi());
            hatalar = sonuc.Hatalar;
            duyuru = sonuc.Deger;
            if (duyuru is not null)
                db.Duyurular.Add(duyuru);
        }
        else
        {
            duyuru = await db.Duyurular.FindAsync(Id);
            if (duyuru is null)
                return NotFound();
            hatalar = duyuru.Guncelle(bilgi);
        }

        if (hatalar.Count > 0)
        {
            ModelState.HatalariEkle(hatalar, nameof(Girdi));
            return Page();
        }

        await db.SaveChangesAsync();
        TempData["Bilgi"] = YeniMi ? "Duyuru yayımlandı." : "Duyuru güncellendi.";
        return RedirectToPage("Index");
    }

    public class DuyuruGirdisi
    {
        [Display(Name = "Başlık")] public string? Baslik { get; set; }
        [Display(Name = "Metin")] public string? Metin { get; set; }
    }
}
