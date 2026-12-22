using SiirtFistik.Cekirdek.Raporlar;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Testler;

/// <summary>Raporlardaki alım grafiğinin verisi (KB-R-04).</summary>
public class AlimSerisiTestleri
{
    private static DateTime Gun(int ay, int gun, int saat = 9) => new(2026, ay, gun, saat, 0, 0);

    [Fact]
    public void KB_R_04_kisa_donem_gunluk_dilimlenir_bos_gun_sifir_olur_iptal_sayilmaz()
    {
        var u = Ornek.Uretici();
        var iptal = Ornek.Tartim(u, UrunTuru.Kuru, 999m, Gun(12, 9));
        iptal.IptalEt("Yanlış üretici", Gun(12, 9, 10), "kantar");
        var teslimatlar = new[]
        {
            Ornek.Tartim(u, UrunTuru.Ham, 300m, Gun(12, 8)),
            Ornek.Tartim(u, UrunTuru.Ham, 200m, Gun(12, 8, 15)),
            Ornek.Tartim(u, UrunTuru.Kuru, 150.5m, Gun(12, 8)),
            Ornek.Tartim(u, UrunTuru.Kuru, 80m, Gun(12, 10)),
            Ornek.Tartim(u, UrunTuru.Kuru, 70m, Gun(12, 7)), // dönem dışı
            iptal,
        };

        var seri = AlimSerisi.Hesapla(new DateOnly(2026, 12, 8), new DateOnly(2026, 12, 10), teslimatlar);

        Assert.Equal(3, seri.Count);
        Assert.Equal(new AlimDilimi(new(2026, 12, 8), new(2026, 12, 8), 500m, 150.5m), seri[0]);
        Assert.Equal(0m, seri[1].ToplamKg); // 9 Aralık: yalnızca iptal edilen tartım var
        Assert.Equal(80m, seri[2].KuruKg);
    }

    [Fact]
    public void KB_R_04_uzun_donem_aylik_dilimlenir_ilk_ve_son_ay_donemde_kesilir()
    {
        var u = Ornek.Uretici();
        var teslimatlar = new[]
        {
            Ornek.Tartim(u, UrunTuru.Kuru, 100m, Gun(9, 20)),
            Ornek.Tartim(u, UrunTuru.Kuru, 40m, Gun(9, 10)),  // dönem dışı
            Ornek.Tartim(u, UrunTuru.Ham, 60m, Gun(11, 30)),
            Ornek.Tartim(u, UrunTuru.Ham, 25m, Gun(12, 5)),
        };

        var seri = AlimSerisi.Hesapla(new DateOnly(2026, 9, 15), new DateOnly(2026, 12, 10), teslimatlar);

        Assert.False(AlimSerisi.GunlukMu(new DateOnly(2026, 9, 15), new DateOnly(2026, 12, 10)));
        Assert.Equal(4, seri.Count);
        Assert.Equal((new DateOnly(2026, 9, 15), new DateOnly(2026, 9, 30)), (seri[0].Baslangic, seri[0].Bitis));
        Assert.Equal(100m, seri[0].KuruKg);
        Assert.Equal(0m, seri[1].ToplamKg); // Ekim
        Assert.Equal(60m, seri[2].HamKg);
        Assert.Equal((new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 10)), (seri[3].Baslangic, seri[3].Bitis));
        Assert.Equal(25m, seri[3].HamKg);
    }

    [Theory]
    [InlineData("2026-01-01", "2026-03-03", true)]  // 62 gün
    [InlineData("2026-01-01", "2026-03-04", false)] // 63 gün
    public void KB_R_04_altmis_iki_gune_kadar_gunluk(string bas, string bit, bool gunluk) =>
        Assert.Equal(gunluk, AlimSerisi.GunlukMu(DateOnly.Parse(bas, System.Globalization.CultureInfo.InvariantCulture),
            DateOnly.Parse(bit, System.Globalization.CultureInfo.InvariantCulture)));
}
