using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Testler;

/// <summary>Üretici girişi (KK-037, KB-UG). Özetleme yerine basit bir dönüşüm kullanılır; özetin kendisi arayüz katmanındadır.</summary>
public class UreticiGirisTestleri
{
    private static readonly DateTime Simdi = new(2026, 12, 20, 10, 0, 0);
    private static string Ozet(string s) => "#" + s;

    /// <summary>Parolası "parola123" olan üretici.</summary>
    private static Uretici Etkin(bool ortak = false, string ortakNo = "0013")
    {
        var u = UreticiTestleri.Olustur(ortak, ortakNo);
        u.GirisKoduVer(Ozet("KOD"), Simdi, "ali");
        Assert.Empty(u.IlkParolayiBelirle(true, "parola123", "parola123", Ozet, Simdi));
        return u;
    }

    [Fact]
    public void KB_UG_03_hesap_durumu_kod_verilince_ve_suresi_gecince_degisir()
    {
        var u = UreticiTestleri.Olustur();
        Assert.Equal(UreticiHesapDurumu.Yok, u.HesapDurumu(Simdi));

        u.GirisKoduVer(Ozet("KOD"), Simdi, "ali");
        Assert.Equal(UreticiHesapDurumu.KodVerildi, u.HesapDurumu(Simdi.AddDays(UreticiGirisKurallari.KodGecerlilikGunu)));
        Assert.Equal(UreticiHesapDurumu.KodSuresiDoldu, u.HesapDurumu(Simdi.AddDays(UreticiGirisKurallari.KodGecerlilikGunu).AddMinutes(1)));
        Assert.Equal("ali", u.GirisKoduVeren);
    }

    [Fact]
    public void KB_UG_03_yeni_kod_parolayi_gecersiz_kilar_ve_oturumu_kapatir()
    {
        var u = Etkin();
        var damga = u.OturumDamgasi;
        u.GirisKoduVer(Ozet("YENI"), Simdi.AddDays(1), "veli");
        Assert.Null(u.ParolaOzeti);
        Assert.NotEqual(damga, u.OturumDamgasi);
        Assert.NotNull(u.GirisDene(false, null, parolaDogru: true, Simdi.AddDays(1)));
    }

    [Fact]
    public void KB_UG_03_kod_alfabesinde_karistirilan_karakter_yok_ve_kod_duzenlenir()
    {
        foreach (var c in "01ILOB8")
            Assert.DoesNotContain(c, UreticiGirisKurallari.KodAlfabesi);

        var r = new Random(1);
        var kod = UreticiGirisKurallari.KodUret(r.Next);
        Assert.Equal(UreticiGirisKurallari.KodUzunlugu, kod.Length);
        Assert.All(kod, c => Assert.Contains(c, UreticiGirisKurallari.KodAlfabesi));
        Assert.Equal(kod, UreticiGirisKurallari.KoduDuzenle(" " + UreticiGirisKurallari.KoduBicimle(kod).ToLowerInvariant() + " "));
    }

    [Fact]
    public void KB_UG_04_ilk_giriste_kodla_parola_belirlenir_kod_silinir()
    {
        var u = UreticiTestleri.Olustur();
        u.GirisKoduVer(Ozet("KOD"), Simdi, "ali");
        var damga = u.OturumDamgasi;

        Assert.Empty(u.IlkParolayiBelirle(true, "parola123", "parola123", Ozet, Simdi.AddHours(1)));
        Assert.Equal("#parola123", u.ParolaOzeti);
        Assert.Null(u.GirisKoduOzeti);
        Assert.Equal(UreticiHesapDurumu.Etkin, u.HesapDurumu(Simdi));
        Assert.Equal(Simdi.AddHours(1), u.SonGirisZamani);
        Assert.NotEqual(damga, u.OturumDamgasi);

        // Kod bir kez kullanılır.
        Assert.NotEmpty(u.IlkParolayiBelirle(true, "baskaparola", "baskaparola", Ozet, Simdi.AddHours(2)));
        Assert.Equal("#parola123", u.ParolaOzeti);
    }

    [Theory]
    [InlineData(false, "parola123", "parola123", 0)]  // kod yanlış
    [InlineData(true, "kisa", "kisa", 0)]             // 8 karakterden kısa
    [InlineData(true, "parola123", "parola124", 0)]   // tekrar farklı
    [InlineData(true, "parola123", "parola123", 8)]   // kodun süresi dolmuş
    public void KB_UG_04_hatali_ilk_giriste_hicbir_sey_degismez(bool kodDogru, string yeni, string tekrar, int gunSonra)
    {
        var u = UreticiTestleri.Olustur();
        u.GirisKoduVer(Ozet("KOD"), Simdi, "ali");
        Assert.NotEmpty(u.IlkParolayiBelirle(kodDogru, yeni, tekrar, Ozet, Simdi.AddDays(gunSonra)));
        Assert.Null(u.ParolaOzeti);
        Assert.NotNull(u.GirisKoduOzeti);
    }

    [Theory]
    [InlineData(false, null, true, true)]
    [InlineData(false, null, false, false)]  // parola yanlış
    [InlineData(true, "0013", true, false)]  // ortak olmayan "ortağım" seçti
    public void KB_UG_02_ortak_olmayan_tc_ve_parolayla_girer(bool ortakSecildi, string? ortakNo, bool parolaDogru, bool girer)
    {
        var u = Etkin(ortak: false);
        Assert.Equal(girer, u.GirisDene(ortakSecildi, ortakNo, parolaDogru, Simdi) is null);
    }

    [Theory]
    [InlineData(true, "0013", true, true)]
    [InlineData(true, "13", true, true)]      // baştaki sıfırlar önemsenmez
    [InlineData(true, " 0013 ", true, true)]
    [InlineData(true, "0014", true, false)]   // numara yanlış
    [InlineData(true, null, true, false)]     // numara yazılmadı
    [InlineData(false, null, true, false)]    // ortak "ortak değilim" seçti
    [InlineData(true, "0013", false, false)]  // parola yanlış
    public void KB_UG_02_ortak_tc_ortak_no_ve_parolayla_girer(bool ortakSecildi, string? ortakNo, bool parolaDogru, bool girer)
    {
        var u = Etkin(ortak: true, ortakNo: "0013");
        var hata = u.GirisDene(ortakSecildi, ortakNo, parolaDogru, Simdi);
        Assert.Equal(girer, hata is null);
        if (!girer)
            Assert.Equal(UreticiGirisKurallari.GirisHatasi, hata!.Mesaj); // hangi bilginin yanlış olduğu söylenmez
    }

    [Fact]
    public void KB_UG_02_parolasi_belirlenmemis_uretici_giremez()
    {
        var u = UreticiTestleri.Olustur();
        Assert.NotNull(u.GirisDene(false, null, parolaDogru: true, Simdi));
        u.GirisKoduVer(Ozet("KOD"), Simdi, "ali");
        Assert.NotNull(u.GirisDene(false, null, parolaDogru: true, Simdi));
    }

    [Fact]
    public void KB_UG_05_bes_hatali_denemede_kilitlenir_sure_bitince_acilir()
    {
        var u = Etkin();
        for (var i = 1; i < UreticiGirisKurallari.AzamiHataliDeneme; i++)
            Assert.Equal(UreticiGirisKurallari.GirisHatasi, u.GirisDene(false, null, false, Simdi)!.Mesaj);

        var kilit = u.GirisDene(false, null, false, Simdi)!;
        Assert.Contains("Çok sayıda hatalı deneme", kilit.Mesaj);
        Assert.True(u.KilitliMi(Simdi));

        // Kilitliyken doğru parola da kabul edilmez.
        Assert.NotNull(u.GirisDene(false, null, true, Simdi.AddMinutes(UreticiGirisKurallari.KilitDakikasi - 1)));
        // Süre bitince girer ve sayaç sıfırlanır.
        Assert.Null(u.GirisDene(false, null, true, Simdi.AddMinutes(UreticiGirisKurallari.KilitDakikasi)));
        Assert.Equal(0, u.HataliGirisSayisi);
    }

    [Fact]
    public void KB_UG_05_basarili_giris_sayaci_sifirlar_ve_kod_denemeleri_de_sayilir()
    {
        var u = Etkin();
        u.GirisDene(false, null, false, Simdi);
        u.GirisDene(false, null, false, Simdi);
        Assert.Null(u.GirisDene(false, null, true, Simdi));
        Assert.Equal(0, u.HataliGirisSayisi);

        var k = UreticiTestleri.Olustur();
        k.GirisKoduVer(Ozet("KOD"), Simdi, "ali");
        for (var i = 0; i < UreticiGirisKurallari.AzamiHataliDeneme; i++)
            k.IlkParolayiBelirle(false, "parola123", "parola123", Ozet, Simdi);
        Assert.True(k.KilitliMi(Simdi));
        Assert.NotEmpty(k.IlkParolayiBelirle(true, "parola123", "parola123", Ozet, Simdi)); // kilitliyken doğru kod da olmaz
    }

    [Fact]
    public void KB_UG_09_parola_degisikligi_kurali_ve_oturum_damgasi()
    {
        var u = Etkin();
        var damga = u.OturumDamgasi;
        Assert.NotEmpty(u.ParolaDegistir(false, "yanlis", "yeniparola1", "yeniparola1", Ozet));
        Assert.NotEmpty(u.ParolaDegistir(true, "parola123", "parola123", "parola123", Ozet)); // aynı parola
        Assert.Equal(damga, u.OturumDamgasi);

        Assert.Empty(u.ParolaDegistir(true, "parola123", "yeniparola1", "yeniparola1", Ozet));
        Assert.Equal("#yeniparola1", u.ParolaOzeti);
        Assert.NotEqual(damga, u.OturumDamgasi);
    }
}
