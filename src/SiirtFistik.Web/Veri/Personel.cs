using SiirtFistik.Cekirdek.Personeller;

namespace SiirtFistik.Web.Veri;

/// <summary>
/// Sisteme giriş yapan kooperatif çalışanı. İki rol vardır: yönetici ve personel (KK-033).
/// Hesaplar silinmez; pasifleştirilir, böylece kayıtlardaki "kaydeden personel" izlenebilir kalır.
/// </summary>
public class Personel
{
    public int Id { get; set; }
    public string KullaniciAdi { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public string ParolaOzeti { get; set; } = "";
    public DateTime KayitZamani { get; set; }
    public PersonelRolu Rol { get; set; } = PersonelRolu.Personel;
    public bool EtkinMi { get; set; } = true;
}
