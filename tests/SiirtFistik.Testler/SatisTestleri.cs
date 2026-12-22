using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Testler;

/// <summary>Satış için ortak örnekler (KK-040). Kimlikler veritabanında atanır; burada yansımayla verilir.</summary>
internal static class SatisOrnek
{
    public static readonly StokKalemi KuruA = new(UrunTuru.Kuru, KaliteSinifi.A);
    public static readonly StokKalemi KuruB = new(UrunTuru.Kuru, KaliteSinifi.B);
    public static readonly SatisAyarlari Ayarlar = new(); // paketler 250 g, 500 g, 1 kg; koliler 10, 25 kg; kargo 150 ₺
    private static int _sonId = 1000;

    public static T Kimlik<T>(T nesne) where T : class
    {
        typeof(T).GetProperty("Id")!.SetValue(nesne, Interlocked.Increment(ref _sonId));
        return nesne;
    }

    /// <summary>Kuru A teslimat girişleri (kg'lar sırayla, her biri bir saat arayla).</summary>
    public static List<StokHareketi> Girisler(params decimal[] kglar)
    {
        var u = Ornek.Uretici();
        return kglar.Select((kg, i) =>
        {
            var t = Kimlik(Ornek.Kaliteli(u, UrunTuru.Kuru, kg, zaman: Ornek.Simdi.AddHours(-10 + i)));
            return Kimlik(Depo.TeslimatGirisi(t, Ornek.Simdi.AddHours(-10 + i), "eksper"));
        }).ToList();
    }

    public static Parti Parti(List<StokHareketi> hareketler, params StokHareketi[] secilen)
    {
        var s = Cekirdek.Stok.Parti.Olustur(KuruA, secilen.Select(h => h.Id).ToList(), hareketler,
            Depo.Durum(hareketler).GetValueOrDefault(KuruA), Ornek.Simdi, "personel");
        Assert.True(s.BasariliMi, string.Join(", ", s.Hatalar.Select(h => h.Mesaj)));
        return Kimlik(s.Deger!);
    }

    public static SatisUrunu Urun(StokKalemi kalem, decimal perakende = 1400m, decimal toptan = 1200m) =>
        Kimlik(SatisUrunu.Olustur(kalem, perakende, toptan, true, null, Ornek.Simdi, "yonetici").Deger!);

    public static Musteri Musteri(MusteriTuru tur = MusteriTuru.Bireysel, bool onayli = false)
    {
        var b = tur == MusteriTuru.Bireysel
            ? new MusteriBilgisi(tur, "Ayten Kılınç", "ayten@ornek.com", "0532 111 22 33", "parola123", "parola123")
            : new MusteriBilgisi(tur, "Mahir Sezer", "satin@kuruyemis.com", "04842223344", "parola123", "parola123",
                "Sezer Kuruyemiş Ltd.", "1234567890", "Siirt");
        var m = Kimlik(Cekirdek.Satis.Musteri.Kaydet(b, false, p => "#" + p, Ornek.Simdi).Deger!);
        if (onayli)
            Assert.Empty(m.FirmaOnayla(Ornek.Simdi, "yonetici"));
        return m;
    }

    /// <summary>Tek satırlık istek: <paramref name="adet"/> tane <paramref name="paketKg"/>'lık paket (varsayılan 1 kg).</summary>
    public static SiparisIstegi Istek(SatisUrunu u, int? adet, decimal paketKg = 1m, TeslimSekli teslim = TeslimSekli.GelAl, string? adres = null) =>
        new([(u.Id, paketKg, adet)], teslim, "Ayten Kılınç", "05321112233", adres, null);

    public static SatisStoku Stok(IEnumerable<Parti> partiler, IEnumerable<StokHareketi> hareketler, params Siparis[] siparisler) =>
        new(partiler,
            siparisler.Where(s => s.Durum != SiparisDurumu.Iptal)
                .SelectMany(s => s.Satirlar.SelectMany(x => x.Tahsisler.Select(t => new TahsisBilgisi(t.Parti, t.Kg, s.DepodanCiktiMi)))),
            Depo.Durum(hareketler));
}

public class MusteriTestleri
{
    private static MusteriBilgisi Bireysel(string? eposta = "ayten@ornek.com", string? telefon = "05321112233", string? parola = "parola123") =>
        new(MusteriTuru.Bireysel, "Ayten Kılınç", eposta, telefon, parola, parola);

    [Fact]
    public void KB_M_01_bireysel_musteri_kaydi_eposta_kucuk_harfe_cevrilir()
    {
        var s = Musteri.Kaydet(Bireysel(eposta: "  Ayten@Ornek.COM "), false, p => "#" + p, Ornek.Simdi);
        Assert.True(s.BasariliMi);
        Assert.Equal("ayten@ornek.com", s.Deger!.Eposta);
        Assert.Null(s.Deger.FirmaDurumu);
        Assert.False(s.Deger.ToptanAlabilirMi);
        Assert.Equal("#parola123", s.Deger.ParolaOzeti);
    }

    [Theory]
    [InlineData("ayten", "05321112233", "parola123", "Eposta")]
    [InlineData("ayten@ornek", "05321112233", "parola123", "Eposta")]
    [InlineData("ayten@ornek.com", "12345", "parola123", "Telefon")]
    [InlineData("ayten@ornek.com", "05321112233", "kisa", "Parola")]
    public void KB_M_01_gecersiz_kayit_bilgisi_alanina_gore_reddedilir(string eposta, string telefon, string parola, string alan)
    {
        var s = Musteri.Kaydet(Bireysel(eposta, telefon, parola), false, p => p, Ornek.Simdi);
        Assert.False(s.BasariliMi);
        Assert.Contains(s.Hatalar, h => h.Alan == alan);
    }

    [Fact]
    public void KB_M_01_ayni_eposta_ile_ikinci_hesap_acilmaz()
    {
        var s = Musteri.Kaydet(Bireysel(), epostaKullanimda: true, p => p, Ornek.Simdi);
        Assert.Contains(s.Hatalar, h => h.Alan == "Eposta");
    }

    [Fact]
    public void KB_M_02_firma_kaydi_vergi_bilgisi_ister_ve_onay_bekler()
    {
        var eksik = Musteri.Kaydet(new MusteriBilgisi(MusteriTuru.Firma, "Mahir Sezer", "a@b.com", "05321112233", "parola123", "parola123",
            null, "12345", null), false, p => p, Ornek.Simdi);
        Assert.Contains(eksik.Hatalar, h => h.Alan == "FirmaUnvani");
        Assert.Contains(eksik.Hatalar, h => h.Alan == "VergiNo");
        Assert.Contains(eksik.Hatalar, h => h.Alan == "VergiDairesi");

        var m = SatisOrnek.Musteri(MusteriTuru.Firma);
        Assert.Equal(FirmaDurumu.Bekliyor, m.FirmaDurumu);
        Assert.False(m.ToptanAlabilirMi);
    }

    [Fact]
    public void KB_M_03_onaylanan_firma_toptan_alabilir_reddedilen_alamaz()
    {
        var onay = SatisOrnek.Musteri(MusteriTuru.Firma);
        Assert.Empty(onay.FirmaOnayla(Ornek.Simdi, "yonetici"));
        Assert.True(onay.ToptanAlabilirMi);

        var ret = SatisOrnek.Musteri(MusteriTuru.Firma);
        Assert.Contains(ret.FirmaReddet(" ", Ornek.Simdi, "yonetici"), h => h.Alan == "Gerekce");
        Assert.Empty(ret.FirmaReddet("Vergi no doğrulanamadı", Ornek.Simdi, "yonetici"));
        Assert.Equal(FirmaDurumu.Reddedildi, ret.FirmaDurumu);
        Assert.False(ret.ToptanAlabilirMi);

        Assert.NotEmpty(SatisOrnek.Musteri().FirmaOnayla(Ornek.Simdi, "yonetici"));
    }

    [Fact]
    public void KB_M_04_bes_hatali_denemede_giris_kilitlenir_mesaj_genel_kalir()
    {
        var m = SatisOrnek.Musteri();
        for (var i = 0; i < 4; i++)
            Assert.Equal(Musteri.GirisHatasi, m.GirisDene(false, Ornek.Simdi)!.Mesaj);
        Assert.NotEqual(Musteri.GirisHatasi, m.GirisDene(false, Ornek.Simdi)!.Mesaj);
        Assert.True(m.KilitliMi(Ornek.Simdi.AddMinutes(10)));
        Assert.NotNull(m.GirisDene(true, Ornek.Simdi.AddMinutes(10)));
        Assert.Null(m.GirisDene(true, Ornek.Simdi.AddMinutes(16)));
    }

    [Fact]
    public void KB_M_06_parola_degisince_oturum_damgasi_yenilenir()
    {
        var m = SatisOrnek.Musteri();
        var damga = m.OturumDamgasi;
        Assert.NotEmpty(m.ParolaDegistir(false, "yanlis", "yeniparola1", "yeniparola1", p => p));
        Assert.Equal(damga, m.OturumDamgasi);
        Assert.Empty(m.ParolaDegistir(true, "parola123", "yeniparola1", "yeniparola1", p => "#" + p));
        Assert.NotEqual(damga, m.OturumDamgasi);
        Assert.Equal("#yeniparola1", m.ParolaOzeti);
    }
}

public class PartiTestleri
{
    [Fact]
    public void KB_PT_01_parti_secilen_girislerden_olusur_ayni_giris_iki_partiye_girmez()
    {
        var h = SatisOrnek.Girisler(40m, 60m, 30m);
        var p = SatisOrnek.Parti(h, h[0], h[1]);
        Assert.Equal(100m, p.Kg);
        Assert.Equal(Ornek.Simdi.Year, p.HasatYili);
        Assert.StartsWith($"P{p.HasatYili}-", p.No);

        var adaylar = Parti.Adaylar(SatisOrnek.KuruA, h);
        Assert.Equal(new[] { h[2] }, adaylar);
        var tekrar = Parti.Olustur(SatisOrnek.KuruA, [h[0].Id], h, 1000m, Ornek.Simdi, "personel");
        Assert.False(tekrar.BasariliMi);
    }

    [Fact]
    public void KB_PT_01_baska_kalemin_ya_da_iptal_edilen_teslimatin_girisi_partiye_alinmaz()
    {
        var u = Ornek.Uretici();
        var ham = SatisOrnek.Kimlik(Ornek.Kaliteli(u, UrunTuru.Ham, 50m, nem: 30m));
        var iptal = SatisOrnek.Kimlik(Ornek.Kaliteli(u, UrunTuru.Kuru, 20m));
        var h = new List<StokHareketi>
        {
            SatisOrnek.Kimlik(Depo.TeslimatGirisi(ham, Ornek.Simdi, "e")),
            SatisOrnek.Kimlik(Depo.TeslimatGirisi(iptal, Ornek.Simdi, "e")),
        };
        h.Add(SatisOrnek.Kimlik(Depo.TeslimatIptali(iptal, Depo.Durum(h), Ornek.Simdi, "k").Deger!));

        Assert.Empty(Parti.Adaylar(SatisOrnek.KuruA, h));
        Assert.False(Parti.Olustur(SatisOrnek.KuruA, [h[0].Id], h, 1000m, Ornek.Simdi, "p").BasariliMi);
        Assert.False(Parti.Olustur(null, [h[0].Id], h, 1000m, Ornek.Simdi, "p").BasariliMi);
        Assert.False(Parti.Olustur(SatisOrnek.KuruA, [], h, 1000m, Ornek.Simdi, "p").BasariliMi);
    }

    [Fact]
    public void KB_PT_02_parti_kullanilabilir_stoktan_buyuk_olamaz()
    {
        var h = SatisOrnek.Girisler(40m, 60m);
        h.Add(Depo.Satis(Depo.Durum(h), SatisOrnek.KuruA, 30m, "Firma", Ornek.Simdi, "d").Deger!);

        var s = Parti.Olustur(SatisOrnek.KuruA, [h[0].Id, h[1].Id], h, Depo.Durum(h)[SatisOrnek.KuruA], Ornek.Simdi, "p");
        Assert.False(s.BasariliMi);
        Assert.True(Parti.Olustur(SatisOrnek.KuruA, [h[1].Id], h, Depo.Durum(h)[SatisOrnek.KuruA], Ornek.Simdi, "p").BasariliMi);
    }

    [Fact]
    public void KB_PT_02_partideki_fistik_elle_satisa_ve_iptale_kullanilamaz()
    {
        var h = SatisOrnek.Girisler(40m, 60m);
        var p = SatisOrnek.Parti(h, h[1]);
        var stok = SatisOrnek.Stok([p], h);

        Assert.Equal(40m, stok.KullanilabilirDepo[SatisOrnek.KuruA]);
        Assert.Equal(60m, stok.Satilabilir(SatisOrnek.KuruA));
        Assert.False(Depo.Satis(stok.KullanilabilirDepo, SatisOrnek.KuruA, 41m, "Firma", Ornek.Simdi, "d").BasariliMi);
        Assert.True(Depo.Satis(stok.KullanilabilirDepo, SatisOrnek.KuruA, 40m, "Firma", Ornek.Simdi, "d").BasariliMi);

        var teslimat = Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Kuru, 60m);
        var iptal = Depo.TeslimatIptali(teslimat, stok.KullanilabilirDepo, Ornek.Simdi, "k", partideMi: true);
        Assert.False(iptal.BasariliMi);
        Assert.Contains("partisine", iptal.Hatalar[0].Mesaj);
    }

    [Fact]
    public void KB_PT_03_siparis_satiri_hangi_partiden_geldigini_tasir()
    {
        var h = SatisOrnek.Girisler(10m, 10m);
        var p1 = SatisOrnek.Parti(h, h[0]);
        var p2 = SatisOrnek.Parti(h, h[1]);
        var u = SatisOrnek.Urun(SatisOrnek.KuruA);
        var s = Siparis.Olustur(SatisOrnek.Musteri(), SatisOrnek.Istek(u, 15), [u], SatisOrnek.Stok([p1, p2], h), SatisOrnek.Ayarlar, Ornek.Simdi).Deger!;

        Assert.Equal(new[] { (p1, 10m), (p2, 5m) }, s.Satirlar[0].Tahsisler.Select(t => (t.Parti, t.Kg)));
    }
}

public class SiparisTestleri
{
    private static (SatisUrunu Urun, SatisStoku Stok, List<StokHareketi> Hareketler, List<Parti> Partiler) Hazirla(params decimal[] kglar)
    {
        var h = SatisOrnek.Girisler(kglar);
        var partiler = h.Select(x => SatisOrnek.Parti(h, x)).ToList();
        var u = SatisOrnek.Urun(SatisOrnek.KuruA);
        return (u, SatisOrnek.Stok(partiler, h), h, partiler);
    }

    private static Sonuc<Siparis> Ver(Musteri m, SiparisIstegi ist, SatisUrunu u, SatisStoku stok) =>
        Siparis.Olustur(m, ist, [u], stok, SatisOrnek.Ayarlar, Ornek.Simdi);

    private static SiparisIstegi Coklu(SatisUrunu u, params (decimal PaketKg, int? Adet)[] satirlar) =>
        new(satirlar.Select(s => (u.Id, s.PaketKg, s.Adet)).ToList(), TeslimSekli.GelAl, "Ayten Kılınç", "05321112233", null, null);

    [Fact]
    public void KB_SA_01_satis_urunu_adi_grubu_ve_fiyat_kurallari()
    {
        var u = SatisOrnek.Urun(SatisOrnek.KuruA);
        Assert.Equal("Çiğ kabuklu fıstık · A sınıfı", u.Ad);
        Assert.Equal("Çiğ kabuklu", u.Grup);
        Assert.Equal("Kavrulmuş fıstık · B sınıfı", SatisOrnek.Urun(StokKalemi.Kavrulmus(KaliteSinifi.B)).Ad);
        Assert.Equal("Fıstık içi", SatisOrnek.Urun(StokKalemi.Ic).Ad);

        Assert.Contains(SatisUrunu.Olustur(SatisOrnek.KuruB, 1000m, 1100m, true, null, Ornek.Simdi, "y").Hatalar, h => h.Alan == "ToptanTlKg");
        Assert.False(SatisUrunu.Olustur(SatisOrnek.KuruB, 0m, 0m, true, null, Ornek.Simdi, "y").BasariliMi);
        Assert.False(SatisUrunu.Olustur(SatisOrnek.KuruB, 1000.555m, 900m, true, null, Ornek.Simdi, "y").BasariliMi);
    }

    [Fact]
    public void KB_SA_01_paket_fiyati_kg_carpi_kilo_fiyati_kurusa_yuvarlanir()
    {
        var u = SatisOrnek.Urun(SatisOrnek.KuruA, perakende: 1455.55m, toptan: 1250m);
        Assert.Equal(363.89m, u.PaketFiyati(0.25m, false));
        Assert.Equal(727.78m, u.PaketFiyati(0.5m, false));
        Assert.Equal(12500m, u.PaketFiyati(10m, true));
    }

    [Theory]
    [InlineData(0.25, false, "250 g")]
    [InlineData(0.5, false, "500 g")]
    [InlineData(1, false, "1 kg")]
    [InlineData(10, true, "10 kg koli")]
    [InlineData(2.5, false, "2,5 kg")]
    public void KB_SA_01_paket_adi(decimal kg, bool koli, string beklenen) =>
        Assert.Equal(beklenen, SatisAyarlari.PaketAdiYaz(kg, koli));

    [Fact]
    public void KB_SA_02_gecerli_paketler_satira_donusur()
    {
        var (u, stok, _, _) = Hazirla(20m);
        var s = Ver(SatisOrnek.Musteri(), Coklu(u, (1m, 2), (0.25m, 4), (0.5m, null), (0.5m, 0)), u, stok);
        Assert.True(s.BasariliMi, string.Join(", ", s.Hatalar.Select(h => h.Mesaj)));
        var sp = s.Deger!;
        Assert.Equal(2, sp.Satirlar.Count);
        Assert.Equal((0.25m, 4, 1m, 350m, 1400m), (sp.Satirlar[0].PaketKg, sp.Satirlar[0].Adet, sp.Satirlar[0].Kg, sp.Satirlar[0].PaketFiyatiTl, sp.Satirlar[0].TutarTl));
        Assert.Equal((1m, 2, 2m, 2800m), (sp.Satirlar[1].PaketKg, sp.Satirlar[1].Adet, sp.Satirlar[1].Kg, sp.Satirlar[1].TutarTl));
        Assert.Equal("250 g", sp.Satirlar[0].PaketAdi);
        Assert.Equal(3m, sp.ToplamKg);
        Assert.Equal(4200m, sp.AraToplamTl);
        Assert.False(sp.ToptanMi);
    }

    [Theory]
    [InlineData(0.3, 1, "satılmıyor")]
    [InlineData(1, -1, "eksi")]
    [InlineData(1, 1000, "en fazla")]
    public void KB_SA_02_gecersiz_paket_ya_da_adet_alanina_yazilir(decimal paketKg, int adet, string mesaj)
    {
        var (u, stok, _, _) = Hazirla(20m);
        var s = Ver(SatisOrnek.Musteri(), SatisOrnek.Istek(u, adet, paketKg), u, stok);
        Assert.Contains(s.Hatalar, h => h.Alan == Siparis.AdetAlani(u.Id, paketKg) && h.Mesaj.Contains(mesaj));
    }

    [Fact]
    public void KB_SA_02_alan_adi_urun_ve_gram_tasir()
    {
        Assert.Equal("Adet[7-250]", Siparis.AdetAlani(7, 0.25m));
        Assert.Equal("Adet[7-10000]", Siparis.AdetAlani(7, 10m));
        Assert.Equal("Urun[7]", Siparis.UrunAlani(7));
    }

    [Fact]
    public void KB_SA_02_bos_siparis_ayni_paket_iki_kez_ve_satista_olmayan_urun_reddedilir()
    {
        var (u, stok, _, _) = Hazirla(20m);
        var m = SatisOrnek.Musteri();
        Assert.Contains(Ver(m, SatisOrnek.Istek(u, 0), u, stok).Hatalar, h => h.Mesaj.Contains("En az bir"));
        Assert.Contains(Ver(m, Coklu(u, (1m, 1), (1m, 2)), u, stok).Hatalar, h => h.Mesaj.Contains("iki kez"));

        Assert.Empty(u.Guncelle(1400m, 1200m, false, null, Ornek.Simdi, "y"));
        Assert.Contains(Ver(m, SatisOrnek.Istek(u, 1), u, stok).Hatalar, h => h.Mesaj.Contains("satışta değil"));
    }

    [Fact]
    public void KB_SA_02_bir_urunun_butun_paketleri_satilabilir_stogu_asamaz()
    {
        var (u, stok, h, p) = Hazirla(5m);
        var m = SatisOrnek.Musteri();
        Assert.True(Ver(m, Coklu(u, (1m, 4), (0.5m, 2)), u, stok).BasariliMi);
        var s = Ver(m, Coklu(u, (1m, 4), (0.5m, 3)), u, SatisOrnek.Stok(p, h));
        Assert.Contains(s.Hatalar, x => x.Alan == Siparis.UrunAlani(u.Id) && x.Mesaj.Contains("satılabilir miktar 5"));
    }

    [Theory]
    [InlineData(MusteriTuru.Bireysel, false)]
    [InlineData(MusteriTuru.Firma, false)]
    public void KB_SA_03_koli_yalnizca_onayli_firmaya_satilir(MusteriTuru tur, bool onayli)
    {
        var (u, stok, _, _) = Hazirla(30m);
        var s = Ver(SatisOrnek.Musteri(tur, onayli), SatisOrnek.Istek(u, 1, 10m), u, stok);
        Assert.Contains(s.Hatalar, h => h.Alan == Siparis.AdetAlani(u.Id, 10m) && h.Mesaj.Contains("onaylı firma"));
    }

    [Fact]
    public void KB_SA_03_onayli_firma_koliyi_toptan_paketi_perakende_fiyatla_alir()
    {
        var (u, stok, _, _) = Hazirla(30m);
        var s = Ver(SatisOrnek.Musteri(MusteriTuru.Firma, onayli: true), Coklu(u, (10m, 2), (1m, 3)), u, stok).Deger!;

        Assert.True(s.ToptanMi);
        var paket = s.Satirlar.Single(x => x.PaketKg == 1m);
        var koli = s.Satirlar.Single(x => x.PaketKg == 10m);
        Assert.False(paket.KoliMi);
        Assert.Equal(1400m, paket.BirimFiyatTlKg);
        Assert.True(koli.KoliMi);
        Assert.Equal("10 kg koli", koli.PaketAdi);
        Assert.Equal(1200m, koli.BirimFiyatTlKg);
        Assert.Equal(12000m, koli.PaketFiyatiTl);
        Assert.Equal(3 * 1400m + 2 * 12000m, s.AraToplamTl);

        var yalnizPaket = Ver(SatisOrnek.Musteri(MusteriTuru.Firma, onayli: true), SatisOrnek.Istek(u, 5), u, stok).Deger!;
        Assert.False(yalnizPaket.ToptanMi);
        Assert.Equal(1400m, yalnizPaket.Satirlar[0].BirimFiyatTlKg);
    }

    [Fact]
    public void KB_SA_03_ayarlardaki_paket_ve_koliler_denetlenir()
    {
        var a = new SatisAyarlari();
        Assert.Equal(new[] { 0.25m, 0.5m, 1m }, a.Paketler);
        Assert.Equal(new[] { 10m, 25m }, a.Koliler);
        Assert.True(a.KoliMi(25m));
        Assert.False(a.GecerliPaketMi(2m));
        a.Denetle();

        Assert.Throws<InvalidOperationException>(() => new SatisAyarlari { PerakendePaketleriKg = [0.5m, 12m] }.Denetle());
        Assert.Throws<InvalidOperationException>(() => new SatisAyarlari { PerakendePaketleriKg = [0m] }.Denetle());
        Assert.Throws<InvalidOperationException>(() => new SatisAyarlari { PerakendePaketleriKg = [0.2505m] }.Denetle());
        Assert.Throws<InvalidOperationException>(() => new SatisAyarlari { KargoUcretiTl = -1m }.Denetle());
    }

    [Fact]
    public void KB_SA_04_kargoda_adres_zorunlu_ve_ucret_eklenir_gel_alda_ucret_yok()
    {
        var (u, stok, _, _) = Hazirla(10m);
        var m = SatisOrnek.Musteri();
        Assert.Contains(Ver(m, SatisOrnek.Istek(u, 1, teslim: TeslimSekli.Kargo), u, stok).Hatalar, h => h.Alan == "Adres");

        var kargo = Ver(m, SatisOrnek.Istek(u, 1, teslim: TeslimSekli.Kargo, adres: "Siirt Merkez"), u, stok).Deger!;
        Assert.Equal(150m, kargo.KargoUcretiTl);
        Assert.Equal(1550m, kargo.ToplamTl);

        var gelal = Ver(m, SatisOrnek.Istek(u, 1, adres: "saklanmaz"), u, stok).Deger!;
        Assert.Equal(0m, gelal.KargoUcretiTl);
        Assert.Null(gelal.Adres);
    }

    [Fact]
    public void KB_SA_04_alici_telefon_ve_teslim_sekli_zorunlu()
    {
        var (u, stok, _, _) = Hazirla(10m);
        var ist = new SiparisIstegi([(u.Id, 1m, 1)], null, " ", "123", null, new string('n', 301));
        var s = Ver(SatisOrnek.Musteri(), ist, u, stok);
        Assert.Contains(s.Hatalar, h => h.Alan == "Teslim");
        Assert.Contains(s.Hatalar, h => h.Alan == "AliciAdi");
        Assert.Contains(s.Hatalar, h => h.Alan == "Telefon");
        Assert.Contains(s.Hatalar, h => h.Alan == "Not");
    }

    [Fact]
    public void KB_SA_05_siparis_partiden_ayrilir_ve_fiyat_donar()
    {
        var (u, _, h, p) = Hazirla(10m, 10m);
        var m = SatisOrnek.Musteri();
        var ilk = Ver(m, SatisOrnek.Istek(u, 12), u, SatisOrnek.Stok(p, h)).Deger!;
        Assert.Equal(new[] { (p[0], 10m), (p[1], 2m) }, ilk.Satirlar[0].Tahsisler.Select(t => (t.Parti, t.Kg)));

        var stok = SatisOrnek.Stok(p, h, ilk);
        Assert.Equal(8m, stok.Satilabilir(SatisOrnek.KuruA));
        Assert.Contains(Ver(m, SatisOrnek.Istek(u, 9), u, stok).Hatalar, x => x.Alan == Siparis.UrunAlani(u.Id));

        Assert.Empty(u.Guncelle(2000m, 1500m, true, null, Ornek.Simdi, "y"));
        Assert.Equal(1400m, ilk.Satirlar[0].BirimFiyatTlKg);
        Assert.Equal(1400m, ilk.Satirlar[0].PaketFiyatiTl);
    }

    [Fact]
    public void KB_SA_07_odeme_onayi_her_satir_icin_depodan_cikis_yazar()
    {
        var (u, stok, _, _) = Hazirla(20m);
        var s = Ver(SatisOrnek.Musteri(), Coklu(u, (1m, 2), (0.5m, 3)), u, stok).Deger!;
        var onay = s.OdemeyiOnayla(Ornek.Simdi, "personel");
        Assert.True(onay.BasariliMi);
        Assert.Equal(SiparisDurumu.Hazirlaniyor, s.Durum);
        Assert.Equal(new[] { -1.5m, -2m }, onay.Deger!.Select(x => x.Kg));
        Assert.All(onay.Deger!, x => Assert.Equal(StokHareketTuru.SiparisCikisi, x.Tur));
        Assert.False(s.OdemeyiOnayla(Ornek.Simdi, "personel").BasariliMi);
    }

    [Fact]
    public void KB_SA_08_durumlar_sirayla_ilerler()
    {
        var (u, stok, _, _) = Hazirla(20m);
        var m = SatisOrnek.Musteri();
        var kargo = Ver(m, SatisOrnek.Istek(u, 1, teslim: TeslimSekli.Kargo, adres: "Siirt"), u, stok).Deger!;
        Assert.NotEmpty(kargo.KargoyaVer(null, Ornek.Simdi, "p"));
        kargo.OdemeyiOnayla(Ornek.Simdi, "p");
        Assert.NotEmpty(kargo.TeslimeHazirla(Ornek.Simdi, "p"));
        Assert.NotEmpty(kargo.KargoyaVer(new string('x', 51), Ornek.Simdi, "p"));
        Assert.Empty(kargo.KargoyaVer("TK123", Ornek.Simdi, "p"));
        Assert.Empty(kargo.TeslimEt(Ornek.Simdi, "p"));
        Assert.Equal(SiparisDurumu.TeslimEdildi, kargo.Durum);

        var gelal = Ver(m, SatisOrnek.Istek(u, 1), u, stok).Deger!;
        gelal.OdemeyiOnayla(Ornek.Simdi, "p");
        Assert.NotEmpty(gelal.KargoyaVer(null, Ornek.Simdi, "p"));
        Assert.Empty(gelal.TeslimeHazirla(Ornek.Simdi, "p"));
        Assert.Empty(gelal.TeslimEt(Ornek.Simdi, "p"));
    }

    [Fact]
    public void KB_SA_09_iptal_yalnizca_odeme_beklenirken_ve_ayrilan_miktar_doner()
    {
        var (u, _, h, p) = Hazirla(10m);
        var s = Ver(SatisOrnek.Musteri(), SatisOrnek.Istek(u, 4), u, SatisOrnek.Stok(p, h)).Deger!;
        Assert.Equal(6m, SatisOrnek.Stok(p, h, s).Satilabilir(SatisOrnek.KuruA));

        Assert.Contains(s.IptalEt(" ", Ornek.Simdi, "personel", musteriMi: false), x => x.Alan == "Gerekce");
        Assert.Empty(s.IptalEt(null, Ornek.Simdi, "musteri", musteriMi: true));
        Assert.Equal(SiparisDurumu.Iptal, s.Durum);
        Assert.Equal(10m, SatisOrnek.Stok(p, h, s).Satilabilir(SatisOrnek.KuruA));
        Assert.NotEmpty(s.IptalEt("tekrar", Ornek.Simdi, "p", false));

        var odenmis = Ver(SatisOrnek.Musteri(), SatisOrnek.Istek(u, 1), u, SatisOrnek.Stok(p, h)).Deger!;
        odenmis.OdemeyiOnayla(Ornek.Simdi, "p");
        Assert.NotEmpty(odenmis.IptalEt("geç", Ornek.Simdi, "p", false));
    }
}
