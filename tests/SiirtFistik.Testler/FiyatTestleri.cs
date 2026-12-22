using SiirtFistik.Cekirdek.Fiyatlar;
using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Testler;

public class FiyatTestleri
{
    private static FiyatBilgisi Bilgi(decimal? ham = 400m, decimal? a = 1000m, decimal? b = 900m, decimal? c = 800m) => new(ham, a, b, c);

    private static IReadOnlyList<Cekirdek.Ortak.Hata> Hatalar(FiyatBilgisi b) =>
        GunlukFiyat.Olustur(Ornek.Bugun, b, Ornek.Simdi, "yonetici").Hatalar;

    [Theory]
    [InlineData(null, nameof(FiyatBilgisi.HamTlKg))]
    [InlineData(0d, nameof(FiyatBilgisi.HamTlKg))]
    [InlineData(-5d, nameof(FiyatBilgisi.HamTlKg))]
    [InlineData(100000.01, nameof(FiyatBilgisi.HamTlKg))]
    [InlineData(400.125, nameof(FiyatBilgisi.HamTlKg))]
    public void KB_F_01_fiyat_denetimi(double? ham, string alan) =>
        Assert.Contains(Hatalar(Bilgi(ham: (decimal?)ham)), h => h.Alan == alan);

    [Fact]
    public void KB_F_01_dort_kalem_zorunlu()
    {
        var h = Hatalar(new FiyatBilgisi(null, null, null, null));
        Assert.Equal(4, h.Count);
        Assert.Empty(Hatalar(Bilgi(ham: 100000m, a: 0.01m, b: 0.01m, c: 0.01m)));
    }

    [Theory]
    [InlineData(1000, 1000.01, 800, nameof(FiyatBilgisi.KuruBTlKg))]
    [InlineData(1000, 900, 900.01, nameof(FiyatBilgisi.KuruCTlKg))]
    public void KB_F_02_ust_sinif_alt_siniftan_ucuz_olamaz(double a, double b, double c, string alan) =>
        Assert.Contains(Hatalar(Bilgi(a: (decimal)a, b: (decimal)b, c: (decimal)c)), h => h.Alan == alan);

    [Fact]
    public void KB_F_02_esit_siniflar_kabul_edilir() =>
        Assert.Empty(Hatalar(Bilgi(a: 900m, b: 900m, c: 900m)));

    [Fact]
    public void KB_F_03_ileri_tarihin_fiyati_girilemez_giren_saklanir()
    {
        Assert.Contains(GunlukFiyat.Olustur(Ornek.Bugun.AddDays(1), Bilgi(), Ornek.Simdi, "y").Hatalar, h => h.Alan == "Tarih");

        var f = GunlukFiyat.Olustur(Ornek.Bugun.AddDays(-3), Bilgi(), Ornek.Simdi, "yonetici").Deger!;
        Assert.Equal("yonetici", f.Giren);
        Assert.Equal(Ornek.Simdi, f.GirisZamani);
    }

    [Theory]
    [InlineData(UrunTuru.Ham, null, 400)]
    [InlineData(UrunTuru.Kuru, KaliteSinifi.A, 1000)]
    [InlineData(UrunTuru.Kuru, KaliteSinifi.B, 900)]
    [InlineData(UrunTuru.Kuru, KaliteSinifi.C, 800)]
    public void KB_F_04_birim_fiyat_tur_ve_sinifa_gore(UrunTuru tur, KaliteSinifi? sinif, double beklenen) =>
        Assert.Equal((decimal)beklenen, Ornek.Fiyat().BirimFiyat(tur, sinif));

    [Theory]
    [InlineData(980, 1000, 980000)]
    [InlineData(10.01, 0.5, 5.01)]   // 5,005 → yarım kuruş yukarı
    [InlineData(1228.39, 912.35, 1120721.62)] // 1.120.721,6165 → 1.120.721,62
    public void KB_F_04_hakedis_kurusa_yuvarlanir(double kg, double fiyat, double beklenen)
    {
        var t = Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Ham, (decimal)kg);
        Assert.Equal((decimal)beklenen, t.HakedisHesapla((decimal)fiyat));
    }

    [Fact]
    public void KB_F_04_hakedis_tartim_gununun_fiyatiyla()
    {
        var dun = Ornek.Simdi.AddDays(-1);
        var u = Ornek.Uretici();
        var t = Ornek.Kaliteli(u, UrunTuru.Kuru, 100m, zaman: dun);
        var dunFiyat = Ornek.Fiyat(DateOnly.FromDateTime(dun), a: 950m);
        var bugunFiyat = Ornek.Fiyat(a: 1200m);

        var liste = Ornek.Hazirla([t], fiyat: Ornek.FiyatBul(dunFiyat, bugunFiyat)).Liste!;
        Assert.Equal(950m, t.BirimFiyatTlKg);
        Assert.Equal(95000m, liste.ToplamHakedis);
    }

    [Fact]
    public void KB_F_04_kalitesi_belirlenmeden_hakedis_hesaplanamaz() =>
        Assert.Throws<InvalidOperationException>(() => Ornek.Tartim(Ornek.Uretici(), UrunTuru.Kuru, 10m).HakedisHesapla(1000m));

    [Fact]
    public void KB_F_05_kilitli_gunun_fiyati_degistirilemez()
    {
        var f = Ornek.Fiyat();
        Assert.NotEmpty(f.Guncelle(Bilgi(a: 1100m), kilitli: true, Ornek.Simdi, "y"));
        Assert.Equal(1000m, f.KuruATlKg);

        Assert.Empty(f.Guncelle(Bilgi(a: 1100m), kilitli: false, Ornek.Simdi, "y2"));
        Assert.Equal(1100m, f.KuruATlKg);
        Assert.Equal("y2", f.Giren);
    }

    [Fact]
    public void KB_F_05_hatali_duzeltmede_fiyat_degismez()
    {
        var f = Ornek.Fiyat();
        Assert.NotEmpty(f.Guncelle(Bilgi(a: 1100m, b: 1200m), kilitli: false, Ornek.Simdi, "y"));
        Assert.Equal(1000m, f.KuruATlKg);
        Assert.Equal(900m, f.KuruBTlKg);
    }
}
