using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Personeller;
using SiirtFistik.Web.Pages.Panel.Personel;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel;

/// <summary>
/// Hiç personel yokken ilk hesabı oluşturur. Bir hesap oluştuktan sonra bu sayfa kapanır.
/// Böylece sisteme gömülü varsayılan bir parola olmaz. İlk hesap yöneticidir (KK-033).
/// </summary>
public class KurulumModel(VeriTabani db, IPasswordHasher<Veri.Personel> ozetleyici, TimeProvider saat) : PageModel
{
    [BindProperty] public PersonelGirdisi Girdi { get; set; } = new();

    public async Task<IActionResult> OnGetAsync() =>
        await db.Personeller.AnyAsync() ? RedirectToPage("/Panel/Giris") : Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (await db.Personeller.AnyAsync())
            return RedirectToPage("/Panel/Giris");

        var p = await Girdi.KaydetAsync(db, ozetleyici, saat.GetLocalNow().DateTime, ModelState, nameof(Girdi), PersonelRolu.Yonetici);
        if (p is null)
            return Page();

        await Oturum.AcAsync(HttpContext, p);
        TempData["Bilgi"] = "İlk hesap yönetici olarak oluşturuldu.";
        return RedirectToPage("/Panel/Index");
    }
}
