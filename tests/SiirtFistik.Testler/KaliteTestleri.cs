using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Testler;

public class KaliteTestleri
{
    private static readonly KaliteAyarlari A = Ornek.Kalite;

    private static Teslimat Tartim(UrunTuru tur = UrunTuru.Kuru, decimal net = 1000m) => Ornek.Tartim(Ornek.Uretici(), tur, net);

    [Fact]
    public void KB_K_01_kalite_bir_kez_girilir_sonra_degismez()
    {
        var t = Tartim();
        Assert.True(t.KaliteBelirle(7m, 85m, A, Ornek.Simdi, "eksper").BasariliMi);

        var ikinci = t.KaliteBelirle(7m, 50m, A, Ornek.Simdi, "eksper");
        Assert.False(ikinci.BasariliMi);
        Assert.Equal(KaliteSinifi.A, t.Sinif);
    }

    [Fact]
    public void KB_K_01_iptal_edilmis_teslimata_kalite_girilemez()
    {
        var t = Tartim();
        t.IptalEt("yanlış üretici", Ornek.Simdi, "kantar");
        Assert.False(t.KaliteBelirle(7m, 85m, A, Ornek.Simdi, "eksper").BasariliMi);
    }

    [Theory]
    [InlineData(null, 85d, "NemYuzde")]
    [InlineData(-0.01, 85d, "NemYuzde")]
    [InlineData(100d, 85d, "NemYuzde")]
    [InlineData(7.123, 85d, "NemYuzde")]
    [InlineData(7d, null, "CitlakYuzde")]
    [InlineData(7d, 100.01, "CitlakYuzde")]
    [InlineData(7d, -1d, "CitlakYuzde")]
    public void KB_K_02_kuruda_olcum_denetimi(double? nem, double? citlak, string alan)
    {
        var t = Tartim();
        var s = t.KaliteBelirle((decimal?)nem, (decimal?)citlak, A, Ornek.Simdi, "eksper");
        Assert.Contains(s.Hatalar, h => h.Alan == alan);
        Assert.Equal(TeslimatDurumu.Tartildi, t.Durum);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(11.99, 100)]
    public void KB_K_02_sinirdaki_gecerli_olcumler_kabul_edilir(double nem, double citlak) =>
        Assert.True(Tartim().KaliteBelirle((decimal)nem, (decimal)citlak, A, Ornek.Simdi, "eksper").BasariliMi);

    [Fact]
    public void KB_K_02_ham_fistikta_citlak_girilemez()
    {
        var s = Tartim(UrunTuru.Ham).KaliteBelirle(30m, 80m, A, Ornek.Simdi, "eksper");
        Assert.Contains(s.Hatalar, h => h.Alan == "CitlakYuzde");
    }

    [Theory]
    [InlineData(100, KaliteSinifi.A)]
    [InlineData(80, KaliteSinifi.A)]
    [InlineData(79.99, KaliteSinifi.B)]
    [InlineData(60, KaliteSinifi.B)]
    [InlineData(59.99, KaliteSinifi.C)]
    [InlineData(0, KaliteSinifi.C)]
    public void KB_K_03_sinif_citlak_oranindan(double citlak, KaliteSinifi beklenen)
    {
        var t = Tartim();
        t.KaliteBelirle(7m, (decimal)citlak, A, Ornek.Simdi, "eksper");
        Assert.Equal(beklenen, t.Sinif);
        Assert.Equal(TeslimatDurumu.KaliteBelirlendi, t.Durum);
    }

    [Theory]
    [InlineData(1000, 9, 980, 20)]          // slayttaki örnek: 2 puan fazla nem → %2 düşüm
    [InlineData(1000, 7, 1000, 0)]          // tam standart: düşüm yok
    [InlineData(1000, 5, 1000, 0)]          // standart altı: ek ağırlık verilmez
    [InlineData(1234.56, 7.5, 1228.39, 6.17)] // 6,1728 kg → 6,17
    [InlineData(1000, 12, 950, 50)]         // tam red sınırı kabul edilir
    public void KB_K_04_fazla_nem_agirliktan_dusulur(double net, double nem, double esas, double dusum)
    {
        var t = Tartim(net: (decimal)net);
        t.KaliteBelirle((decimal)nem, 85m, A, Ornek.Simdi, "eksper");
        Assert.Equal((decimal)esas, t.OdemeyeEsasKg);
        Assert.Equal((decimal)dusum, t.NemDusumuKg);
        Assert.Equal((decimal)net, t.NetKg); // tartım değeri değişmez
    }

    [Fact]
    public void KB_K_05_red_sinirinin_ustunde_alim_reddedilir()
    {
        var t = Tartim();
        var s = t.KaliteBelirle(12.01m, 85m, A, Ornek.Simdi, "eksper");

        Assert.True(s.BasariliMi);
        Assert.True(s.Deger!.ReddedildiMi);
        Assert.Equal(TeslimatDurumu.Iptal, t.Durum);
        Assert.StartsWith("Kalite reddi", t.IptalGerekcesi);
        Assert.Equal(12.01m, t.NemYuzde);   // ölçüm saklanır
        Assert.Null(t.OdemeyeEsasKg);
        Assert.Null(t.Sinif);
    }

    [Fact]
    public void KB_K_06_ham_fistikta_sinif_ve_dusum_yok()
    {
        var t = Tartim(UrunTuru.Ham, 750m);
        t.KaliteBelirle(35m, null, A, Ornek.Simdi, "eksper"); // ham yaştır; yüksek nem red sebebi değildir

        Assert.Equal(TeslimatDurumu.KaliteBelirlendi, t.Durum);
        Assert.Null(t.Sinif);
        Assert.Null(t.CitlakYuzde);
        Assert.Equal(750m, t.OdemeyeEsasKg);
    }

    [Fact]
    public void KB_K_07_eksper_ve_zaman_saklanir()
    {
        var t = Tartim();
        t.KaliteBelirle(7m, 85m, A, Ornek.Simdi, "ayse");
        Assert.Equal("ayse", t.Eksper);
        Assert.Equal(Ornek.Simdi, t.KaliteZamani);
    }

    [Theory]
    [InlineData(UrunTuru.Kuru, 1000, 9, 65d, UrunTuru.Kuru, KaliteSinifi.B, 980)]
    [InlineData(UrunTuru.Ham, 500, 30, null, UrunTuru.Ham, null, 500)]
    public void KB_K_08_kalitesi_belirlenen_stoka_esas_agirlikla_girer(UrunTuru tur, double net, double nem, double? citlak,
        UrunTuru beklenenTur, KaliteSinifi? beklenenSinif, double beklenenKg)
    {
        var t = Tartim(tur, (decimal)net);
        t.KaliteBelirle((decimal)nem, (decimal?)citlak, A, Ornek.Simdi, "eksper");

        var h = Depo.TeslimatGirisi(t, Ornek.Simdi, "eksper");
        Assert.Equal(new StokKalemi(beklenenTur, beklenenSinif), h.Kalem);
        Assert.Equal((decimal)beklenenKg, h.Kg);
    }

    [Fact]
    public void KB_K_08_kalitesi_belirlenmemis_stoka_girmez() =>
        Assert.Throws<InvalidOperationException>(() => Depo.TeslimatGirisi(Tartim(), Ornek.Simdi, "x"));
}
