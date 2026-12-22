using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Personeller;
using SiirtFistik.Cekirdek.Ureticiler;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel;

/// <summary>Giriş sayfasının sekmeleri (KB-UG-01).</summary>
public enum GirisSekmesi
{
    Uretici = 0,
    Personel = 1,
    Yonetici = 2,
    /// <summary>Siteden alışveriş yapan müşteri (KK-040).</summary>
    Musteri = 3,
}

/// <summary>
/// Ortak giriş sayfası (/giris ve /panel/giris). Ana görünümde müşteri ve üretici sekmeleri; "Personel girişi"
/// bağlantısının arkasında personel ve yönetici sekmeleri (KK-034, KK-037, KK-040).
/// Personel hesabı yalnızca kendi rolünün sekmesinden girebilir (KB-P-07). Üretici T.C. kimlik no ve parolayla,
/// ortaksa ortak numarasıyla da girer (KB-UG-02).
/// </summary>
public class GirisModel(VeriTabani db, IPasswordHasher<Veri.Personel> ozetleyici,
    IPasswordHasher<Uretici> ureticiOzetleyici, IPasswordHasher<SiirtFistik.Cekirdek.Satis.Musteri> musteriOzetleyici,
    TimeProvider saat, IWebHostEnvironment ortam) : PageModel
{
    /// <summary>Bilgi girmeden örnek hesapla giriş düğmeleri yalnızca geliştirme ortamında (KK-047).</summary>
    public bool OrnekGirisAcik => ortam.IsDevelopment();
    public string? OrnekUreticiAdi { get; private set; }

    [BindProperty] public MusteriGirdisi Musteri { get; set; } = new();
    [BindProperty] public GirisGirdisi Girdi { get; set; } = new();
    [BindProperty] public UreticiGirdisi Uretici { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    /// <summary>
    /// Seçili sekme: adresteki ?rol=Musteri|Uretici|Personel|Yonetici. Yoksa dönülecek adrese göre:
    /// panel → personel, Hesabım → üretici, diğerleri → müşteri.
    /// </summary>
    [BindProperty(SupportsGet = true, Name = "rol")] public string? RolGirdisi { get; set; }

    public GirisSekmesi Sekme =>
        Enum.TryParse<GirisSekmesi>(RolGirdisi, ignoreCase: true, out var r) && Enum.IsDefined(r) ? r
        : ReturnUrl?.StartsWith("/panel", StringComparison.OrdinalIgnoreCase) == true ? GirisSekmesi.Personel
        : ReturnUrl?.StartsWith("/hesabim", StringComparison.OrdinalIgnoreCase) == true ? GirisSekmesi.Uretici
        : GirisSekmesi.Musteri;

    /// <summary>Personel ve yönetici sekmeleri ayrı görünümde; müşteri ve üretici ana görünümde (KK-040).</summary>
    public bool PersonelGorunumu => Sekme is GirisSekmesi.Personel or GirisSekmesi.Yonetici;

    public async Task<IActionResult> OnGetAsync()
    {
        if (User.UreticiMi())
            return RedirectToPage("/Hesabim/Index");
        if (User.MusteriMi())
            return RedirectToPage("/Siparislerim/Index");
        if (PersonelGorunumu && !await db.Personeller.AnyAsync())
            return RedirectToPage("/Panel/Kurulum");
        if (OrnekGirisAcik && Sekme == GirisSekmesi.Uretici)
            OrnekUreticiAdi = (await OrnekHesaplar.UreticiSecAsync(db))?.AdSoyad;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Sekme == GirisSekmesi.Uretici)
            return await UreticiGirisiAsync();
        if (Sekme == GirisSekmesi.Musteri)
            return await MusteriGirisiAsync();

        // Sayfada iki form var; yalnızca gönderilen sekmenin formu doğrulanır (gönderilmeyen form öneksiz bağlanmaya çalışır).
        ModelState.Clear();
        if (!TryValidateModel(Girdi, nameof(Girdi)))
            return Page();

        var ad = Girdi.KullaniciAdi.Trim().ToLowerInvariant();
        var p = await db.Personeller.SingleOrDefaultAsync(x => x.KullaniciAdi == ad);
        if (p is null || ozetleyici.VerifyHashedPassword(p, p.ParolaOzeti, Girdi.Parola) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Kullanıcı adı veya parola hatalı.");
            return Page();
        }
        if (!p.EtkinMi)
        {
            ModelState.AddModelError("", "Bu hesap pasifleştirilmiş. Yöneticinize başvurun.");
            return Page();
        }
        var secilen = Sekme == GirisSekmesi.Yonetici ? PersonelRolu.Yonetici : PersonelRolu.Personel;
        if (!PersonelKurallari.GirisSekmesiUygunMu(p.Rol, secilen))
        {
            ModelState.AddModelError("", p.Rol == PersonelRolu.Yonetici
                ? "Bu bir yönetici hesabı. \"Yönetici\" sekmesinden girin."
                : "Bu bir personel hesabı. \"Personel\" sekmesinden girin.");
            return Page();
        }

        await Oturum.AcAsync(HttpContext, p);
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) && ReturnUrl!.StartsWith("/panel", StringComparison.OrdinalIgnoreCase) ? ReturnUrl : "/Panel");
    }

    /// <summary>Örnek üreticiyle bilgi girmeden giriş (KK-047). Yayında 404.</summary>
    public async Task<IActionResult> OnPostOrnekUreticiAsync()
    {
        if (!OrnekGirisAcik)
            return NotFound();
        var u = await OrnekHesaplar.UreticiAsync(db, ureticiOzetleyici, saat.GetLocalNow().DateTime);
        if (u is null)
        {
            ModelState.AddModelError("", "Örnek üretici bulunamadı: veritabanında üretici yok.");
            return Page();
        }
        await Oturum.AcAsync(HttpContext, u);
        return LocalRedirect("/hesabim");
    }

    /// <summary>Örnek müşteriyle (bireysel ya da onaylı firma) bilgi girmeden giriş (KK-047). Yayında 404.</summary>
    public async Task<IActionResult> OnPostOrnekMusteriAsync(bool firma)
    {
        if (!OrnekGirisAcik)
            return NotFound();
        var m = await OrnekHesaplar.MusteriAsync(db, musteriOzetleyici, firma, saat.GetLocalNow().DateTime);
        if (m is null)
        {
            ModelState.AddModelError("", "Örnek müşteri hesabı açılamadı.");
            return Page();
        }
        await Oturum.AcAsync(HttpContext, m);
        return LocalRedirect(MusteriDonusAdresi(Url, ReturnUrl));
    }

    private async Task<IActionResult> UreticiGirisiAsync()
    {
        ModelState.Clear();
        TryValidateModel(Uretici, nameof(Uretici));
        if (Uretici.OrtakMi is null)
            ModelState.AddModelError("Uretici.OrtakMi", "Ortak olup olmadığınızı seçin.");
        else if (Uretici.OrtakMi == true && string.IsNullOrWhiteSpace(Uretici.OrtakNo))
            ModelState.AddModelError("Uretici.OrtakNo", "Ortak numaranızı girin.");
        if (!ModelState.IsValid)
            return Page();

        var tc = Uretici.TcKimlikNo.Trim();
        var u = await db.Ureticiler.SingleOrDefaultAsync(x => x.TcKimlikNo == tc);
        if (u is null)
        {
            // Kayıtlı olmayan numarada da aynı mesaj: kimin üretici olduğu anlaşılmaz (KB-UG-02).
            ModelState.AddModelError("", UreticiGirisKurallari.GirisHatasi);
            return Page();
        }

        var parolaDogru = u.ParolaOzeti is not null
            && ureticiOzetleyici.VerifyHashedPassword(u, u.ParolaOzeti, Uretici.Parola) != PasswordVerificationResult.Failed;
        var hata = u.GirisDene(Uretici.OrtakMi!.Value, Uretici.OrtakNo, parolaDogru, saat.GetLocalNow().DateTime);
        await db.SaveChangesAsync(); // Hatalı deneme sayacı ve son giriş zamanı.
        if (hata is not null)
        {
            ModelState.AddModelError("", hata.Mesaj);
            return Page();
        }

        await Oturum.AcAsync(HttpContext, u);
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) && ReturnUrl!.StartsWith("/hesabim", StringComparison.OrdinalIgnoreCase) ? ReturnUrl : "/hesabim");
    }

    public class GirisGirdisi
    {
        [Required(ErrorMessage = "Kullanıcı adı girilmelidir."), Display(Name = "Kullanıcı adı")]
        public string KullaniciAdi { get; set; } = "";

        [Required(ErrorMessage = "Parola girilmelidir."), DataType(DataType.Password), Display(Name = "Parola")]
        public string Parola { get; set; } = "";
    }

    /// <summary>Müşteri e-posta ve parolayla girer (KB-M-04). Hata mesajı hangi bilginin yanlış olduğunu söylemez.</summary>
    private async Task<IActionResult> MusteriGirisiAsync()
    {
        ModelState.Clear();
        if (!TryValidateModel(Musteri, nameof(Musteri)))
            return Page();

        var eposta = SiirtFistik.Cekirdek.Satis.Musteri.EpostaDuzenle(Musteri.Eposta);
        var m = await db.Musteriler.SingleOrDefaultAsync(x => x.Eposta == eposta);
        if (m is null)
        {
            ModelState.AddModelError("", SiirtFistik.Cekirdek.Satis.Musteri.GirisHatasi);
            return Page();
        }
        var dogru = musteriOzetleyici.VerifyHashedPassword(m, m.ParolaOzeti, Musteri.Parola) != PasswordVerificationResult.Failed;
        var hata = m.GirisDene(dogru, saat.GetLocalNow().DateTime);
        await db.SaveChangesAsync();
        if (hata is not null)
        {
            ModelState.AddModelError("", hata.Mesaj);
            return Page();
        }

        await Oturum.AcAsync(HttpContext, m);
        return LocalRedirect(MusteriDonusAdresi(Url, ReturnUrl));
    }

    /// <summary>Müşteri girişinden sonra dönülecek yer: siparişlerim ya da sipariş verme sayfası.</summary>
    internal static string MusteriDonusAdresi(IUrlHelper url, string? donus) =>
        url.IsLocalUrl(donus) && donus!.StartsWith("/siparislerim", StringComparison.OrdinalIgnoreCase) ? donus : "/siparislerim";

    public class MusteriGirdisi
    {
        [Required(ErrorMessage = "E-posta adresinizi girin."), Display(Name = "E-posta")]
        public string Eposta { get; set; } = "";

        [Required(ErrorMessage = "Parolanızı girin."), DataType(DataType.Password), Display(Name = "Parola")]
        public string Parola { get; set; } = "";
    }

    public class UreticiGirdisi
    {
        [Display(Name = "Ortaklık")] public bool? OrtakMi { get; set; }

        [Required(ErrorMessage = "T.C. kimlik numaranızı girin."), Display(Name = "T.C. kimlik no")]
        public string TcKimlikNo { get; set; } = "";

        [Display(Name = "Ortak no")] public string? OrtakNo { get; set; }

        [Required(ErrorMessage = "Parolanızı girin."), DataType(DataType.Password), Display(Name = "Parola")]
        public string Parola { get; set; } = "";
    }
}
