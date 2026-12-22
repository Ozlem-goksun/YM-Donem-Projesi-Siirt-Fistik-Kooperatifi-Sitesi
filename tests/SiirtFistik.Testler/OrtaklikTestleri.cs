using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Testler;

/// <summary>Elle girilen ortak numarası ve ortaklıktan çıkış (KK-038, KB-U-12).</summary>
public class OrtaklikTestleri
{
    private static readonly DateTime Simdi = new(2026, 12, 11, 10, 0, 0);
    private static readonly DateOnly Bugun = DateOnly.FromDateTime(Simdi);

    private static Uretici Yeni() => Uretici.Olustur(UreticiTestleri.Bilgi(), Simdi).Deger!;

    /// <summary>2020-03-01'de 0001 numarasıyla ortak olmuş üretici.</summary>
    private static Uretici Ortak() => UreticiTestleri.Olustur(ortak: true, ortakNo: "0001");

    [Theory]
    [InlineData("13", "0013")]
    [InlineData(" 7 ", "0007")]
    [InlineData("12345", "12345")]
    [InlineData("s-12/a", "S-12/A")]
    public void KB_U_12_elle_girilen_numara_duzenlenir(string girilen, string beklenen)
    {
        var u = Yeni();
        Assert.Empty(u.OrtakligaKabulEt(girilen, Bugun, Simdi, "yonetici", []));
        Assert.Equal(beklenen, u.OrtakNo);
    }

    [Theory]
    [InlineData("12 34")]
    [InlineData("12.34")]
    [InlineData("123456789012345678901")] // 21 karakter
    public void KB_U_12_gecersiz_numara_verilmez(string girilen)
    {
        var u = Yeni();
        Assert.Contains(u.OrtakligaKabulEt(girilen, Bugun, Simdi, "yonetici", []), h => h.Alan == nameof(Uretici.OrtakNo));
        Assert.False(u.OrtakMi);
    }

    [Theory]
    [InlineData("0013")]
    [InlineData("13")] // baştaki sıfırlar önemsenmez
    public void KB_U_12_baska_ureticiye_verilmis_numara_verilmez(string girilen)
    {
        var u = Yeni();
        var hatalar = u.OrtakligaKabulEt(girilen, Bugun, Simdi, "yonetici", ["0001", "0013"]);
        Assert.Contains(hatalar, h => h.Alan == nameof(Uretici.OrtakNo));
        Assert.False(u.OrtakMi);
    }

    [Fact]
    public void KB_U_12_cikista_uretici_ortak_degil_olur_numara_eski_numara_olur()
    {
        var u = Ortak();
        Assert.Empty(u.OrtakliktanCikar(Bugun, OrtaklikBitisNedeni.Cikma, "  dilekçe  ", Simdi, "yonetici"));
        Assert.False(u.OrtakMi);
        Assert.Null(u.OrtakNo);
        Assert.Equal("0001", u.EskiOrtakNo);
        Assert.Equal(Bugun, u.OrtaklikBitisTarihi);
        Assert.Equal(OrtaklikBitisNedeni.Cikma, u.OrtaklikBitisNedeni);
        Assert.Equal("dilekçe", u.OrtaklikBitisAciklamasi);
        Assert.Equal("yonetici", u.OrtakliktanCikaran);
    }

    [Fact]
    public void KB_U_12_ortak_olmayan_cikarilamaz()
    {
        var u = Yeni();
        Assert.NotEmpty(u.OrtakliktanCikar(Bugun, OrtaklikBitisNedeni.Cikma, null, Simdi, "yonetici"));
        Assert.Null(u.OrtaklikBitisTarihi);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("2026-12-12")] // ileri tarih
    [InlineData("2020-02-29")] // kabulden (2020-03-01) önce
    public void KB_U_12_bitis_tarihi_zorunlu_ileri_ve_kabulden_once_olamaz(string? tarih)
    {
        var u = Ortak();
        DateOnly? t = tarih is null ? null : DateOnly.ParseExact(tarih, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        Assert.Contains(u.OrtakliktanCikar(t, OrtaklikBitisNedeni.Cikma, null, Simdi, "yonetici"), h => h.Alan == nameof(Uretici.OrtaklikBitisTarihi));
        Assert.True(u.OrtakMi);
        Assert.Equal("0001", u.OrtakNo);
    }

    [Fact]
    public void KB_U_12_neden_zorunlu_cikarilmada_aciklama_zorunlu()
    {
        var u = Ortak();
        Assert.Contains(u.OrtakliktanCikar(Bugun, null, null, Simdi, "yonetici"), h => h.Alan == nameof(Uretici.OrtaklikBitisNedeni));
        Assert.Contains(u.OrtakliktanCikar(Bugun, (OrtaklikBitisNedeni)9, null, Simdi, "yonetici"), h => h.Alan == nameof(Uretici.OrtaklikBitisNedeni));
        Assert.Contains(u.OrtakliktanCikar(Bugun, OrtaklikBitisNedeni.Cikarilma, " ", Simdi, "yonetici"), h => h.Alan == nameof(Uretici.OrtaklikBitisAciklamasi));
        Assert.Contains(u.OrtakliktanCikar(Bugun, OrtaklikBitisNedeni.Olum, new string('x', 201), Simdi, "yonetici"), h => h.Alan == nameof(Uretici.OrtaklikBitisAciklamasi));
        Assert.True(u.OrtakMi);
        Assert.Empty(u.OrtakliktanCikar(Bugun, OrtaklikBitisNedeni.Olum, null, Simdi, "yonetici"));
    }

    [Fact]
    public void KB_U_12_yeniden_kabulde_kendi_eski_numarasi_verilebilir_bitis_bilgisi_temizlenir()
    {
        var u = Ortak();
        Assert.Empty(u.OrtakliktanCikar(new DateOnly(2024, 1, 1), OrtaklikBitisNedeni.Cikma, null, Simdi, "yonetici"));

        // Kullanılmış numaralar listesinde kendi eski numarası da olsa verilebilir.
        Assert.Empty(u.OrtakligaKabulEt("1", Bugun, Simdi, "yonetici2", ["0001", "0002"]));
        Assert.True(u.OrtakMi);
        Assert.Equal("0001", u.OrtakNo);
        Assert.Null(u.OrtaklikBitisTarihi);
        Assert.Null(u.OrtaklikBitisNedeni);
        Assert.Equal("yonetici2", u.OrtakligaKabulEden);
    }

    [Fact]
    public void KB_U_12_yeniden_kabul_onceki_bitisten_once_olamaz()
    {
        var u = Ortak();
        Assert.Empty(u.OrtakliktanCikar(new DateOnly(2024, 1, 1), OrtaklikBitisNedeni.Cikma, null, Simdi, "yonetici"));
        Assert.Contains(u.OrtakligaKabulEt("0001", new DateOnly(2023, 12, 31), Simdi, "yonetici", []), h => h.Alan == nameof(Uretici.OrtaklikTarihi));
        Assert.False(u.OrtakMi);
    }

    [Fact]
    public void KB_U_12_cikan_uretici_ortak_olarak_giremez_ortak_degil_olarak_girer()
    {
        static string Ozet(string s) => "#" + s;
        var u = Ortak();
        u.GirisKoduVer(Ozet("KOD"), Simdi, "ali");
        Assert.Empty(u.IlkParolayiBelirle(true, "parola123", "parola123", Ozet, Simdi));
        Assert.Empty(u.OrtakliktanCikar(Bugun, OrtaklikBitisNedeni.Cikma, null, Simdi, "yonetici"));

        Assert.NotNull(u.GirisDene(true, "0001", parolaDogru: true, Simdi));
        Assert.Null(u.GirisDene(false, null, parolaDogru: true, Simdi));
    }
}
