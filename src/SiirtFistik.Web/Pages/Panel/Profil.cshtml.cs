using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Personeller;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel;

/// <summary>
/// Oturum açan kişinin kendi profili (KK-035): hesap bilgileri, ad soyad düzenleme, parola değiştirme
/// ve kişinin kaydettiği son tartımlar. Herkes yalnızca kendi profilini görür; adreste kimlik yoktur.
/// </summary>
public class ProfilModel(VeriTabani db, IPasswordHasher<Veri.Personel> ozetleyici) : PageModel
{
    public const int SonTartimSayisi = 10;

    public Veri.Personel Hesap { get; private set; } = null!;
    public List<Teslimat> SonTartimlar { get; private set; } = [];
    public int ToplamTartim { get; private set; }

    [BindProperty] public string? AdSoyad { get; set; }
    [BindProperty] public ParolaGirdisi Parola { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        if (!await YukleAsync())
            return NotFound();
        AdSoyad = Hesap.AdSoyad;
        return Page();
    }

    public async Task<IActionResult> OnPostAdSoyadAsync()
    {
        if (!await YukleAsync())
            return NotFound();
        ModelState.Clear();

        var hatalar = PersonelKurallari.AdSoyadHatalari(AdSoyad);
        if (hatalar.Count > 0)
        {
            foreach (var h in hatalar)
                ModelState.AddModelError(nameof(AdSoyad), h.Mesaj);
            return Page();
        }

        Hesap.AdSoyad = AdSoyad!.Trim();
        await db.SaveChangesAsync();
        await Oturum.AcAsync(HttpContext, Hesap); // üstteki ad hemen güncellensin
        TempData["Bilgi"] = "Ad soyad güncellendi.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostParolaAsync()
    {
        if (!await YukleAsync())
            return NotFound();
        ModelState.Clear();
        AdSoyad = Hesap.AdSoyad;

        var dogru = ozetleyici.VerifyHashedPassword(Hesap, Hesap.ParolaOzeti, Parola.Mevcut ?? "") != PasswordVerificationResult.Failed;
        var hatalar = PersonelKurallari.ParolaDegisikligiHatalari(dogru, Parola.Mevcut, Parola.Yeni, Parola.YeniTekrar);
        if (hatalar.Count > 0)
        {
            ModelState.HatalariEkle(hatalar, nameof(Parola));
            return Page();
        }

        Hesap.ParolaOzeti = ozetleyici.HashPassword(Hesap, Parola.Yeni!);
        await db.SaveChangesAsync();
        TempData["Bilgi"] = "Parolanız değiştirildi. Bir sonraki girişte yeni parolayı kullanın.";
        return RedirectToPage();
    }

    private async Task<bool> YukleAsync()
    {
        var id = User.PersonelId();
        var hesap = await db.Personeller.SingleOrDefaultAsync(p => p.Id == id);
        if (hesap is null)
            return false;
        Hesap = hesap;

        var benim = db.Teslimatlar.Where(t => t.KaydedenPersonel == hesap.KullaniciAdi);
        ToplamTartim = await benim.CountAsync();
        SonTartimlar = await benim.Include(t => t.Uretici)
            .OrderByDescending(t => t.TartimZamani).ThenByDescending(t => t.Id)
            .Take(SonTartimSayisi).AsNoTracking().ToListAsync();
        return true;
    }

    public class ParolaGirdisi
    {
        public string? Mevcut { get; set; }
        public string? Yeni { get; set; }
        public string? YeniTekrar { get; set; }
    }
}
