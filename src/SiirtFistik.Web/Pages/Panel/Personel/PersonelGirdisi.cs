using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Personeller;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Personel;

/// <summary>
/// Yeni hesap formu. İlk kurulumda (rol her zaman yönetici) ve personel sayfasında
/// (rolü yönetici seçer) ortak kullanılır (KK-033).
/// </summary>
public class PersonelGirdisi
{
    public const int AsgariParolaUzunlugu = PersonelKurallari.AsgariParolaUzunlugu;

    [Required(ErrorMessage = "Kullanıcı adı girilmelidir."), Display(Name = "Kullanıcı adı")]
    [RegularExpression("^[a-zA-Z0-9._-]{3,30}$", ErrorMessage = "Kullanıcı adı 3-30 karakter; harf, rakam, nokta, tire veya alt çizgi olmalıdır.")]
    public string KullaniciAdi { get; set; } = "";

    [Required(ErrorMessage = "Ad soyad girilmelidir."), StringLength(100), Display(Name = "Ad soyad")]
    public string AdSoyad { get; set; } = "";

    [Required(ErrorMessage = "Parola girilmelidir."), DataType(DataType.Password), Display(Name = "Parola")]
    [MinLength(AsgariParolaUzunlugu, ErrorMessage = "Parola en az 8 karakter olmalıdır.")]
    public string Parola { get; set; } = "";

    [DataType(DataType.Password), Display(Name = "Parola (tekrar)")]
    [Compare(nameof(Parola), ErrorMessage = "Parolalar eşleşmiyor.")]
    public string ParolaTekrar { get; set; } = "";

    /// <summary>Yalnızca personel sayfasında gösterilir; ilk kurulumda kullanılmaz.</summary>
    [Display(Name = "Rol")]
    public PersonelRolu Rol { get; set; } = PersonelRolu.Personel;

    /// <summary>Doğrulamayı tamamlar ve kaydı ekler. Hata varsa null döner.</summary>
    public async Task<Veri.Personel?> KaydetAsync(VeriTabani db, IPasswordHasher<Veri.Personel> ozetleyici,
        DateTime simdi, ModelStateDictionary ms, string onek, PersonelRolu rol)
    {
        if (!Enum.IsDefined(rol))
            ms.AddModelError($"{onek}.{nameof(Rol)}", "Geçersiz rol.");

        var ad = KullaniciAdi.Trim().ToLowerInvariant();
        if (ms.IsValid && await db.Personeller.AnyAsync(p => p.KullaniciAdi == ad))
            ms.AddModelError($"{onek}.{nameof(KullaniciAdi)}", "Bu kullanıcı adı zaten kullanılıyor.");
        if (!ms.IsValid)
            return null;

        var p = new Veri.Personel { KullaniciAdi = ad, AdSoyad = AdSoyad.Trim(), KayitZamani = simdi, Rol = rol, EtkinMi = true };
        p.ParolaOzeti = ozetleyici.HashPassword(p, Parola);
        db.Personeller.Add(p);
        await db.SaveChangesAsync();
        return p;
    }
}
