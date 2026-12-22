using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Personeller;
using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Web.Veri;

/// <summary>
/// Oturumlar. Personel (personel, yönetici) ve üretici aynı çerez düzeniyle girer; rol ayırır (KK-033, KK-037).
/// Panel yalnızca personele, Hesabım yalnızca üreticiye açıktır.
/// </summary>
public static class Oturum
{
    /// <summary>Yalnızca yöneticinin girebildiği sayfalar için yetki politikası (KK-033).</summary>
    public const string YoneticiPolitikasi = "Yonetici";
    /// <summary>Panel: personel ve yönetici (KB-UG-06).</summary>
    public const string PersonelPolitikasi = "Personel";
    /// <summary>Hesabım: yalnızca üretici (KB-UG-06).</summary>
    public const string UreticiPolitikasi = "Uretici";
    /// <summary>Müşteri sayfaları (/siparislerim): yalnızca müşteri (KK-040).</summary>
    public const string MusteriPolitikasi = "Musteri";

    public const string UreticiRolu = "Uretici";
    public const string MusteriRolu = "Musteri";
    private const string DamgaTalebi = "oturum-damgasi";

    public static Task AcAsync(HttpContext http, Personel p)
    {
        var kimlik = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, p.Id.ToString()),
            new Claim(ClaimTypes.Name, p.KullaniciAdi),
            new Claim(ClaimTypes.GivenName, p.AdSoyad),
            new Claim(ClaimTypes.Role, p.Rol.ToString()),
        ], CookieAuthenticationDefaults.AuthenticationScheme);

        return http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(kimlik));
    }

    /// <summary>Üretici oturumu. Oturum damgası değişince (yeni giriş kodu, parola değişikliği) oturum kapanır (KB-UG-03).</summary>
    public static Task AcAsync(HttpContext http, Uretici u)
    {
        var kimlik = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Name, u.AdSoyad),
            new Claim(ClaimTypes.GivenName, u.AdSoyad),
            new Claim(ClaimTypes.Role, UreticiRolu),
            new Claim(DamgaTalebi, u.OturumDamgasi),
        ], CookieAuthenticationDefaults.AuthenticationScheme);

        return http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(kimlik));
    }

    /// <summary>
    /// Her istekte hesabın hâlâ geçerli olduğunu denetler.
    /// Pasifleştirilen personelin açık oturumu bir sonraki istekte kapanır (KB-P-06);
    /// üreticide parola sıfırlanınca ya da değişince eski oturumlar kapanır (KB-UG-03).
    /// </summary>
    public static async Task DogrulaAsync(CookieValidatePrincipalContext ctx)
    {
        var id = ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        var rol = ctx.Principal?.FindFirstValue(ClaimTypes.Role);
        var db = ctx.HttpContext.RequestServices.GetRequiredService<VeriTabani>();
        bool gecerli;
        if (rol == MusteriRolu)
        {
            var damga = ctx.Principal?.FindFirstValue(DamgaTalebi);
            gecerli = int.TryParse(id, out var mid)
                && await db.Musteriler.AnyAsync(m => m.Id == mid && m.OturumDamgasi == damga);
        }
        else if (rol == UreticiRolu)
        {
            var damga = ctx.Principal?.FindFirstValue(DamgaTalebi);
            gecerli = int.TryParse(id, out var uid)
                && await db.Ureticiler.AnyAsync(u => u.Id == uid && u.ParolaOzeti != null && u.OturumDamgasi == damga);
        }
        else
        {
            gecerli = int.TryParse(id, out var pid)
                && Enum.TryParse<PersonelRolu>(rol, out var r)
                && await db.Personeller.AnyAsync(p => p.Id == pid && p.EtkinMi && p.Rol == r);
        }
        if (!gecerli)
        {
            ctx.RejectPrincipal();
            await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }

    /// <summary>Kayıtlarda "kaydeden personel" olarak saklanan kullanıcı adı.</summary>
    public static string KullaniciAdi(this ClaimsPrincipal u) =>
        u.Identity?.Name ?? throw new InvalidOperationException("Oturum açılmamış.");

    public static string AdSoyad(this ClaimsPrincipal u) =>
        u.FindFirstValue(ClaimTypes.GivenName) ?? u.Identity?.Name ?? "";

    public static int PersonelId(this ClaimsPrincipal u) =>
        int.Parse(u.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("Oturum açılmamış."));

    /// <summary>Oturumdaki üreticinin kimliği. Adreste üretici kimliği yoktur; üretici yalnızca kendini görür (KB-UG-06).</summary>
    public static int UreticiId(this ClaimsPrincipal u) =>
        u.UreticiMi() ? int.Parse(u.FindFirstValue(ClaimTypes.NameIdentifier)!) : throw new InvalidOperationException("Üretici oturumu yok.");

    public static bool YoneticiMi(this ClaimsPrincipal u) => u.IsInRole(nameof(PersonelRolu.Yonetici));

    /// <summary>Personel ya da yönetici oturumu.</summary>
    public static bool PersonelMi(this ClaimsPrincipal u) =>
        u.IsInRole(nameof(PersonelRolu.Personel)) || u.IsInRole(nameof(PersonelRolu.Yonetici));

    public static bool UreticiMi(this ClaimsPrincipal u) => u.IsInRole(UreticiRolu);

    public static bool MusteriMi(this ClaimsPrincipal u) => u.IsInRole(MusteriRolu);

    /// <summary>Oturumdaki müşterinin kimliği; adreste müşteri kimliği yoktur (KB-M-05).</summary>
    public static int MusteriId(this ClaimsPrincipal u) =>
        u.MusteriMi() ? int.Parse(u.FindFirstValue(ClaimTypes.NameIdentifier)!) : throw new InvalidOperationException("Müşteri oturumu yok.");

    /// <summary>Müşteri oturumu (KK-040). Parola değişince eski oturumlar kapanır.</summary>
    public static Task AcAsync(HttpContext http, SiirtFistik.Cekirdek.Satis.Musteri m)
    {
        var kimlik = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, m.Id.ToString()),
            new Claim(ClaimTypes.Name, m.Eposta),
            new Claim(ClaimTypes.GivenName, m.GorunenAd),
            new Claim(ClaimTypes.Role, MusteriRolu),
            new Claim(DamgaTalebi, m.OturumDamgasi),
        ], CookieAuthenticationDefaults.AuthenticationScheme);

        return http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(kimlik));
    }
}
