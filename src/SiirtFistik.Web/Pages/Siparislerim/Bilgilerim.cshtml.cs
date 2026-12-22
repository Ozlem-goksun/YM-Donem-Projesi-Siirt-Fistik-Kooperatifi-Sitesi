using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Siparislerim;

/// <summary>Müşterinin kayıtlı bilgileri ve parola değişikliği (KB-M-06).</summary>
public class BilgilerimModel(VeriTabani db, IPasswordHasher<Musteri> ozetleyici) : PageModel
{
    public Musteri Musteri { get; private set; } = null!;

    [BindProperty] public ParolaGirdisi ParolaFormu { get; set; } = new();

    public async Task<IActionResult> OnGetAsync() => await YukleAsync() ? Page() : NotFound();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await YukleAsync())
            return NotFound();
        var p = ParolaFormu;
        var dogru = !string.IsNullOrEmpty(p.Mevcut)
            && ozetleyici.VerifyHashedPassword(Musteri, Musteri.ParolaOzeti, p.Mevcut) != PasswordVerificationResult.Failed;
        var hatalar = Musteri.ParolaDegistir(dogru, p.Mevcut, p.Yeni, p.YeniTekrar, yeni => ozetleyici.HashPassword(Musteri, yeni));
        if (hatalar.Count > 0)
        {
            ModelState.HatalariEkle(hatalar, nameof(ParolaFormu));
            return Page();
        }
        await db.SaveChangesAsync();
        await Oturum.AcAsync(HttpContext, Musteri);
        TempData["Bilgi"] = "Parolanız değiştirildi. Başka cihazlardaki oturumlarınız kapatıldı.";
        return RedirectToPage();
    }

    private async Task<bool> YukleAsync()
    {
        var m = await db.Musteriler.FindAsync(User.MusteriId());
        if (m is null)
            return false;
        Musteri = m;
        return true;
    }

    public class ParolaGirdisi
    {
        [Display(Name = "Mevcut parola"), DataType(DataType.Password)] public string? Mevcut { get; set; }
        [Display(Name = "Yeni parola"), DataType(DataType.Password)] public string? Yeni { get; set; }
        [Display(Name = "Yeni parola (tekrar)"), DataType(DataType.Password)] public string? YeniTekrar { get; set; }
    }
}
