using SiirtFistik.Cekirdek.Duyurular;
using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Testler;

public class DuyuruTestleri
{
    private static readonly DateTime Simdi = new(2026, 12, 11, 10, 0, 0);

    private static Duyuru Olustur(string baslik = "Alım başladı", DateTime? zaman = null) =>
        Duyuru.Olustur(new DuyuruBilgisi(baslik, "Metin"), zaman ?? Simdi, "personel").Deger!;

    [Theory]
    [InlineData(null, "Metin", nameof(DuyuruBilgisi.Baslik))]
    [InlineData("  ", "Metin", nameof(DuyuruBilgisi.Baslik))]
    [InlineData("Başlık", null, nameof(DuyuruBilgisi.Metin))]
    [InlineData("Başlık", " ", nameof(DuyuruBilgisi.Metin))]
    public void KB_D_01_baslik_ve_metin_zorunlu(string? baslik, string? metin, string alan) =>
        Assert.Contains(Duyuru.Olustur(new(baslik, metin), Simdi, "p").Hatalar, h => h.Alan == alan);

    [Fact]
    public void KB_D_01_uzunluk_sinirlari()
    {
        Assert.True(Duyuru.Olustur(new(new string('a', 150), new string('b', 4000)), Simdi, "p").BasariliMi);
        Assert.False(Duyuru.Olustur(new(new string('a', 151), "b"), Simdi, "p").BasariliMi);
        Assert.False(Duyuru.Olustur(new("a", new string('b', 4001)), Simdi, "p").BasariliMi);
    }

    [Fact]
    public void KB_D_02_yeni_duyuru_hemen_yayinda_ve_yazani_saklanir()
    {
        var d = Olustur();
        Assert.True(d.YayindaMi);
        Assert.Equal(Simdi, d.YayinZamani);
        Assert.Equal("personel", d.Yazan);
    }

    [Fact]
    public void KB_D_03_yalnizca_yayindakiler_sitede_gorunur()
    {
        var acik = Olustur("açık");
        var kapali = Olustur("kapalı");
        kapali.YayindanKaldir();

        var gorunen = new[] { acik, kapali }.AsQueryable().SitedeGorunenler().ToList();

        Assert.Equal([acik], gorunen);

        kapali.Yayinla();
        Assert.Equal(2, new[] { acik, kapali }.AsQueryable().SitedeGorunenler().Count());
    }

    [Fact]
    public void KB_D_04_en_yeni_ustte()
    {
        var eski = Olustur("eski", Simdi.AddDays(-2));
        var yeni = Olustur("yeni", Simdi);
        var orta = Olustur("orta", Simdi.AddDays(-1));

        var sira = new[] { eski, yeni, orta }.AsQueryable().SitedeGorunenler().Select(d => d.Baslik).ToList();

        Assert.Equal(["yeni", "orta", "eski"], sira);
    }

    [Fact]
    public void KB_D_05_hatali_guncellemede_degismez_ve_yayin_zamani_korunur()
    {
        var d = Olustur("İlk", Simdi.AddDays(-3));
        Assert.NotEmpty(d.Guncelle(new("", "yeni metin")));
        Assert.Equal("İlk", d.Baslik);

        Assert.Empty(d.Guncelle(new("Düzeltilmiş", "yeni metin")));
        Assert.Equal("Düzeltilmiş", d.Baslik);
        Assert.Equal(Simdi.AddDays(-3), d.YayinZamani);
    }

    [Fact]
    public void KB_D_08_arsivlenen_duyuru_yayindan_kalkar_ve_sitede_gorunmez()
    {
        var acik = Olustur("açık");
        var arsiv = Olustur("arşiv");

        arsiv.Arsivle();

        Assert.True(arsiv.ArsivdeMi);
        Assert.False(arsiv.YayindaMi);
        Assert.Equal([acik], new[] { acik, arsiv }.AsQueryable().SitedeGorunenler().ToList());
    }

    [Fact]
    public void KB_D_08_arsivdeki_duyuru_dogrudan_yayimlanamaz()
    {
        var d = Olustur();
        d.Arsivle();

        Assert.Throws<InvalidOperationException>(d.Yayinla);
        Assert.False(d.YayindaMi);
    }

    [Fact]
    public void KB_D_08_arsivden_cikan_duyuru_yayinda_degil_olarak_doner_ve_yayimlanabilir()
    {
        var d = Olustur("Alım takvimi", Simdi.AddDays(-5));
        d.Arsivle();

        d.ArsivdenCikar();

        Assert.False(d.ArsivdeMi);
        Assert.False(d.YayindaMi);
        Assert.Equal("Alım takvimi", d.Baslik);
        Assert.Equal(Simdi.AddDays(-5), d.YayinZamani);

        d.Yayinla();
        Assert.True(d.YayindaMi);
    }

    [Fact]
    public void Paragraflar_bos_satirla_ayrilir()
    {
        var d = Duyuru.Olustur(new("B", "Birinci.\r\n\r\nİkinci\nsatır devam.\n\n\n"), Simdi, "p").Deger!;
        Assert.Equal(["Birinci.", "İkinci\nsatır devam."], d.Paragraflar());
    }
}

public class TcUreticiTestleri
{
    [Theory]
    [InlineData("123456789", "12345678950")]
    [InlineData("222222222", "22222222220")]
    public void Kontrol_basamaklari_dogru_eklenir(string dokuz, string beklenen) =>
        Assert.Equal(beklenen, TcKimlikNo.KontrolBasamaklariniEkle(dokuz));

    [Fact]
    public void Uretilen_numaralar_gecerli()
    {
        for (var i = 1; i <= 200; i++)
            Assert.True(TcKimlikNo.GecerliMi(TcKimlikNo.KontrolBasamaklariniEkle($"9{i:D8}")));
    }
}
