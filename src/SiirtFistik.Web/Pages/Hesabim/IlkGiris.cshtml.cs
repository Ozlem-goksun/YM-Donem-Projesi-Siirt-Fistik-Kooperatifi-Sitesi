using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Ureticiler;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Hesabim;

/// <summary>
/// İlk giriş (KB-UG-04): üretici, personelin verdiği bir kerelik giriş koduyla kendi parolasını belirler.
/// Parolasını unutan üretici de yeni kodla buradan parola belirler.
/// </summary>
public class IlkGirisModel(VeriTabani db, IPasswordHasher<Uretici> ozetleyici, TimeProvider saat) : PageModel
{
    [BindProperty] public IlkGirisGirdisi Girdi { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var tc = Girdi.TcKimlikNo.Trim();
        var u = await db.Ureticiler.SingleOrDefaultAsync(x => x.TcKimlikNo == tc);
        if (u is null)
        {
            ModelState.AddModelError("", UreticiGirisKurallari.KodHatasi);
            return Page();
        }

        var kod = UreticiGirisKurallari.KoduDuzenle(Girdi.GirisKodu);
        var kodDogru = u.GirisKoduOzeti is not null && kod.Length > 0
            && ozetleyici.VerifyHashedPassword(u, u.GirisKoduOzeti, kod) != PasswordVerificationResult.Failed;
        var hatalar = u.IlkParolayiBelirle(kodDogru, Girdi.Yeni, Girdi.YeniTekrar,
            yeni => ozetleyici.HashPassword(u, yeni), saat.GetLocalNow().DateTime);
        await db.SaveChangesAsync(); // Hatalı deneme sayacı da kaydedilir.
        if (hatalar.Count > 0)
        {
            ModelState.HatalariEkle(hatalar, nameof(Girdi));
            return Page();
        }

        await Oturum.AcAsync(HttpContext, u);
        TempData["Bilgi"] = "Parolanız belirlendi. Bundan sonra T.C. kimlik numaranız" + (u.OrtakMi ? ", ortak numaranız" : "") + " ve parolanızla giriş yapabilirsiniz.";
        return RedirectToPage("/Hesabim/Index");
    }

    public class IlkGirisGirdisi
    {
        [Required(ErrorMessage = "T.C. kimlik numaranızı girin."), Display(Name = "T.C. kimlik no")]
        public string TcKimlikNo { get; set; } = "";

        [Required(ErrorMessage = "Kooperatiften aldığınız giriş kodunu girin."), Display(Name = "Giriş kodu")]
        public string GirisKodu { get; set; } = "";

        [Display(Name = "Yeni parola"), DataType(DataType.Password)] public string? Yeni { get; set; }
        [Display(Name = "Yeni parola (tekrar)"), DataType(DataType.Password)] public string? YeniTekrar { get; set; }
    }
}
