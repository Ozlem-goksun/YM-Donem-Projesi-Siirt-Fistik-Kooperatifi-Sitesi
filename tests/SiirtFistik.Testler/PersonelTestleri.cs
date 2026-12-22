using SiirtFistik.Cekirdek.Personeller;

namespace SiirtFistik.Testler;

public class PersonelTestleri
{
    [Fact]
    public void KB_P_02_personeli_yalnizca_yonetici_yonetebilir()
    {
        Assert.True(PersonelKurallari.PersoneliYonetebilir(PersonelRolu.Yonetici));
        Assert.False(PersonelKurallari.PersoneliYonetebilir(PersonelRolu.Personel));
    }

    [Fact]
    public void KB_P_06_kisi_kendi_hesabini_pasiflestiremez()
    {
        var engel = PersonelKurallari.PasiflestirmeEngeli(islemYapanId: 1, hedefId: 1, PersonelRolu.Yonetici, etkinYoneticiSayisi: 3);
        Assert.NotNull(engel);
        Assert.Contains("Kendi hesabınızı", engel.Mesaj);
    }

    [Fact]
    public void KB_P_06_son_etkin_yonetici_pasiflestirilemez()
    {
        var engel = PersonelKurallari.PasiflestirmeEngeli(islemYapanId: 1, hedefId: 2, PersonelRolu.Yonetici, etkinYoneticiSayisi: 1);
        Assert.NotNull(engel);
        Assert.Contains("en az bir etkin yönetici", engel.Mesaj);
    }

    [Theory]
    [InlineData(PersonelRolu.Personel, 1)]
    [InlineData(PersonelRolu.Yonetici, 2)]
    public void KB_P_06_baska_hesap_kural_disinda_pasiflestirilebilir(PersonelRolu hedefRol, int etkinYonetici) =>
        Assert.Null(PersonelKurallari.PasiflestirmeEngeli(islemYapanId: 1, hedefId: 2, hedefRol, etkinYonetici));

    [Theory]
    [InlineData(PersonelRolu.Personel, PersonelRolu.Personel, true)]
    [InlineData(PersonelRolu.Yonetici, PersonelRolu.Yonetici, true)]
    [InlineData(PersonelRolu.Personel, PersonelRolu.Yonetici, false)]
    [InlineData(PersonelRolu.Yonetici, PersonelRolu.Personel, false)]
    public void KB_P_07_hesap_yalnizca_kendi_rolunun_sekmesinden_girer(PersonelRolu hesap, PersonelRolu sekme, bool beklenen) =>
        Assert.Equal(beklenen, PersonelKurallari.GirisSekmesiUygunMu(hesap, sekme));

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void KB_P_08_ad_soyad_bos_olamaz(string? ad) =>
        Assert.Contains(PersonelKurallari.AdSoyadHatalari(ad), h => h.Alan == "AdSoyad");

    [Fact]
    public void KB_P_08_ad_soyad_uzunluk_siniri()
    {
        Assert.Empty(PersonelKurallari.AdSoyadHatalari(new string('a', 100)));
        Assert.NotEmpty(PersonelKurallari.AdSoyadHatalari(new string('a', 101)));
    }

    [Fact]
    public void KB_P_09_dogru_bilgilerle_parola_degisir() =>
        Assert.Empty(PersonelKurallari.ParolaDegisikligiHatalari(true, "Eski12345", "Yeni12345", "Yeni12345"));

    [Fact]
    public void KB_P_09_mevcut_parola_yanlissa_degismez() =>
        Assert.Contains(PersonelKurallari.ParolaDegisikligiHatalari(false, "yanlis", "Yeni12345", "Yeni12345"), h => h.Alan == "Mevcut");

    [Theory]
    [InlineData(null, "Yeni")]
    [InlineData("kisa", "Yeni")]
    [InlineData("Eski12345", "Yeni")]
    public void KB_P_09_yeni_parola_kurallari(string? yeni, string alan) =>
        Assert.Contains(PersonelKurallari.ParolaDegisikligiHatalari(true, "Eski12345", yeni, yeni), h => h.Alan == alan);

    [Fact]
    public void KB_P_09_tekrar_eslesmezse_degismez() =>
        Assert.Contains(PersonelKurallari.ParolaDegisikligiHatalari(true, "Eski12345", "Yeni12345", "Yeni12346"), h => h.Alan == "YeniTekrar");
}
