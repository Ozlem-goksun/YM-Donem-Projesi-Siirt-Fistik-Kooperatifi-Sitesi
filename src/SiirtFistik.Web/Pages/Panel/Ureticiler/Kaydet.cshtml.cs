using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Ureticiler;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Ureticiler;

/// <summary>
/// Yeni üretici ekleme ve var olanı düzenleme (id verilirse).
/// Ortaklık burada değişmez; yönetici üretici sayfasından ortaklığa kabul eder (KK-037, KB-U-04).
/// </summary>
public class KaydetModel(VeriTabani db, TimeProvider saat) : PageModel
{
    [BindProperty(SupportsGet = true)] public int? Id { get; set; }
    [BindProperty] public UreticiGirdisi Girdi { get; set; } = new();

    public bool YeniMi => Id is null;
    /// <summary>Düzenlemede salt okunur gösterilir.</summary>
    public string OrtaklikBilgisi { get; private set; } = "";

    public async Task<IActionResult> OnGetAsync()
    {
        if (YeniMi)
            return Page();

        var u = await db.Ureticiler.FindAsync(Id);
        if (u is null)
            return NotFound();

        OrtaklikBilgisiniYaz(u);
        Girdi = new UreticiGirdisi
        {
            TcKimlikNo = u.TcKimlikNo, AdSoyad = u.AdSoyad, Telefon = u.Telefon, Koy = u.Koy,
            Iban = u.Iban is null ? null : SiirtFistik.Cekirdek.Ureticiler.Iban.Bicimle(u.Iban),
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var bilgi = new UreticiBilgisi(Girdi.TcKimlikNo, Girdi.AdSoyad, Girdi.Telefon, Girdi.Koy, Girdi.Iban);

        Uretici uretici;
        IReadOnlyList<Hata> hatalar;
        if (YeniMi)
        {
            var sonuc = Uretici.Olustur(bilgi, saat.GetLocalNow().DateTime);
            hatalar = sonuc.Hatalar;
            uretici = sonuc.Deger!;
        }
        else
        {
            var mevcut = await db.Ureticiler.FindAsync(Id);
            if (mevcut is null)
                return NotFound();
            uretici = mevcut;
            OrtaklikBilgisiniYaz(uretici);
            hatalar = uretici.Guncelle(bilgi, saat.GetLocalNow().DateTime, User.KullaniciAdi());
        }

        if (hatalar.Count == 0 && await db.Ureticiler.AnyAsync(x => x.TcKimlikNo == uretici.TcKimlikNo && x.Id != uretici.Id))
            hatalar = [new(nameof(UreticiBilgisi.TcKimlikNo), "Bu T.C. kimlik numarasıyla kayıtlı bir üretici zaten var.")]; // KB-U-02

        if (hatalar.Count > 0)
        {
            ModelState.HatalariEkle(hatalar, nameof(Girdi));
            return Page();
        }

        if (YeniMi)
            db.Ureticiler.Add(uretici);
        await db.SaveChangesAsync();

        TempData["Bilgi"] = YeniMi ? $"{uretici.AdSoyad} kaydedildi." : $"{uretici.AdSoyad} güncellendi.";
        return RedirectToPage("Detay", new { id = uretici.Id });
    }

    private void OrtaklikBilgisiniYaz(Uretici u) =>
        OrtaklikBilgisi = u.OrtakMi ? $"ortak, no {u.OrtakNo}" : u.EskiOrtakNo is { } e ? $"ortak değil (eski ortak, no {e})" : "ortak değil";

    public class UreticiGirdisi
    {
        [Display(Name = "T.C. kimlik no")] public string? TcKimlikNo { get; set; }
        [Display(Name = "Ad soyad")] public string? AdSoyad { get; set; }
        [Display(Name = "Telefon")] public string? Telefon { get; set; }
        [Display(Name = "Köy / mahalle")] public string? Koy { get; set; }
        [Display(Name = "IBAN")] public string? Iban { get; set; }
    }
}
