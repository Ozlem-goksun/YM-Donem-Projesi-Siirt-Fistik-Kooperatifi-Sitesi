using SiirtFistik.Cekirdek.Fiyatlar;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Testler;

public class KesintiVeAvansTestleri
{
    [Fact]
    public void KB_A_01_kesintiler_ornegi()
    {
        var k = KesintiHesabi.Hesapla(10_000m, Ornek.Kesinti);
        Assert.Equal(200m, k.Stopaj);
        Assert.Equal(20m, k.BorsaTescil);
        Assert.Equal(100m, k.BagKur);
        Assert.Equal(320m, k.ToplamKesinti);
        Assert.Equal(9_680m, k.NetDeger);
    }

    [Fact]
    public void KB_A_01_her_kesinti_ayri_yuvarlanir()
    {
        var k = KesintiHesabi.Hesapla(333.33m, Ornek.Kesinti);
        Assert.Equal(6.67m, k.Stopaj);      // 6,6666
        Assert.Equal(0.67m, k.BorsaTescil); // 0,666666
        Assert.Equal(3.33m, k.BagKur);      // 3,3333
    }

    [Theory]
    [InlineData(9680, 0, 4840)]
    [InlineData(9680, 1000, 3840)]
    [InlineData(9680, 5000, 0)]   // sınır dolu: eksiye düşmez
    [InlineData(0.03, 0, 0.01)]   // 0,015 aşağı yuvarlanır
    [InlineData(0, 0, 0)]
    public void KB_A_02_verilebilecek_azami(double net, double acik, double beklenen) =>
        Assert.Equal((decimal)beklenen, Avans.VerilebilecekAzami((decimal)net, (decimal)acik, 50m));

    [Theory]
    [InlineData(null, false)]
    [InlineData(0d, false)]
    [InlineData(-1d, false)]
    [InlineData(100.001, false)]
    [InlineData(4840.01, false)]
    [InlineData(4840d, true)]
    [InlineData(0.01, true)]
    public void KB_A_02_avans_tutari_denetimi(double? tutar, bool gecerli) =>
        Assert.Equal(gecerli, Avans.Ver(1, (decimal?)tutar, null, 4840m, Ornek.Simdi, "yonetici").BasariliMi);

    [Fact]
    public void KB_A_03_odenmemis_urunu_olmayana_avans_verilemez()
    {
        var s = Avans.Ver(1, 10m, null, Avans.VerilebilecekAzami(0m, 0m, 50m), Ornek.Simdi, "yonetici");
        Assert.Contains("avans verilemez", s.Hatalar.Single().Mesaj);
    }

    [Fact]
    public void KB_A_04_avans_sonraki_listede_dusulur_ve_kapanir()
    {
        var u = Ornek.Uretici();
        var t = Ornek.Kaliteli(u, UrunTuru.Kuru, 10m); // 10 kg × 1.000 = 10.000 TL → net değer 9.680
        var a = Ornek.Avans(u, 4000m);

        var liste = Ornek.Hazirla([t], [a]).Liste!;
        var satir = liste.Satirlar.Single();
        Assert.Equal(4000m, satir.AvansMahsubu);
        Assert.Equal(5680m, satir.Net);
        Assert.Equal(AvansDurumu.Mahsupta, a.Durum);

        Assert.Empty(liste.Onayla(Ornek.Simdi, "mudur"));
        Assert.Equal(AvansDurumu.Kapandi, a.Durum);
    }

    [Fact]
    public void KB_A_04_liste_geri_cevrilirse_avans_yeniden_acik()
    {
        var u = Ornek.Uretici();
        var a = Ornek.Avans(u, 100m);
        var liste = Ornek.Hazirla([Ornek.Kaliteli(u, UrunTuru.Kuru, 10m)], [a]).Liste!;

        Assert.Empty(liste.GeriCevir("IBAN teyit edilecek", Ornek.Simdi, "mudur"));
        Assert.Equal(AvansDurumu.Acik, a.Durum);
        Assert.Null(a.OdemeListesi);
    }

    [Fact]
    public void KB_T_20_iptal_avansi_urun_degerinin_ustune_cikaracaksa_yapilamaz()
    {
        Assert.NotNull(Avans.TeslimatIptaliEngeli(iptalSonrasiOdenmemisNetDeger: 999.99m, acikAvans: 1000m));
        Assert.Null(Avans.TeslimatIptaliEngeli(1000m, 1000m));
        Assert.Null(Avans.TeslimatIptaliEngeli(0m, 0m));
    }
}

public class OdemeListesiTestleri
{
    [Fact]
    public void KB_O_01_uygun_teslimatlar_uretici_uretici_toplanir()
    {
        var ali = Ornek.Uretici("Ali");
        var veli = Ornek.Uretici("Veli");
        var bekleyen = Ornek.Tartim(ali, UrunTuru.Kuru, 50m); // kalitesi yok: alınmaz

        var s = Ornek.Hazirla([Ornek.Kaliteli(ali, UrunTuru.Kuru, 10m), Ornek.Kaliteli(ali, UrunTuru.Ham, 5m),
            Ornek.Kaliteli(veli, UrunTuru.Kuru, 1m), bekleyen]);

        Assert.Equal(["Ali", "Veli"], s.Liste!.Satirlar.Select(x => x.AdSoyad));
        Assert.Equal(2, s.Liste.Satirlar[0].TeslimatSayisi);
        Assert.Equal(TeslimatDurumu.Tartildi, bekleyen.Durum);
        Assert.Equal(OdemeListesiDurumu.Hazirlandi, s.Liste.Durum);
        Assert.Equal("muhasebe", s.Liste.Hazirlayan);
    }

    [Fact]
    public void KB_O_01_alinacak_teslimat_yoksa_liste_olusmaz() =>
        Assert.Null(Ornek.Hazirla([Ornek.Tartim(Ornek.Uretici(), UrunTuru.Kuru, 10m)]).Liste);

    [Fact]
    public void KB_O_02_satir_tutarlari()
    {
        var u = Ornek.Uretici();
        // Kuru: 1.000 kg, nem %9 → 980 kg A × 1.000 = 980.000. Ham: 500 kg × 400 = 200.000.
        var s = Ornek.Hazirla([Ornek.Kaliteli(u, UrunTuru.Kuru, 1000m, nem: 9m), Ornek.Kaliteli(u, UrunTuru.Ham, 500m, nem: 30m)]);
        var r = s.Liste!.Satirlar.Single();

        Assert.Equal(1480m, r.OdemeyeEsasKg);
        Assert.Equal(1_180_000m, r.Hakedis);
        Assert.Equal(23_600m, r.Stopaj);
        Assert.Equal(2_360m, r.BorsaTescil);
        Assert.Equal(11_800m, r.BagKur);
        Assert.Equal(0m, r.AvansMahsubu);
        Assert.Equal(1_142_240m, r.Net);
        Assert.Equal(Ornek.GecerliIban, r.Iban);
    }

    [Fact]
    public void KB_O_02_satir_kesintisi_teslimat_kesintilerinin_toplamidir()
    {
        var u = Ornek.Uretici();
        // Her biri 0,33 kg × 1.000 = 330 TL; Bağ-Kur 3,30 ama borsa 0,66 → toplamda yuvarlama farkı aranır.
        var t = Enumerable.Range(0, 3).Select(_ => Ornek.Kaliteli(u, UrunTuru.Kuru, 0.33m)).ToList();
        var r = Ornek.Hazirla(t).Liste!.Satirlar.Single();
        Assert.Equal(3 * KesintiHesabi.Hesapla(330m, Ornek.Kesinti).BorsaTescil, r.BorsaTescil);
    }

    [Fact]
    public void KB_O_03_ibansiz_uretici_ve_fiyatsiz_gun_atlanir()
    {
        var ibansiz = Ornek.Uretici("İbansız", iban: null);
        var u = Ornek.Uretici("Normal");
        var dunku = Ornek.Kaliteli(u, UrunTuru.Kuru, 5m, zaman: Ornek.Simdi.AddDays(-1)); // dünün fiyatı yok

        var s = Ornek.Hazirla([Ornek.Kaliteli(ibansiz, UrunTuru.Kuru, 5m), Ornek.Kaliteli(u, UrunTuru.Kuru, 5m), dunku]);

        Assert.Equal("Normal", s.Liste!.Satirlar.Single().AdSoyad);
        Assert.Equal("IBAN kayıtlı değil", s.Atlananlar.Single().Neden);
        Assert.Equal(1, s.FiyatiOlmayanTeslimatSayisi);
        Assert.Equal(TeslimatDurumu.KaliteBelirlendi, dunku.Durum);
    }

    [Fact]
    public void KB_O_04_acik_avansi_neti_asan_uretici_atlanir()
    {
        var u = Ornek.Uretici();
        var t = Ornek.Kaliteli(u, UrunTuru.Kuru, 1m); // 1.000 TL → net değer 968
        var s = Ornek.Hazirla([t], [Ornek.Avans(u, 968.01m)]);

        Assert.Null(s.Liste);
        Assert.Contains("avans", s.Atlananlar.Single().Neden);
        Assert.Equal(TeslimatDurumu.KaliteBelirlendi, t.Durum);
    }

    [Fact]
    public void KB_O_05_listedeki_teslimat_dondurulur_iptal_edilemez_ikinci_listeye_girmez()
    {
        var t = Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Kuru, 2m, citlak: 70m); // B: 900
        var liste = Ornek.Hazirla([t]).Liste!;

        Assert.Equal(TeslimatDurumu.OdemeListesinde, t.Durum);
        Assert.Equal(900m, t.BirimFiyatTlKg);
        Assert.Equal(1800m, t.HakedisTl);
        Assert.Same(liste, t.OdemeListesi);
        Assert.NotEmpty(t.IptalEt("deneme", Ornek.Simdi, "kantar"));
        Assert.Null(Ornek.Hazirla([t]).Liste);
    }

    [Fact]
    public void KB_O_06_hazirlayan_onaylayamaz_baska_yonetici_onaylar()
    {
        var t = Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Kuru, 2m);
        var liste = Ornek.Hazirla([t]).Liste!;

        Assert.NotEmpty(liste.Onayla(Ornek.Simdi, "MUHASEBE")); // büyük/küçük harf farkı aynı kişi
        Assert.Equal(TeslimatDurumu.OdemeListesinde, t.Durum);

        Assert.Empty(liste.Onayla(Ornek.Simdi, "mudur"));
        Assert.Equal(TeslimatDurumu.Odendi, t.Durum);
        Assert.Equal(OdemeListesiDurumu.Onaylandi, liste.Durum);
        Assert.Equal("mudur", liste.KararVeren);
        Assert.Equal(Ornek.Simdi, liste.KararZamani);
        Assert.NotEmpty(t.IptalEt("deneme", Ornek.Simdi, "kantar"));
    }

    [Fact]
    public void KB_O_07_geri_cevirmede_gerekce_zorunlu_teslimatlar_doner_satirlar_kalir()
    {
        var t = Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Kuru, 2m);
        var liste = Ornek.Hazirla([t]).Liste!;

        Assert.NotEmpty(liste.GeriCevir("  ", Ornek.Simdi, "mudur"));
        Assert.Empty(liste.GeriCevir("Tutarlar kontrol edilecek", Ornek.Simdi, "mudur"));

        Assert.Equal(OdemeListesiDurumu.GeriCevrildi, liste.Durum);
        Assert.Equal(TeslimatDurumu.KaliteBelirlendi, t.Durum);
        Assert.Null(t.HakedisTl);
        Assert.Null(t.OdemeListesi);
        Assert.Single(liste.Satirlar);
        Assert.NotNull(Ornek.Hazirla([t]).Liste); // yeniden listeye alınabilir
    }

    [Fact]
    public void KB_O_08_karar_verilmis_listede_yeniden_karar_verilemez()
    {
        var onayli = Ornek.Hazirla([Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Kuru, 2m)]).Liste!;
        onayli.Onayla(Ornek.Simdi, "mudur");
        Assert.NotEmpty(onayli.Onayla(Ornek.Simdi, "baska"));
        Assert.NotEmpty(onayli.GeriCevir("geç", Ornek.Simdi, "baska"));

        var geri = Ornek.Hazirla([Ornek.Kaliteli(Ornek.Uretici(), UrunTuru.Kuru, 2m)]).Liste!;
        geri.GeriCevir("hata", Ornek.Simdi, "mudur");
        Assert.NotEmpty(geri.Onayla(Ornek.Simdi, "mudur"));
    }

    [Fact]
    public void KB_O_09_onayli_liste_banka_csv()
    {
        var liste = Ornek.Hazirla([Ornek.Kaliteli(Ornek.Uretici("Seher Alpay"), UrunTuru.Kuru, 1.5m)]).Liste!;
        Assert.Throws<InvalidOperationException>(() => liste.BankaCsv());

        liste.Onayla(Ornek.Simdi, "mudur");
        var satirlar = liste.BankaCsv().Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("TCKimlikNo;AdSoyad;IBAN;Tutar", satirlar[0]);
        Assert.Equal($"{UreticiTestleri.GecerliTc};Seher Alpay;{Ornek.GecerliIban};1452.00", satirlar[1]); // 1.500 − 48
    }

    /// <summary>
    /// KB-O-10 değişmezi: rastgele işlem sıralarında (tartım, kalite, avans, listeleme, onay, geri çevirme, iptal)
    /// ödenen net + verilen tüm avans ≤ teslim edilen ve fiyatı belli ürünün net değeri; alacak hiçbir zaman eksi değil (KB-B-03).
    /// </summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void KB_O_10_odeme_ve_avans_urun_degerini_asmaz(int tohum)
    {
        var r = new Random(tohum);
        var u = Ornek.Uretici();
        var fiyat = Ornek.FiyatBul(Ornek.Fiyat());
        var teslimatlar = new List<Teslimat>();
        var avanslar = new List<Avans>();
        var listeler = new List<OdemeListesi>();

        for (var adim = 0; adim < 200; adim++)
        {
            switch (r.Next(7))
            {
                case 0:
                    teslimatlar.Add(Ornek.Tartim(u, r.Next(2) == 0 ? UrunTuru.Ham : UrunTuru.Kuru, r.Next(1, 2000)));
                    break;
                case 1:
                    foreach (var t in teslimatlar.Where(t => t.Durum == TeslimatDurumu.Tartildi).Take(1))
                        t.KaliteBelirle(r.Next(0, 14), t.UrunTuru == UrunTuru.Kuru ? r.Next(0, 101) : null, Ornek.Kalite, Ornek.Simdi, "e");
                    break;
                case 2:
                {
                    var b = Bakiye(teslimatlar, avanslar, listeler, fiyat);
                    var azami = Avans.VerilebilecekAzami(b.OdenmemisNetDeger, b.AcikAvans, Ornek.Kesinti.AvansAzamiYuzde);
                    var istenen = Math.Round((decimal)r.NextDouble() * (azami + 1000m), 2);
                    var s = Avans.Ver(u.Id, istenen, null, azami, Ornek.Simdi, "y");
                    if (s.BasariliMi) avanslar.Add(s.Deger!);
                    break;
                }
                case 3:
                    if (Ornek.Hazirla(teslimatlar, avanslar.Where(a => a.Durum == AvansDurumu.Acik), fiyat).Liste is { } yeni)
                        listeler.Add(yeni);
                    break;
                case 4:
                    foreach (var l in listeler.Where(l => l.Durum == OdemeListesiDurumu.Hazirlandi).Take(1)) l.Onayla(Ornek.Simdi, "mudur");
                    break;
                case 5:
                    foreach (var l in listeler.Where(l => l.Durum == OdemeListesiDurumu.Hazirlandi).Take(1)) l.GeriCevir("tekrar", Ornek.Simdi, "mudur");
                    break;
                case 6:
                {
                    // Sistem iptalden önce avans kuralını denetler (KB-T-20).
                    var aday = teslimatlar.Where(t => t.Durum is TeslimatDurumu.Tartildi or TeslimatDurumu.KaliteBelirlendi).ToList();
                    if (aday.Count == 0) break;
                    var t = aday[r.Next(aday.Count)];
                    var sonra = Bakiye(teslimatlar.Where(x => x != t), avanslar, listeler, fiyat);
                    if (Avans.TeslimatIptaliEngeli(sonra.OdenmemisNetDeger, sonra.AcikAvans) is null)
                        t.IptalEt("test", Ornek.Simdi, "k");
                    break;
                }
            }

            var deger = teslimatlar.Where(t => t.Durum != TeslimatDurumu.Iptal && t.OdemeyeEsasKg is not null)
                .Sum(t => KesintiHesabi.Hesapla(t.HakedisHesapla(t.BirimFiyatTlKg ?? fiyat(Ornek.Bugun)!.BirimFiyat(t.UrunTuru, t.Sinif)), Ornek.Kesinti).NetDeger);
            var odenen = listeler.Where(l => l.Durum == OdemeListesiDurumu.Onaylandi).SelectMany(l => l.Satirlar).Sum(s => s.Net);
            var verilenAvans = avanslar.Sum(a => a.Tutar);

            Assert.True(odenen + verilenAvans <= deger, $"Adım {adim}: ödenen {odenen} + avans {verilenAvans} > değer {deger}");
            Assert.True(Bakiye(teslimatlar, avanslar, listeler, fiyat).Alacak >= 0, $"Adım {adim}: alacak eksi");
        }
    }

    private static UreticiBakiyesi Bakiye(IEnumerable<Teslimat> t, IEnumerable<Avans> a, IEnumerable<OdemeListesi> l, Func<DateOnly, GunlukFiyat?> fiyat) =>
        UreticiBakiyesi.Hesapla(t, a, l.SelectMany(x => x.Satirlar.Select(s => (s, x.Durum))), fiyat, Ornek.Kesinti);
}

public class BakiyeTestleri
{
    [Fact]
    public void KB_B_02_bakiye_kalemleri()
    {
        var u = Ornek.Uretici();
        var fiyat = Ornek.FiyatBul(Ornek.Fiyat());

        var odenecek = Ornek.Kaliteli(u, UrunTuru.Kuru, 10m);    // 10.000 → net 9.680, ödenecek
        var listeye = Ornek.Kaliteli(u, UrunTuru.Kuru, 1m);      // 1.000 → net 968, listede
        var liste = OdemeListesi.Hazirla([listeye], [], fiyat, Ornek.Kesinti, Ornek.Simdi, "muhasebe").Liste!;
        var bekleyen = Ornek.Tartim(u, UrunTuru.Kuru, 3m);       // kalite bekliyor
        var fiyatsiz = Ornek.Kaliteli(u, UrunTuru.Kuru, 4m, zaman: Ornek.Simdi.AddDays(-2)); // fiyat bekliyor
        var avans = Ornek.Avans(u, 1000m);

        var b = UreticiBakiyesi.Hesapla([odenecek, listeye, bekleyen, fiyatsiz], [avans],
            liste.Satirlar.Select(s => (s, liste.Durum)), fiyat, Ornek.Kesinti);

        Assert.Equal(1, b.KaliteBekleyenSayisi);
        Assert.Equal(1, b.FiyatBekleyenSayisi);
        Assert.Equal(10_000m, b.OdenmemisHakedis);
        Assert.Equal(9_680m, b.OdenmemisNetDeger);
        Assert.Equal(1_000m, b.AcikAvans);
        Assert.Equal(8_680m, b.Alacak);
        Assert.Equal(968m, b.ListedeOdemeBekleyen);
        Assert.Equal(0m, b.OdenenNet);

        liste.Onayla(Ornek.Simdi, "mudur");
        var sonra = UreticiBakiyesi.Hesapla([odenecek, listeye], [avans], liste.Satirlar.Select(s => (s, liste.Durum)), fiyat, Ornek.Kesinti);
        Assert.Equal(968m, sonra.OdenenNet);
        Assert.Equal(1_000m, sonra.OdenenHakedis);
        Assert.Equal(32m, sonra.OdenenKesinti);
        Assert.Equal(0m, sonra.ListedeOdemeBekleyen);
    }
}
