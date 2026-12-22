using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Personeller;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Personel;

/// <summary>Personel yönetimi. Yalnızca yönetici girebilir (Program.cs, KK-033).</summary>
public class IndexModel(VeriTabani db, IPasswordHasher<Veri.Personel> ozetleyici, TimeProvider saat) : PageModel
{
    [BindProperty] public PersonelGirdisi Girdi { get; set; } = new();
    public List<Veri.Personel> Liste { get; private set; } = [];

    public async Task OnGetAsync() => await YukleAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        var p = await Girdi.KaydetAsync(db, ozetleyici, saat.GetLocalNow().DateTime, ModelState, nameof(Girdi), Girdi.Rol);
        if (p is null)
        {
            await YukleAsync();
            return Page();
        }
        TempData["Bilgi"] = $"{p.AdSoyad} ({p.KullaniciAdi}) eklendi (rol: {Bicim.Rol(p.Rol)}).";
        return RedirectToPage();
    }

    /// <summary>Hesabı pasifleştirir ya da yeniden etkinleştirir. Hesap silinmez (KB-P-06).</summary>
    public async Task<IActionResult> OnPostDurumAsync(int id, bool etkin)
    {
        var p = await db.Personeller.FindAsync(id);
        if (p is null)
            return NotFound();

        if (!etkin)
        {
            var etkinYonetici = await db.Personeller.CountAsync(x => x.EtkinMi && x.Rol == PersonelRolu.Yonetici);
            var engel = PersonelKurallari.PasiflestirmeEngeli(User.PersonelId(), p.Id, p.Rol, etkinYonetici);
            if (engel is not null)
            {
                TempData["Hata"] = engel.Mesaj;
                return RedirectToPage();
            }
        }

        p.EtkinMi = etkin;
        await db.SaveChangesAsync();
        TempData["Bilgi"] = etkin
            ? $"{p.AdSoyad} ({p.KullaniciAdi}) yeniden etkinleştirildi."
            : $"{p.AdSoyad} ({p.KullaniciAdi}) pasifleştirildi; artık giriş yapamaz.";
        return RedirectToPage();
    }

    private async Task YukleAsync() =>
        Liste = await db.Personeller.OrderByDescending(p => p.EtkinMi).ThenBy(p => p.AdSoyad).ToListAsync();
}
