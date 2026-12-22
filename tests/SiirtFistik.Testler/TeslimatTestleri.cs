using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Testler;

public class TeslimatTestleri
{
    private static readonly DateTime Simdi = new(2026, 12, 11, 10, 0, 0);

    private static TeslimatBilgisi Bilgi(decimal? brut = 1000m, decimal? dara = 20m, DateTime? zaman = null,
        int? sira = null, string? not = null, UrunTuru? tur = UrunTuru.Kuru) => new(zaman, sira, brut, dara, not, tur);

    private static Sonuc<Teslimat> Olustur(TeslimatBilgisi b, bool ortak = false) =>
        Teslimat.Olustur(UreticiTestleri.Olustur(ortak, ortak ? "O-1" : null), b, Simdi, "kantar");

    private static void HataVar(Sonuc<Teslimat> s, string alan) =>
        Assert.Contains(s.Hatalar, h => h.Alan == alan);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void KB_T_02_tartim_anindaki_ortaklik_saklanir(bool ortak) =>
        Assert.Equal(ortak, Olustur(Bilgi(), ortak).Deger!.UreticiOrtakMiydi);

    [Fact]
    public void KB_T_03_net_brut_eksi_dara()
    {
        var t = Olustur(Bilgi(brut: 1250.5m, dara: 12.25m)).Deger!;
        Assert.Equal(1238.25m, t.NetKg);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(-5)]
    public void KB_T_04_brut_zorunlu_ve_pozitif(int? brut) =>
        HataVar(Olustur(Bilgi(brut: brut, dara: 0m)), nameof(TeslimatBilgisi.BrutKg));

    [Fact]
    public void KB_T_05_dara_zorunlu() => HataVar(Olustur(Bilgi(dara: null)), nameof(TeslimatBilgisi.DaraKg));

    [Fact]
    public void KB_T_05_dara_sifir_olabilir() => Assert.True(Olustur(Bilgi(dara: 0m)).BasariliMi);

    [Fact]
    public void KB_T_05_dara_negatif_olamaz() => HataVar(Olustur(Bilgi(dara: -1m)), nameof(TeslimatBilgisi.DaraKg));

    [Theory]
    [InlineData(100, 100)]
    [InlineData(100, 150)]
    public void KB_T_05_dara_brutten_kucuk_olmali(int brut, int dara) =>
        HataVar(Olustur(Bilgi(brut: brut, dara: dara)), nameof(TeslimatBilgisi.DaraKg));

    [Fact]
    public void KB_T_06_brut_ust_siniri()
    {
        Assert.True(Olustur(Bilgi(brut: 40_000m)).BasariliMi);
        HataVar(Olustur(Bilgi(brut: 40_000.01m)), nameof(TeslimatBilgisi.BrutKg));
    }

    [Theory]
    [InlineData("1250,5", 1250.5)]
    [InlineData("1250.5", 1250.5)]
    [InlineData(" 1250 ", 1250)]
    [InlineData("12,50", 12.5)]
    public void KB_T_07_agirlik_metni_ayristirilir(string metin, double beklenen)
    {
        Assert.True(Kilogram.Ayristir(metin, out var kg));
        Assert.Equal((decimal)beklenen, kg);
    }

    [Theory]
    [InlineData("1.234,5")]
    [InlineData("12a")]
    [InlineData("1,2,3")]
    public void KB_T_07_gecersiz_agirlik_metni(string metin) => Assert.False(Kilogram.Ayristir(metin, out _));

    [Fact]
    public void KB_T_07_bos_metin_degersizdir()
    {
        Assert.True(Kilogram.Ayristir("  ", out var kg));
        Assert.Null(kg);
    }

    [Fact]
    public void KB_T_07_en_fazla_iki_ondalik()
    {
        Assert.True(Olustur(Bilgi(brut: 12.50m, dara: 0.10m)).BasariliMi); // sondaki sıfırlar sayılmaz
        Assert.True(Kilogram.Ayristir("1.234", out var binlikSanilan));
        HataVar(Olustur(Bilgi(brut: binlikSanilan, dara: 0m)), nameof(TeslimatBilgisi.BrutKg));
    }

    [Fact]
    public void KB_T_08_zaman_girilmezse_kayit_ani() =>
        Assert.Equal(Simdi, Olustur(Bilgi(zaman: null)).Deger!.TartimZamani);

    [Fact]
    public void KB_T_08_ileri_tarih_girilemez()
    {
        Assert.True(Olustur(Bilgi(zaman: Simdi)).BasariliMi);
        HataVar(Olustur(Bilgi(zaman: Simdi.AddMinutes(1))), nameof(TeslimatBilgisi.TartimZamani));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(-3, false)]
    public void KB_T_09_sira_no_istege_bagli_ve_pozitif(int? sira, bool gecerli) =>
        Assert.Equal(gecerli, Olustur(Bilgi(sira: sira)).BasariliMi);

    [Fact]
    public void KB_T_10_ayni_uretici_ayni_gun_iki_ayri_teslimat()
    {
        var u = UreticiTestleri.Olustur();
        var t1 = Teslimat.Olustur(u, Bilgi(zaman: Simdi.AddHours(-2)), Simdi, "kantar");
        var t2 = Teslimat.Olustur(u, Bilgi(zaman: Simdi.AddHours(-1)), Simdi, "kantar");
        Assert.True(t1.BasariliMi && t2.BasariliMi);
        Assert.NotSame(t1.Deger, t2.Deger);
    }

    [Fact]
    public void KB_T_11_iptal_gerekce_ister()
    {
        var t = Olustur(Bilgi()).Deger!;
        Assert.NotEmpty(t.IptalEt("  ", Simdi, "kantar"));
        Assert.Equal(TeslimatDurumu.Tartildi, t.Durum);
    }

    [Fact]
    public void KB_T_11_iptal_bir_kez_yapilir_ve_tartim_degismez()
    {
        var t = Olustur(Bilgi(brut: 500m, dara: 5m)).Deger!;
        Assert.Empty(t.IptalEt("Dara yanlış girildi", Simdi.AddMinutes(5), "muhasebe"));

        Assert.Equal(TeslimatDurumu.Iptal, t.Durum);
        Assert.Equal(495m, t.NetKg);
        Assert.NotEmpty(t.IptalEt("tekrar", Simdi.AddMinutes(6), "muhasebe"));
    }

    [Fact]
    public void KB_T_14_kaydeden_ve_iptal_eden_saklanir()
    {
        var t = Olustur(Bilgi()).Deger!;
        Assert.Equal("kantar", t.KaydedenPersonel);

        t.IptalEt("Yanlış üretici", Simdi.AddMinutes(3), "muhasebe");
        Assert.Equal("muhasebe", t.IptalEdenPersonel);
        Assert.Equal(Simdi.AddMinutes(3), t.IptalZamani);
        Assert.Equal("Yanlış üretici", t.IptalGerekcesi);
    }

    [Fact]
    public void KB_T_15_urun_turu_secilmeden_kaydedilemez()
    {
        var s = Olustur(Bilgi(tur: null));
        Assert.False(s.BasariliMi);
        HataVar(s, nameof(TeslimatBilgisi.UrunTuru));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(-1)]
    public void KB_T_16_tanimsiz_urun_turu_reddedilir(int deger) =>
        HataVar(Olustur(Bilgi(tur: (UrunTuru)deger)), nameof(TeslimatBilgisi.UrunTuru));

    [Theory]
    [InlineData(UrunTuru.Ham)]
    [InlineData(UrunTuru.Kuru)]
    public void KB_T_16_ham_ve_kuru_kabul_edilir(UrunTuru tur)
    {
        var s = Olustur(Bilgi(tur: tur));
        Assert.True(s.BasariliMi);
        Assert.Equal(tur, s.Deger!.UrunTuru);
    }

    [Fact]
    public void KB_T_17_urun_turu_kayittan_sonra_degistirilemez()
    {
        // Değiştirmenin tek yolu iptal edip yeni kayıt girmektir (KB-T-11): dışarıya açık bir atayıcı olmamalı.
        var atayici = typeof(Teslimat).GetProperty(nameof(Teslimat.UrunTuru))!.SetMethod;
        Assert.True(atayici is null || !atayici.IsPublic);

        var t = Olustur(Bilgi(tur: UrunTuru.Ham)).Deger!;
        t.IptalEt("Ürün türü yanlış seçildi", Simdi.AddMinutes(1), "kantar");
        Assert.Equal(UrunTuru.Ham, t.UrunTuru);
    }
}

public class GunOzetiTestleri
{
    private static readonly DateTime Simdi = new(2026, 12, 11, 10, 0, 0);

    private static Teslimat T(bool ortak, decimal brut, decimal dara, UrunTuru tur = UrunTuru.Kuru) =>
        Teslimat.Olustur(UreticiTestleri.Olustur(ortak, ortak ? "O-1" : null),
            new TeslimatBilgisi(null, null, brut, dara, null, tur), Simdi, "kantar").Deger!;

    [Fact]
    public void KB_T_12_iptaller_toplama_katilmaz()
    {
        var iptal = T(true, 300m, 0m);
        iptal.IptalEt("hatalı", Simdi, "kantar");

        var ozet = GunOzeti.Hesapla([T(true, 100m, 10m), iptal]);

        Assert.Equal(1, ozet.TeslimatSayisi);
        Assert.Equal(1, ozet.IptalSayisi);
        Assert.Equal(90m, ozet.Kuru.ToplamNetKg);
    }

    [Fact]
    public void KB_T_13_ortak_ve_ortak_disi_ayri_toplanir()
    {
        var ozet = GunOzeti.Hesapla([T(true, 100m, 10m), T(true, 50m, 0m), T(false, 200m, 20m)]);

        Assert.Equal(140m, ozet.Kuru.OrtakNetKg);
        Assert.Equal(180m, ozet.Kuru.OrtakDisiNetKg);
        Assert.Equal(320m, ozet.Kuru.ToplamNetKg);
    }

    [Fact]
    public void KB_T_18_ham_ve_kuru_ayri_toplanir()
    {
        var ozet = GunOzeti.Hesapla([
            T(true, 100m, 10m, UrunTuru.Ham),
            T(false, 60m, 0m, UrunTuru.Ham),
            T(true, 40m, 0m, UrunTuru.Kuru),
        ]);

        Assert.Equal(new TurOzeti(90m, 60m), ozet.Ham);
        Assert.Equal(new TurOzeti(40m, 0m), ozet.Kuru);
        Assert.Equal(150m, ozet.Ham.ToplamNetKg);
        Assert.Equal(40m, ozet.Kuru.ToplamNetKg);
    }

    [Fact]
    public void KB_T_18_iptal_edilen_tur_toplamina_katilmaz()
    {
        var iptal = T(true, 500m, 0m, UrunTuru.Ham);
        iptal.IptalEt("Ürün türü yanlış seçildi", Simdi, "kantar");

        var ozet = GunOzeti.Hesapla([iptal, T(true, 500m, 0m, UrunTuru.Kuru)]);

        Assert.Equal(TurOzeti.Bos, ozet.Ham);
        Assert.Equal(500m, ozet.Kuru.ToplamNetKg);
        Assert.Equal(1, ozet.IptalSayisi);
    }

    [Fact]
    public void Bos_liste_sifir_ozet() =>
        Assert.Equal(new GunOzeti(0, 0, TurOzeti.Bos, TurOzeti.Bos), GunOzeti.Hesapla([]));
}
