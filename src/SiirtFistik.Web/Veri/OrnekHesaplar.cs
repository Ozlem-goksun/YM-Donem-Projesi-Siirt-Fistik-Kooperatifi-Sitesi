using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Web.Veri;

/// <summary>
/// Sunum ve deneme için bilgi girmeden örnek hesapla giriş (KK-047). Yalnızca geliştirme ortamında açıktır;
/// yayındaki sitede giriş sayfası bu düğmeleri göstermez ve istek gelirse 404 döner.
/// Hesaplar sistemin kendi kurallarıyla açılır: üreticiye giriş kodu verilip ilk parola belirlenir, müşteri kayıt
/// olur, firma yönetici onayından geçer. Parolalar rastgeledir ve hiçbir yerde gösterilmez; parolası zaten olan
/// hesaba dokunulmaz.
/// </summary>
public static class OrnekHesaplar
{
    public const string Kaydeden = "ornek-giris";
    public const string BireyselEposta = "elif.yildiz@ornek.com";
    public const string FirmaEposta = "aydin.kuruyemis@ornek.com";

    /// <summary>Örnek üretici: teslimatı en çok olan ortak (Hesabım sayfası dolu görünsün). Kimse yoksa null. Veritabanını değiştirmez.</summary>
    public static async Task<Uretici?> UreticiSecAsync(VeriTabani db)
    {
        var sayilar = await db.Teslimatlar.GroupBy(t => t.UreticiId)
            .Select(g => new { UreticiId = g.Key, Sayi = g.Count() }).ToDictionaryAsync(x => x.UreticiId, x => x.Sayi);
        var u = (await db.Ureticiler.ToListAsync())
            .OrderByDescending(x => x.OrtakMi)
            .ThenByDescending(x => sayilar.GetValueOrDefault(x.Id))
            .ThenBy(x => x.Id)
            .FirstOrDefault();
        return u;
    }

    /// <summary>Seçilen örnek üreticinin hesabı yoksa sistemin kendi akışıyla açar (kod ver, ilk parolayı belirle).</summary>
    public static async Task<Uretici?> UreticiAsync(VeriTabani db, IPasswordHasher<Uretici> ozetleyici, DateTime simdi)
    {
        var u = await UreticiSecAsync(db);
        if (u is null || u.ParolaOzeti is not null)
            return u;

        const string kod = "ORNEKGIRIS";
        u.GirisKoduVer(ozetleyici.HashPassword(u, kod), simdi, Kaydeden);
        var parola = "Ornek-" + Guid.NewGuid().ToString("N");
        if (u.IlkParolayiBelirle(true, parola, parola, p => ozetleyici.HashPassword(u, p), simdi).Count > 0)
            return null;
        await db.SaveChangesAsync();
        return u;
    }

    /// <summary>Örnek müşteri: bireysel ya da yönetimin onayladığı firma (toptan koli alabilir). Yoksa açılır.</summary>
    public static async Task<Musteri?> MusteriAsync(VeriTabani db, IPasswordHasher<Musteri> ozetleyici, bool firma, DateTime simdi)
    {
        var eposta = firma ? FirmaEposta : BireyselEposta;
        var m = await db.Musteriler.SingleOrDefaultAsync(x => x.Eposta == eposta);
        if (m is not null)
            return m;

        var parola = "Ornek-" + Guid.NewGuid().ToString("N");
        var bilgi = firma
            ? new MusteriBilgisi(MusteriTuru.Firma, "Hakan Aydın", eposta, "04842220000", parola, parola,
                "Aydın Kuruyemiş (örnek)", "1234567890", "Siirt")
            : new MusteriBilgisi(MusteriTuru.Bireysel, "Elif Yıldız", eposta, "05320000000", parola, parola);
        var s = Musteri.Kaydet(bilgi, false, p => ozetleyici.HashPassword(null!, p), simdi);
        if (!s.BasariliMi)
            return null;
        m = s.Deger!;
        if (firma && m.FirmaOnayla(simdi, Kaydeden).Count > 0)
            return null;
        db.Musteriler.Add(m);
        await db.SaveChangesAsync();
        return m;
    }
}
