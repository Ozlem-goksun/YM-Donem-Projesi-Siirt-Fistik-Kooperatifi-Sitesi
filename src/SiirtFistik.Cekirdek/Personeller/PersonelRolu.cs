namespace SiirtFistik.Cekirdek.Personeller;

/// <summary>
/// Panel kullanıcısının rolü (KK-033). Yönetici her işlemi yapar ve personeli yönetir;
/// personel tartım, teslimat, üretici ve duyuru işlerini yapar ama personel ekleyemez.
/// </summary>
public enum PersonelRolu
{
    Personel = 1,
    Yonetici = 2,
}
