using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Testler;

public class UreticiTestleri
{
    // Kontrol basamakları elle hesaplandı: 1-9 → 10. basamak 5, 11. basamak 0.
    public const string GecerliTc = "12345678950";
    public const string GecerliTc2 = "22222222220";
    private static readonly DateTime Simdi = new(2026, 12, 11, 10, 0, 0);

    public static UreticiBilgisi Bilgi(string tc = GecerliTc, string? ad = "Kadri Uyar", string? telefon = null, string? iban = null) =>
        new(tc, ad, telefon, "Yalındam", iban);

    /// <summary>Üretici; ortak isteniyorsa yöneticinin kabulüyle ortak yapılır (KB-U-04).</summary>
    public static Uretici Olustur(bool ortak = false, string? ortakNo = null)
    {
        var u = Uretici.Olustur(Bilgi(), Simdi).Deger!;
        if (ortak)
            Assert.Empty(u.OrtakligaKabulEt(ortakNo ?? "0001", new DateOnly(2020, 3, 1), Simdi, "yonetici"));
        return u;
    }

    [Theory]
    [InlineData(GecerliTc, true)]
    [InlineData(GecerliTc2, true)]
    [InlineData("12345678951", false)] // 11. basamak yanlış
    [InlineData("12345678940", false)] // 10. basamak yanlış
    [InlineData("02345678950", false)] // 0 ile başlıyor
    [InlineData("1234567895", false)]  // 10 hane
    [InlineData("1234567895a", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void KB_U_01_tc_kimlik_no_denetimi(string? tc, bool beklenen) =>
        Assert.Equal(beklenen, TcKimlikNo.GecerliMi(tc));

    [Fact]
    public void KB_U_01_gecersiz_tc_ile_kayit_yapilamaz()
    {
        var s = Uretici.Olustur(Bilgi(tc: "12345678951"), Simdi);
        Assert.False(s.BasariliMi);
        Assert.Contains(s.Hatalar, h => h.Alan == nameof(UreticiBilgisi.TcKimlikNo));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void KB_U_03_ad_soyad_zorunlu(string? ad) =>
        Assert.Contains(Uretici.Olustur(Bilgi(ad: ad), Simdi).Hatalar, h => h.Alan == nameof(UreticiBilgisi.AdSoyad));

    [Fact]
    public void KB_U_03_ad_soyad_en_fazla_100_karakter()
    {
        Assert.True(Uretici.Olustur(Bilgi(ad: new string('a', 100)), Simdi).BasariliMi);
        Assert.False(Uretici.Olustur(Bilgi(ad: new string('a', 101)), Simdi).BasariliMi);
    }

    [Fact]
    public void KB_U_03_bosluklar_temizlenir() =>
        Assert.Equal("Kadri Uyar", Uretici.Olustur(Bilgi(ad: "  Kadri   Uyar "), Simdi).Deger!.AdSoyad);

    [Fact]
    public void KB_U_04_yeni_uretici_ortak_degil_olarak_kaydedilir()
    {
        var u = Uretici.Olustur(Bilgi(), Simdi).Deger!;
        Assert.False(u.OrtakMi);
        Assert.Null(u.OrtakNo);
        Assert.Null(u.OrtaklikTarihi);
    }

    [Fact]
    public void KB_U_04_ortakliga_kabulde_numara_ve_kabul_eden_saklanir()
    {
        var u = Uretici.Olustur(Bilgi(), Simdi).Deger!;
        Assert.Empty(u.OrtakligaKabulEt(" 0013 ", new DateOnly(2026, 12, 1), Simdi, "yonetici"));
        Assert.True(u.OrtakMi);
        Assert.Equal("0013", u.OrtakNo);
        Assert.Equal(new DateOnly(2026, 12, 1), u.OrtaklikTarihi);
        Assert.Equal("yonetici", u.OrtakligaKabulEden);
    }

    [Fact]
    public void KB_U_04_ortak_olan_yeniden_kabul_edilemez()
    {
        var u = Olustur(ortak: true, ortakNo: "0001");
        Assert.NotEmpty(u.OrtakligaKabulEt("0002", new DateOnly(2026, 12, 1), Simdi, "yonetici"));
        Assert.Equal("0001", u.OrtakNo);
    }

    [Theory]
    [InlineData(new string[0], "0001")]
    [InlineData(new[] { "0001", "0002", "0007" }, "0008")]
    [InlineData(new[] { "13", "O-99", " 0004 " }, "0014")] // sayı olmayan numara hesaba katılmaz
    [InlineData(new[] { "9999" }, "10000")]
    public void KB_U_04_ortak_numarasini_sistem_siradan_verir(string[] mevcut, string beklenen) =>
        Assert.Equal(beklenen, OrtakNumarasi.Sonraki(mevcut));

    [Theory]
    [InlineData(null)]
    [InlineData("2026-12-12")] // ileri tarih
    public void KB_U_09_kabul_tarihi_zorunlu_ve_ileri_olamaz(string? tarih)
    {
        var u = Uretici.Olustur(Bilgi(), Simdi).Deger!;
        var hatalar = u.OrtakligaKabulEt("0001", tarih is null ? null : DateOnly.ParseExact(tarih, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), Simdi, "yonetici");
        Assert.Contains(hatalar, h => h.Alan == nameof(Uretici.OrtaklikTarihi));
        Assert.False(u.OrtakMi);
        Assert.Null(u.OrtakNo);
    }

    [Theory]
    [InlineData("0532 123 45 67", "05321234567")]
    [InlineData("(532) 123-45-67", "5321234567")]
    [InlineData(null, null)]
    public void KB_U_06_gecerli_telefon_normalize_edilir(string? girdi, string? beklenen) =>
        Assert.Equal(beklenen, Uretici.Olustur(Bilgi(telefon: girdi), Simdi).Deger!.Telefon);

    [Theory]
    [InlineData("12345")]
    [InlineData("053212345678")]
    [InlineData("0532abc4567")]
    public void KB_U_06_gecersiz_telefon_reddedilir(string telefon) =>
        Assert.Contains(Uretici.Olustur(Bilgi(telefon: telefon), Simdi).Hatalar, h => h.Alan == nameof(UreticiBilgisi.Telefon));

    [Fact]
    public void KB_U_07_hatali_guncellemede_hicbir_alan_degismez()
    {
        var u = Olustur();
        var hatalar = u.Guncelle(Bilgi(ad: "Feyzi Tunç", tc: "11111111111"), Simdi, "ali");
        Assert.NotEmpty(hatalar);
        Assert.Equal("Kadri Uyar", u.AdSoyad);
        Assert.Equal(GecerliTc, u.TcKimlikNo);
    }

    [Fact]
    public void KB_U_08_ortaklik_degisince_gecmis_teslimat_degismez()
    {
        var u = Olustur(ortak: false);
        var t = Teslimat.Olustur(u, new TeslimatBilgisi(null, 1, 100m, 2m, null, UrunTuru.Kuru), Simdi, "kantar").Deger!;

        Assert.Empty(u.OrtakligaKabulEt("0001", new DateOnly(2026, 12, 11), Simdi, "yonetici"));

        Assert.True(u.OrtakMi);
        Assert.False(t.UreticiOrtakMiydi);
    }
}

public class UreticiEkBilgiTestleri
{
    private static readonly DateTime Simdi = new(2026, 12, 11, 10, 0, 0);

    private static UreticiBilgisi Bilgi(string? iban = null) =>
        new(UreticiTestleri.GecerliTc, "Kadri Uyar", null, null, iban);

    [Theory]
    [InlineData("TR330006100519786457841326", true)]
    [InlineData("tr33 0006 1005 1978 6457 8413 26", true)]  // boşluk ve küçük harf
    [InlineData("TR340006100519786457841326", false)]      // kontrol basamağı yanlış
    [InlineData("TR33000610051978645784132", false)]       // 25 karakter
    [InlineData("DE89370400440532013000", false)]          // geçerli ama Türkiye değil
    [InlineData("TR33000610051978645784132A", false)]
    public void KB_U_10_iban_denetimi(string iban, bool beklenen)
    {
        Assert.Equal(beklenen, Iban.GecerliMi(iban));
        var s = Uretici.Olustur(Bilgi(iban), Simdi);
        Assert.Equal(beklenen, s.BasariliMi);
        if (beklenen)
            Assert.Equal("TR330006100519786457841326", s.Deger!.Iban);
    }

    [Fact]
    public void KB_U_10_iban_istege_baglidir_ve_uretilen_ornekler_gecerlidir()
    {
        Assert.Null(Uretici.Olustur(Bilgi("  "), Simdi).Deger!.Iban);
        for (var i = 1; i <= 50; i++)
            Assert.True(Iban.GecerliMi(Iban.KontrolBasamaklariniEkle($"0001{i:D18}")));
    }

    [Fact]
    public void KB_UG_08_personel_iban_degistirince_iz_kalir_ilk_kayitta_kalmaz()
    {
        var u = Uretici.Olustur(Bilgi(Ornek.GecerliIban), Simdi).Deger!;
        Assert.Null(u.IbanDegisimZamani);

        var yeni = Iban.KontrolBasamaklariniEkle("0001" + new string('7', 18));
        Assert.Empty(u.Guncelle(Bilgi(yeni), Simdi.AddDays(1), "ali"));
        Assert.Equal(yeni, u.Iban);
        Assert.Equal("ali", u.IbanDegistiren);
        Assert.Equal(Simdi.AddDays(1), u.IbanDegisimZamani);

        // IBAN aynı kalırsa iz değişmez.
        Assert.Empty(u.Guncelle(Bilgi(yeni), Simdi.AddDays(2), "veli"));
        Assert.Equal("ali", u.IbanDegistiren);
    }

    [Fact]
    public void KB_UG_08_uretici_ibanini_degistirebilir_bos_ve_gecersiz_olamaz()
    {
        var u = Uretici.Olustur(Bilgi(Ornek.GecerliIban), Simdi).Deger!;
        Assert.NotEmpty(u.IbaniKendisiDegistir("  ", Simdi));
        Assert.NotEmpty(u.IbaniKendisiDegistir("TR340006100519786457841326", Simdi));
        Assert.NotEmpty(u.IbaniKendisiDegistir(Ornek.GecerliIban, Simdi)); // aynı IBAN
        Assert.Equal(Ornek.GecerliIban, u.Iban);
        Assert.Null(u.IbanDegistiren);

        var yeni = Iban.KontrolBasamaklariniEkle("0001" + new string('3', 18));
        Assert.Empty(u.IbaniKendisiDegistir(Iban.Bicimle(yeni), Simdi));
        Assert.Equal(yeni, u.Iban);
        Assert.Equal(Uretici.UreticininKendisi, u.IbanDegistiren);
    }
}
