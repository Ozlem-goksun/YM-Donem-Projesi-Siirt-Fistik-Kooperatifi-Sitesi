using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Web.Pages.Panel;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages;

/// <summary>
/// Müşteri kaydı (/kayit, KB-M-01, KB-M-02). Müşteri kendisi kaydolur ve oturumu açılır.
/// Firma "onay bekliyor" olarak kaydolur; yönetici onaylayana kadar perakende fiyatla alır.
/// </summary>
public class KayitModel(VeriTabani db, IPasswordHasher<Musteri> ozetleyici, TimeProvider saat) : PageModel
{
    [BindProperty] public KayitGirdisi Girdi { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    /// <summary>Ürünler sayfasındaki "Firma olarak kayıt olun" bağlantısı ?tur=Firma ile gelir; firma seçili açılır.</summary>
    public IActionResult OnGet(string? tur)
    {
        if (User.MusteriMi())
            return Redirect(GirisModel.MusteriDonusAdresi(Url, ReturnUrl));
        if (string.Equals(tur, nameof(MusteriTuru.Firma), StringComparison.OrdinalIgnoreCase))
            Girdi.Tur = MusteriTuru.Firma;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var eposta = Musteri.EpostaDuzenle(Girdi.Eposta);
        var kullanimda = eposta.Length > 0 && await db.Musteriler.AnyAsync(m => m.Eposta == eposta);
        var b = new MusteriBilgisi(Girdi.Tur, Girdi.AdSoyad, Girdi.Eposta, Girdi.Telefon, Girdi.Parola, Girdi.ParolaTekrar,
            Girdi.FirmaUnvani, Girdi.VergiNo, Girdi.VergiDairesi);
        // Musteri.Kaydet parolayı özetlerken nesne henüz yok; özetleyici kullanıcıya bakmaz.
        var s = Musteri.Kaydet(b, kullanimda, p => ozetleyici.HashPassword(null!, p), saat.GetLocalNow().DateTime);
        ModelState.Clear();
        if (!s.BasariliMi)
        {
            ModelState.HatalariEkle(s.Hatalar, nameof(Girdi));
            return Page();
        }
        db.Musteriler.Add(s.Deger!);
        await db.SaveChangesAsync();
        await Oturum.AcAsync(HttpContext, s.Deger!);
        TempData["Bilgi"] = s.Deger!.Tur == MusteriTuru.Firma
            ? "Hesabınız açıldı. Firma bilgileriniz yönetim onayına gönderildi; onaylanınca toptan fiyattan alabilirsiniz. O zamana kadar perakende fiyatla sipariş verebilirsiniz."
            : "Hesabınız açıldı. Sipariş verebilirsiniz.";
        return LocalRedirect(GirisModel.MusteriDonusAdresi(Url, ReturnUrl));
    }

    public class KayitGirdisi
    {
        [Display(Name = "Müşteri türü")] public MusteriTuru? Tur { get; set; }
        [Display(Name = "Ad soyad")] public string? AdSoyad { get; set; }
        [Display(Name = "E-posta")] public string? Eposta { get; set; }
        [Display(Name = "Telefon")] public string? Telefon { get; set; }
        [DataType(DataType.Password), Display(Name = "Parola")] public string? Parola { get; set; }
        [DataType(DataType.Password), Display(Name = "Parola (tekrar)")] public string? ParolaTekrar { get; set; }
        [Display(Name = "Firma unvanı")] public string? FirmaUnvani { get; set; }
        [Display(Name = "Vergi numarası")] public string? VergiNo { get; set; }
        [Display(Name = "Vergi dairesi")] public string? VergiDairesi { get; set; }
    }
}
