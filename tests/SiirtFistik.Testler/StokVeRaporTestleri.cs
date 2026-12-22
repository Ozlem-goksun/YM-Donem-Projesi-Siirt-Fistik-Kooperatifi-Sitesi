using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Raporlar;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Testler;

public class StokTestleri
{
    private static readonly StokKalemi KuruA = new(UrunTuru.Kuru, KaliteSinifi.A);

    private static List<StokHareketi> Girisler(params Teslimat[] t) => t.Select(x => Depo.TeslimatGirisi(x, Ornek.Simdi, "eksper")).ToList();

    [Fact]
    public void KB_DP_01_kalitesi_belirlenen_teslimat_esas_agirlikla_kalemine_girer()
    {
        var u = Ornek.Uretici();
        var h = Girisler(Ornek.Kaliteli(u, UrunTuru.Kuru, 100m, nem: 9m), Ornek.Kaliteli(u, UrunTuru.Ham, 50m, nem: 30m));
        var d = Depo.Durum(h);

        Assert.Equal(98m, d[KuruA]);
        Assert.Equal(50m, d[StokKalemi.Ham]);
        Assert.Equal(0m, d[new(UrunTuru.Kuru, KaliteSinifi.C)]);
        Assert.Throws<InvalidOperationException>(() => Depo.TeslimatGirisi(Ornek.Tartim(u, UrunTuru.Kuru, 1m), Ornek.Simdi, "x"));
    }

    [Fact]
    public void KB_DP_02_satis_alici_ister_stoku_asamaz()
    {
        var d = Depo.Durum(Girisler(Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Kuru, 100m)));

        Assert.Contains(Depo.Satis(d, KuruA, 10m, " ", Ornek.Simdi, "depo").Hatalar, h => h.Alan == "Alici");
        Assert.Contains(Depo.Satis(d, null, 10m, "Firma", Ornek.Simdi, "depo").Hatalar, h => h.Alan == "Kalem");
        Assert.Contains(Depo.Satis(d, KuruA, 100.01m, "Firma", Ornek.Simdi, "depo").Hatalar, h => h.Alan == "Kg");
        Assert.Contains(Depo.Satis(d, KuruA, 0m, "Firma", Ornek.Simdi, "depo").Hatalar, h => h.Alan == "Kg");

        var s = Depo.Satis(d, KuruA, 100m, "Firma", Ornek.Simdi, "depo");
        Assert.True(s.BasariliMi);
        Assert.Equal(-100m, s.Deger!.Kg);
        Assert.Equal(StokHareketTuru.Satis, s.Deger.Tur);
    }

    [Fact]
    public void KB_DP_03_isleme_ham_cikar_kuru_girer()
    {
        var h = Girisler(Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Ham, 1000m, nem: 30m));

        var s = Depo.Isleme(Depo.Durum(h), IslemTuru.Soyma, 400m, 180m, KaliteSinifi.B, Ornek.Simdi, "tesis");
        Assert.True(s.BasariliMi);
        Assert.Equal(45m, s.Deger!.RandimanYuzde);
        var sonra = Depo.Durum([.. h, s.Deger.Cikis, s.Deger.Giris]);
        Assert.Equal(600m, sonra[StokKalemi.Ham]);
        Assert.Equal(180m, sonra[new(UrunTuru.Kuru, KaliteSinifi.B)]);
    }

    [Fact]
    public void KB_DP_03_isleme_kurallari()
    {
        var d = Depo.Durum(Girisler(Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Ham, 100m, nem: 30m)));

        Assert.Contains(Depo.Isleme(d, IslemTuru.Soyma, 100.01m, 50m, KaliteSinifi.A, Ornek.Simdi, "t").Hatalar, h => h.Alan == "GirdiKg");
        Assert.Contains(Depo.Isleme(d, IslemTuru.Soyma, 50m, 50.01m, KaliteSinifi.A, Ornek.Simdi, "t").Hatalar, h => h.Alan == "CiktiKg");
        Assert.Contains(Depo.Isleme(d, IslemTuru.Soyma, 50m, 20m, null, Ornek.Simdi, "t").Hatalar, h => h.Alan == "Sinif");
        Assert.True(Depo.Isleme(d, IslemTuru.Soyma, 100m, 100m, KaliteSinifi.C, Ornek.Simdi, "t").BasariliMi);
        Assert.Contains(Depo.Isleme(d, null, 50m, 20m, KaliteSinifi.A, Ornek.Simdi, "t").Hatalar, h => h.Alan == "Tur");
    }

    [Fact]
    public void KB_DP_05_kavurma_sinifi_korur_kirma_ice_gecirir()
    {
        var h = Girisler(Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Kuru, 100m));

        var kav = Depo.Isleme(Depo.Durum(h), IslemTuru.Kavurma, 60m, 58m, KaliteSinifi.A, Ornek.Simdi, "tesis");
        Assert.True(kav.BasariliMi);
        h.AddRange([kav.Deger!.Cikis, kav.Deger.Giris]);
        var kir = Depo.Isleme(Depo.Durum(h), IslemTuru.Kirma, 40m, 20m, KaliteSinifi.A, Ornek.Simdi, "tesis");
        Assert.True(kir.BasariliMi);
        Assert.Equal(50m, kir.Deger!.RandimanYuzde);
        h.AddRange([kir.Deger.Cikis, kir.Deger.Giris]);

        var d = Depo.Durum(h);
        Assert.Equal(0m, d[KuruA]);
        Assert.Equal(58m, d[StokKalemi.Kavrulmus(KaliteSinifi.A)]);
        Assert.Equal(20m, d[StokKalemi.Ic]);
        Assert.Equal("Kavrulmuş fıstık · A", StokKalemi.Kavrulmus(KaliteSinifi.A).Ad);
        Assert.Equal("Fıstık içi", StokKalemi.Ic.Ad);
    }

    [Fact]
    public void KB_DP_05_kavurma_ve_kirma_kurallari()
    {
        var d = Depo.Durum(Girisler(Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Kuru, 50m)));

        // Girdi kullanılabilir stoğu, çıktı girdiyi aşamaz; işlenen sınıfta stok yoksa işlenemez.
        Assert.Contains(Depo.Isleme(d, IslemTuru.Kavurma, 50.5m, 40m, KaliteSinifi.A, Ornek.Simdi, "t").Hatalar, h => h.Alan == "GirdiKg");
        Assert.Contains(Depo.Isleme(d, IslemTuru.Kirma, 20m, 21m, KaliteSinifi.A, Ornek.Simdi, "t").Hatalar, h => h.Alan == "CiktiKg");
        Assert.Contains(Depo.Isleme(d, IslemTuru.Kavurma, 10m, 9m, KaliteSinifi.B, Ornek.Simdi, "t").Hatalar, h => h.Alan == "GirdiKg");
        Assert.Contains(Depo.Isleme(d, IslemTuru.Kirma, 10m, 5m, null, Ornek.Simdi, "t").Hatalar, h => h.Alan == "Sinif");

        // Kavrulmuş ve iç teslimat kalemi değildir; dönem raporunun kalite dağılımında yer almaz.
        Assert.DoesNotContain(StokKalemi.Ic, StokKalemi.Alim);
        Assert.Contains(StokKalemi.Ic, StokKalemi.Hepsi);
    }

    [Fact]
    public void KB_DP_04_stok_hic_eksiye_dusmez()
    {
        var u = Ornek.Uretici();
        var h = Girisler(Ornek.Kaliteli(u, UrunTuru.Ham, 100m, nem: 30m), Ornek.Kaliteli(u, UrunTuru.Kuru, 50m));
        var r = new Random(7);
        for (var i = 0; i < 300; i++)
        {
            var d = Depo.Durum(h);
            var kalem = StokKalemi.Hepsi[r.Next(4)];
            if (r.Next(2) == 0)
            {
                if (Depo.Satis(d, kalem, r.Next(1, 80), "Firma", Ornek.Simdi, "d") is { BasariliMi: true } s) h.Add(s.Deger!);
            }
            else if (Depo.Isleme(d, IslemTuru.Soyma, r.Next(1, 80), r.Next(1, 80), KaliteSinifi.A, Ornek.Simdi, "t") is { BasariliMi: true } s)
            {
                h.Add(s.Deger!.Cikis);
                h.Add(s.Deger.Giris);
            }
            Assert.All(Depo.Durum(h).Values, kg => Assert.True(kg >= 0));
        }
    }

    [Fact]
    public void KB_T_19_iptal_girisi_geri_alir_stok_yetmiyorsa_iptal_olmaz()
    {
        var t = Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Kuru, 30m);
        var h = Girisler(t);

        var geri = Depo.TeslimatIptali(t, Depo.Durum(h), Ornek.Simdi, "k");
        Assert.True(geri.BasariliMi);
        Assert.Equal(0m, Depo.Durum([.. h, geri.Deger!])[KuruA]);

        h.Add(Depo.Satis(Depo.Durum(h), KuruA, 1m, "Firma", Ornek.Simdi, "d").Deger!);
        Assert.False(Depo.TeslimatIptali(t, Depo.Durum(h), Ornek.Simdi, "k").BasariliMi);
    }
}

public class RaporTestleri
{
    [Fact]
    public void KB_R_01_donem_raporu_alim_ve_kalite_dagilimi()
    {
        var u = Ornek.Uretici();
        var t = new[]
        {
            Ornek.Kaliteli(u, UrunTuru.Kuru, 100m, citlak: 85m, zaman: new(2026, 12, 1, 10, 0, 0)),
            Ornek.Kaliteli(u, UrunTuru.Kuru, 40m, citlak: 65m, zaman: new(2026, 12, 3, 23, 59, 0)),
            Ornek.Kaliteli(u, UrunTuru.Ham, 70m, nem: 30m, zaman: new(2026, 12, 2, 9, 0, 0)),
            Ornek.Tartim(u, UrunTuru.Kuru, 20m, new(2026, 12, 2, 9, 0, 0)),
            Ornek.Kaliteli(u, UrunTuru.Kuru, 999m, zaman: new(2026, 12, 4, 0, 0, 0)), // aralık dışı
        };

        var r = DonemRaporu.Hesapla(new(2026, 12, 1), new(2026, 12, 3), t, []);

        Assert.Equal(4, r.Alim.TeslimatSayisi);
        Assert.Equal(100m, r.KaliteDagilimi[new(UrunTuru.Kuru, KaliteSinifi.A)]);
        Assert.Equal(40m, r.KaliteDagilimi[new(UrunTuru.Kuru, KaliteSinifi.B)]);
        Assert.Equal(70m, r.KaliteDagilimi[StokKalemi.Ham]);
        Assert.Equal(1, r.KaliteBekleyenSayisi);
        Assert.Throws<ArgumentException>(() => DonemRaporu.Hesapla(new(2026, 12, 3), new(2026, 12, 1), t, []));
    }

    [Fact]
    public void KB_R_02_donem_raporu_onayli_listeleri_toplar()
    {
        var u = Ornek.Uretici();
        var onayli = Ornek.Hazirla([Ornek.Kaliteli(u, UrunTuru.Kuru, 10m)]).Liste!;
        onayli.Onayla(Ornek.Simdi, "mudur");
        var bekleyen = Ornek.Hazirla([Ornek.Kaliteli(u, UrunTuru.Kuru, 5m)]).Liste!;

        var r = DonemRaporu.Hesapla(Ornek.Bugun, Ornek.Bugun, [], [onayli, bekleyen]);
        Assert.Equal(1, r.Odemeler.ListeSayisi);
        Assert.Equal(10_000m, r.Odemeler.Hakedis);
        Assert.Equal(9_680m, r.Odemeler.Net);
        Assert.Equal(20m, r.Odemeler.BorsaTescil);
    }

    [Fact]
    public void KB_R_03_borsa_tescil_listesi_odeme_listesiyle_kurusu_kurusuna_ayni()
    {
        var u = Ornek.Uretici();
        var fiyat = Ornek.FiyatBul(Ornek.Fiyat());
        var t = new[] { Ornek.Kaliteli(u, UrunTuru.Kuru, 0.33m), Ornek.Kaliteli(u, UrunTuru.Kuru, 0.33m), Ornek.Kaliteli(u, UrunTuru.Ham, 1.27m, nem: 30m) };
        var iptal = Ornek.Kaliteli(u, UrunTuru.Kuru, 5m);
        iptal.IptalEt("hata", Ornek.Simdi, "k");
        var dunku = Ornek.Kaliteli(u, UrunTuru.Kuru, 5m, zaman: Ornek.Simdi.AddDays(-1)); // fiyatı yok

        var once = BorsaTescilListesi.Hazirla(Ornek.Bugun.AddDays(-1), Ornek.Bugun, [.. t, iptal, dunku], fiyat, Ornek.Kesinti);
        Assert.Equal(3, once.Count);

        var liste = OdemeListesi.Hazirla(t, [], fiyat, Ornek.Kesinti, Ornek.Simdi, "muhasebe").Liste!;
        var sonra = BorsaTescilListesi.Hazirla(Ornek.Bugun, Ornek.Bugun, t, _ => null, Ornek.Kesinti); // dondurulmuş fiyat
        Assert.Equal(liste.Satirlar.Sum(s => s.BorsaTescil), sonra.Sum(s => s.TescilUcreti));
        Assert.Equal(once.Sum(s => s.TescilUcreti), sonra.Sum(s => s.TescilUcreti));
    }
}
