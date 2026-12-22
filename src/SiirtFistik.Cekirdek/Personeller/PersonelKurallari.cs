using SiirtFistik.Cekirdek.Ortak;

namespace SiirtFistik.Cekirdek.Personeller;

/// <summary>Personel hesaplarının yönetim kuralları (KK-033).</summary>
public static class PersonelKurallari
{
    /// <summary>Personel ekleme, pasifleştirme ve yeniden etkinleştirme yalnızca yöneticiye açıktır (KB-P-02).</summary>
    public static bool PersoneliYonetebilir(PersonelRolu rol) => rol == PersonelRolu.Yonetici;

    /// <summary>
    /// Bir hesabın pasifleştirilip pasifleştirilemeyeceğini söyler (KB-P-06). Engel yoksa null döner.
    /// Kişi kendi hesabını pasifleştiremez ve sistemde her zaman en az bir etkin yönetici kalır.
    /// </summary>
    public static Hata? PasiflestirmeEngeli(int islemYapanId, int hedefId, PersonelRolu hedefRol, int etkinYoneticiSayisi)
    {
        if (islemYapanId == hedefId)
            return new("", "Kendi hesabınızı pasifleştiremezsiniz.");
        if (hedefRol == PersonelRolu.Yonetici && etkinYoneticiSayisi <= 1)
            return new("", "Sistemde en az bir etkin yönetici kalmalıdır.");
        return null;
    }

    /// <summary>
    /// Giriş sayfasında seçilen sekme hesabın rolüyle aynı olmalıdır (KB-P-07, KK-034):
    /// personel hesabı "Personel girişi", yönetici hesabı "Yönetici girişi" sekmesinden girer.
    /// </summary>
    public static bool GirisSekmesiUygunMu(PersonelRolu hesapRolu, PersonelRolu secilenSekme) => hesapRolu == secilenSekme;

    public const int AsgariParolaUzunlugu = 8;
    public const int AdSoyadAzamiUzunluk = 100;

    /// <summary>Profilde ad soyad düzenlemesi (KB-P-08). Hata yoksa boş liste döner.</summary>
    public static IReadOnlyList<Hata> AdSoyadHatalari(string? adSoyad)
    {
        var ad = adSoyad?.Trim() ?? "";
        if (ad.Length == 0)
            return [new("AdSoyad", "Ad soyad girilmelidir.")];
        if (ad.Length > AdSoyadAzamiUzunluk)
            return [new("AdSoyad", $"Ad soyad en fazla {AdSoyadAzamiUzunluk} karakter olabilir.")];
        return [];
    }

    /// <summary>
    /// Profilde parola değişikliği (KB-P-09). Mevcut parola doğru olmalı; yeni parola en az 8 karakter,
    /// tekrarıyla aynı ve mevcut paroladan farklı olmalıdır. Hata yoksa boş liste döner.
    /// </summary>
    public static IReadOnlyList<Hata> ParolaDegisikligiHatalari(bool mevcutParolaDogru, string? mevcut, string? yeni, string? yeniTekrar)
    {
        var hatalar = new List<Hata>();
        if (!mevcutParolaDogru)
            hatalar.Add(new("Mevcut", "Mevcut parola hatalı."));
        if (string.IsNullOrEmpty(yeni))
            hatalar.Add(new("Yeni", "Yeni parola girilmelidir."));
        else if (yeni.Length < AsgariParolaUzunlugu)
            hatalar.Add(new("Yeni", $"Yeni parola en az {AsgariParolaUzunlugu} karakter olmalıdır."));
        else if (mevcutParolaDogru && yeni == mevcut)
            hatalar.Add(new("Yeni", "Yeni parola mevcut paroladan farklı olmalıdır."));
        if (!string.IsNullOrEmpty(yeni) && yeni != yeniTekrar)
            hatalar.Add(new("YeniTekrar", "Parolalar eşleşmiyor."));
        return hatalar;
    }
}
