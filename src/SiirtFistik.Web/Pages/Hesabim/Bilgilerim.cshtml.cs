using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Ureticiler;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Hesabim;

/// <summary>
/// Üreticinin bilgileri (KB-UG-07). Üretici yalnızca IBAN'ını (KB-UG-08) ve parolasını (KB-UG-09) değiştirebilir;
/// ikisi için de mevcut parolası gerekir. Diğer bilgileri kooperatif bürosu değiştirir.
/// </summary>
public class BilgilerimModel(VeriTabani db, IPasswordHasher<Uretici> ozetleyici, TimeProvider saat) : PageModel
{
    public Uretici Uretici { get; private set; } = null!;
    /// <summary>Onay bekleyen listedeki ödemeler listenin hazırlandığı andaki IBAN'a gider.</summary>
    public List<(OdemeSatiri Satir, OdemeListesi Liste)> BekleyenOdemeler { get; private set; } = [];

    [BindProperty] public IbanGirdisi IbanFormu { get; set; } = new();
    [BindProperty] public ParolaGirdisi ParolaFormu { get; set; } = new();

    public async Task<IActionResult> OnGetAsync() => await YukleAsync() ? Page() : NotFound();

    public async Task<IActionResult> OnPostIbanAsync()
    {
        if (!await YukleAsync())
            return NotFound();
        AlanlariTemizle(nameof(ParolaFormu));

        if (!ParolaDogru(IbanFormu.MevcutParola))
        {
            ModelState.AddModelError("IbanFormu.MevcutParola", "Mevcut parola hatalı.");
            return Page();
        }
        var hatalar = Uretici.IbaniKendisiDegistir(IbanFormu.YeniIban, saat.GetLocalNow().DateTime);
        if (hatalar.Count > 0)
        {
            foreach (var h in hatalar)
                ModelState.AddModelError("IbanFormu.YeniIban", h.Mesaj);
            return Page();
        }
        await db.SaveChangesAsync();
        TempData["Bilgi"] = BekleyenOdemeler.Count > 0
            ? "IBAN'ınız değiştirildi. Onay bekleyen ödemeniz, liste hazırlandığı için eski hesabınıza gönderilecek; sonraki ödemeler yeni hesaba yapılır."
            : "IBAN'ınız değiştirildi. Sonraki ödemeler bu hesaba yapılır.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostParolaAsync()
    {
        if (!await YukleAsync())
            return NotFound();
        AlanlariTemizle(nameof(IbanFormu));

        var p = ParolaFormu;
        var hatalar = Uretici.ParolaDegistir(ParolaDogru(p.Mevcut), p.Mevcut, p.Yeni, p.YeniTekrar,
            yeni => ozetleyici.HashPassword(Uretici, yeni));
        if (hatalar.Count > 0)
        {
            ModelState.HatalariEkle(hatalar, nameof(ParolaFormu));
            return Page();
        }
        await db.SaveChangesAsync();
        // Parola değişince oturum damgası yenilenir; bu oturum yeni damgayla sürer, diğer cihazlardaki oturumlar kapanır.
        await Oturum.AcAsync(HttpContext, Uretici);
        TempData["Bilgi"] = "Parolanız değiştirildi. Başka cihazlardaki oturumlarınız kapatıldı.";
        return RedirectToPage();
    }

    private bool ParolaDogru(string? parola) =>
        Uretici.ParolaOzeti is not null && !string.IsNullOrEmpty(parola)
        && ozetleyici.VerifyHashedPassword(Uretici, Uretici.ParolaOzeti, parola) != PasswordVerificationResult.Failed;

    private void AlanlariTemizle(string onek)
    {
        foreach (var k in ModelState.Keys.Where(k => k.StartsWith(onek + ".")).ToList())
            ModelState.Remove(k);
    }

    private async Task<bool> YukleAsync()
    {
        var id = User.UreticiId();
        var u = await db.Ureticiler.FindAsync(id);
        if (u is null)
            return false;
        Uretici = u;
        BekleyenOdemeler = (await db.OdemeSatirlari.AsNoTracking().Where(s => s.UreticiId == id)
                .Join(db.OdemeListeleri.AsNoTracking(), s => s.OdemeListesiId, l => l.Id, (s, l) => new { s, l })
                .Where(x => x.l.Durum == OdemeListesiDurumu.Hazirlandi).ToListAsync())
            .Select(x => (x.s, x.l)).ToList();
        return true;
    }

    public class IbanGirdisi
    {
        [Display(Name = "Yeni IBAN")] public string? YeniIban { get; set; }
        [Display(Name = "Mevcut parolanız"), DataType(DataType.Password)] public string? MevcutParola { get; set; }
    }

    public class ParolaGirdisi
    {
        [Display(Name = "Mevcut parola"), DataType(DataType.Password)] public string? Mevcut { get; set; }
        [Display(Name = "Yeni parola"), DataType(DataType.Password)] public string? Yeni { get; set; }
        [Display(Name = "Yeni parola (tekrar)"), DataType(DataType.Password)] public string? YeniTekrar { get; set; }
    }
}
