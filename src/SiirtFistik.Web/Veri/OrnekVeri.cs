using SiirtFistik.Cekirdek.Duyurular;
using SiirtFistik.Cekirdek.Fiyatlar;
using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Cekirdek.Ureticiler;

namespace SiirtFistik.Web.Veri;

/// <summary>
/// Gösterim ve deneme için örnek veri. Kişiler, IBAN'lar ve fiyatlar hayalîdir.
/// Yalnızca "OrnekVeriYukle" ayarı açıksa (geliştirme ortamı) ve hiç üretici yokken çalışır.
/// Kayıtlar gerçek kullanımdaki gibi çekirdek kurallardan geçirilerek oluşturulur.
/// </summary>
public static class OrnekVeri
{
    /// <summary>Örnek verinin kaydedeni. Bu adla girilmiş fiyat ana sitede "örnek fiyat" diye gösterilir.</summary>
    public const string Kaydeden = "ornek-veri";
    private const string Eksper = "ornek-eksper";
    private const string OrnekYonetici = "ornek-yonetici";

    private static readonly (string Ad, string Koy, string? OrtakNo, string? Telefon, bool IbanVar)[] Ureticiler =
    [
        ("Şehmus Bağcı",    "Merkez",   "0001", "05321110001", true),
        ("Remziye Oral",    "Kurtalan", "0002", "05321110002", true),
        ("Halis Karabağ",   "Pervari",  "0003", null,          true),
        ("Cemile Tuncer",   "Baykan",   "0004", "05321110004", true),
        ("Selahattin Erol", "Şirvan",   "0005", "05321110005", true),
        ("Sabahat Gündoğdu", "Eruh",     "0006", null,          true),
        ("Fesih Özmen",     "Tillo",    "0007", "05321110007", true),
        ("Nesrin Tarhan",   "Merkez",   "0008", "05321110008", true),
        ("Bedirhan Akbulut", "Kurtalan", null,    "05321110009", true),
        ("Hayriye Sevim",   "Pervari",  null,    null,          false), // IBAN'ı yok: ödeme listesine alınmaz.
        ("Nurettin Bilgiç", "Baykan",   null,    "05321110011", true),
        ("Gülizar Ekinci",  "Şirvan",   null,    "05321110012", true),
    ];

    public static void Yukle(VeriTabani db, KaliteAyarlari kalite, KesintiAyarlari kesinti, OrnekFiyatAyarlari ornekFiyat,
        OrnekSatisFiyatAyarlari ornekSatis, DateTime simdi)
    {
        if (db.Ureticiler.Any())
            return;

        var rastgele = new Random(405); // Her seferinde aynı örnek veri.
        var bugun = DateOnly.FromDateTime(simdi);

        var ureticiler = Ureticiler.Select((u, i) =>
        {
            var tc = TcKimlikNo.KontrolBasamaklariniEkle($"9{i + 1:D8}");
            var iban = u.IbanVar ? Iban.KontrolBasamaklariniEkle($"000610{i + 1:D16}") : null;
            DateOnly? ortaklik = u.OrtakNo is null ? null : bugun.AddYears(-1 - i % 6).AddDays(-30 * i);
            var bilgi = new UreticiBilgisi(tc, u.Ad, u.Telefon, u.Koy, iban);
            var uretici = Uretici.Olustur(bilgi, simdi.AddDays(-30)).Deger
                   ?? throw new InvalidOperationException($"Örnek üretici geçersiz: {u.Ad}");
            // Ortaklığa kabul, gerçek kullanımdaki gibi ayrı bir yönetici işlemidir (KB-U-04).
            if (u.OrtakNo is not null && uretici.OrtakligaKabulEt(u.OrtakNo, ortaklik, simdi, OrnekYonetici).Count > 0)
                throw new InvalidOperationException($"Örnek ortak geçersiz: {u.Ad}");
            return uretici;
        }).ToList();
        db.Ureticiler.AddRange(ureticiler);
        db.SaveChanges();

        // Son 5 günün fiyatları (bugün dahil): ayardaki örnek fiyatlar (KK-030).
        var fiyatlar = new Dictionary<DateOnly, GunlukFiyat>();
        for (var gunFarki = 4; gunFarki >= 0; gunFarki--)
        {
            var gun = bugun.AddDays(-gunFarki);
            var f = GunlukFiyat.Olustur(gun, new FiyatBilgisi(ornekFiyat.HamTlKg, ornekFiyat.KuruTlKg, ornekFiyat.KuruBTlKg, ornekFiyat.KuruCTlKg),
                Enumerable.Min([gun.ToDateTime(new TimeOnly(7, 45)), simdi]), Kaydeden).Deger
                ?? throw new InvalidOperationException("OrnekFiyatlar ayarı günlük fiyat kurallarına uymuyor.");
            fiyatlar[gun] = f;
            db.GunlukFiyatlar.Add(f);
        }

        // Son 5 gün (bugün dahil), günde 4-7 tartım, 08:00'den başlayarak.
        var teslimatlar = new List<(Teslimat T, int GunFarki, int Sira)>();
        for (var gunFarki = 4; gunFarki >= 0; gunFarki--)
        {
            var gun = simdi.Date.AddDays(-gunFarki);
            var saat = gun.AddHours(8);
            var sira = 0;
            var adet = rastgele.Next(4, 8);

            for (var i = 0; i < adet; i++)
            {
                saat = saat.AddMinutes(rastgele.Next(20, 75));
                if (saat > simdi)
                    break;

                var uretici = ureticiler[rastgele.Next(ureticiler.Count)];
                var brut = Math.Round((decimal)(rastgele.Next(1500, 15000) / 10.0), 1);
                var cuval = (int)Math.Ceiling(brut / 50m);
                var dara = cuval * 0.25m; // Çuval başına 250 g (örnek değer).
                // Hasat döneminde teslimatların çoğu ham gelir (örnek oran, KK-029).
                var tur = rastgele.Next(5) < 3 ? UrunTuru.Ham : UrunTuru.Kuru;

                var t = Teslimat.Olustur(uretici, new TeslimatBilgisi(saat, ++sira, brut, dara, null, tur), simdi, Kaydeden).Deger!;
                db.Teslimatlar.Add(t);
                teslimatlar.Add((t, gunFarki, i));

                // Dünün ikinci tartımı: hatalı girilmiş, iptal edilip doğrusu girilmiş gibi.
                if (gunFarki == 1 && i == 1)
                {
                    t.IptalEt("Dara yanlış girildi, yeniden tartıldı.", saat.AddMinutes(5), Kaydeden);
                    var duzeltme = new TeslimatBilgisi(saat.AddMinutes(6), ++sira, brut, dara + 1m, "Fiş iptal edilen tartımın yerine.", tur);
                    var d = Teslimat.Olustur(uretici, duzeltme, simdi, Kaydeden).Deger!;
                    db.Teslimatlar.Add(d);
                    teslimatlar.Add((d, gunFarki, i));
                }
            }
        }
        db.SaveChanges(); // Stok hareketi teslimat kimliğini taşır.

        // Kalite: geçmiş günlerin hepsi, bugünün ilk ikisi. Bugünün kalanı eksper bekliyor.
        var stok = new List<StokHareketi>();
        var reddedildi = false;
        foreach (var (t, gunFarki, sira) in teslimatlar.Where(x => x.T.Durum == TeslimatDurumu.Tartildi))
        {
            if (gunFarki == 0 && sira >= 2)
                continue;
            var zaman = t.TartimZamani.AddMinutes(40) > simdi ? simdi : t.TartimZamani.AddMinutes(40);
            decimal nem;
            decimal? citlak = null;
            if (t.UrunTuru == UrunTuru.Ham)
                nem = rastgele.Next(250, 400) / 10m;
            else
            {
                // Bir kuru teslimat red sınırının üstünde nemli gelir (örnek).
                nem = !reddedildi && gunFarki == 2 ? kalite.RedNemYuzde + 1.5m : rastgele.Next(50, 95) / 10m;
                reddedildi |= nem > kalite.RedNemYuzde;
                citlak = rastgele.Next(55, 95);
            }
            t.KaliteBelirle(nem, citlak, kalite, zaman, Eksper);
            if (t.Durum == TeslimatDurumu.KaliteBelirlendi)
                stok.Add(Depo.TeslimatGirisi(t, zaman, Eksper));
        }

        // Ödeme: 4 ve 3 gün öncesinin teslimatları onaylanmış bir listede; 2 gün öncesininkiler onay bekleyen listede.
        GunlukFiyat? FiyatBul(DateOnly g) => fiyatlar.GetValueOrDefault(g);
        List<Teslimat> Gunler(params int[] farklar) =>
            teslimatlar.Where(x => farklar.Contains(x.GunFarki) && x.T.Durum == TeslimatDurumu.KaliteBelirlendi).Select(x => x.T).ToList();

        var ilkListe = OdemeListesi.Hazirla(Gunler(4, 3), [], FiyatBul, kesinti, simdi.Date.AddDays(-2).AddHours(10), Kaydeden).Liste;
        if (ilkListe is not null)
        {
            ilkListe.Onayla(simdi.Date.AddDays(-2).AddHours(14), OrnekYonetici);
            db.OdemeListeleri.Add(ilkListe);
        }

        // Dünün teslimatı olan bir ortağa, sınırın yarısı kadar avans.
        var avanslar = new List<Avans>();
        var avansAlan = Gunler(1).Select(t => t.Uretici!).FirstOrDefault(u => u.OrtakMi);
        if (avansAlan is not null)
        {
            var b = UreticiBakiyesi.Hesapla(Gunler(1).Where(t => t.UreticiId == avansAlan.Id), [], [], FiyatBul, kesinti);
            var azami = Avans.VerilebilecekAzami(b.OdenmemisNetDeger, b.AcikAvans, kesinti.AvansAzamiYuzde);
            var tutar = Math.Floor(azami / 2m / 100m) * 100m;
            if (tutar > 0)
            {
                var a = Avans.Ver(avansAlan.Id, tutar, "Gübre alımı için.", azami, simdi.Date.AddDays(-1).AddHours(16), OrnekYonetici).Deger!;
                avanslar.Add(a);
                db.Avanslar.Add(a);
            }
        }

        var ikinciListe = OdemeListesi.Hazirla(Gunler(2), [], FiyatBul, kesinti, simdi.Date.AddDays(-1).AddHours(11), Kaydeden).Liste;
        if (ikinciListe is not null)
            db.OdemeListeleri.Add(ikinciListe);

        // Depodan bir toptan satış ve bir işleme.
        var durum = Depo.Durum(stok);
        var kuruA = new StokKalemi(UrunTuru.Kuru, KaliteSinifi.A);
        if (durum[kuruA] >= 50m)
        {
            var satis = Depo.Satis(durum, kuruA, Math.Floor(durum[kuruA] / 2m), "Örnek Gıda Ltd. (hayalî alıcı)", simdi.Date.AddDays(-1).AddHours(15), Kaydeden);
            stok.Add(satis.Deger!);
            durum = Depo.Durum(stok);
        }
        if (durum[StokKalemi.Ham] >= 200m)
        {
            var ham = Math.Floor(durum[StokKalemi.Ham] / 3m);
            var islem = Depo.Isleme(durum, IslemTuru.Soyma, ham, Math.Round(ham * 0.42m), KaliteSinifi.A, simdi.Date.AddDays(-1).AddHours(17), Kaydeden).Deger!;
            stok.Add(islem.Cikis);
            stok.Add(islem.Giris);
        }

        // Kavurma ve kırma (KK-041): her sınıfın üçte biri kavrulur (kavurma kaybı %3); C sınıfının bir kısmı kırılıp iç olur (randıman %50).
        void Isle(IslemTuru tur, KaliteSinifi sinif, decimal oran, decimal randiman, int saat)
        {
            var d = Depo.Durum(stok);
            var girdi = Math.Floor(d[StokKalemi.Kuru(sinif)] * oran);
            if (girdi < 10m)
                return;
            var k = Depo.Isleme(d, tur, girdi, Math.Round(girdi * randiman, 2), sinif, simdi.Date.AddDays(-1).AddHours(saat), Kaydeden).Deger!;
            stok.Add(k.Cikis);
            stok.Add(k.Giris);
        }
        Isle(IslemTuru.Kavurma, KaliteSinifi.A, 1m / 3, 0.97m, 18);
        Isle(IslemTuru.Kavurma, KaliteSinifi.B, 1m / 3, 0.97m, 18);
        Isle(IslemTuru.Kavurma, KaliteSinifi.C, 1m / 4, 0.97m, 18);
        Isle(IslemTuru.Kirma, KaliteSinifi.C, 1m / 3, 0.5m, 19);

        db.StokHareketleri.AddRange(stok);
        db.SaveChanges(); // Parti, girişlerin kimliğiyle kurulur.

        // Satış (KK-040, KK-041): her kalem için parti ve satış ürünü. Partiye en eski girişler, depodaki stoğu aşmadan alınır.
        durum = Depo.Durum(stok);
        static string Anahtar(StokKalemi k) => k.Tur == UrunTuru.Ham ? "Ham"
            : k.Hal == UrunHali.Ic ? "Ic" : $"{(k.Hal == UrunHali.Kavrulmus ? "Kavrulmus" : "Kuru")}{k.Sinif}";
        foreach (var kalem in StokKalemi.Hepsi)
        {
            if (!ornekSatis.Urunler.TryGetValue(Anahtar(kalem), out var fiyat))
                continue;
            var (perakende, toptan) = (fiyat.PerakendeTlKg, fiyat.ToptanTlKg);
            var secilen = new List<int>();
            var toplam = 0m;
            foreach (var h in Parti.Adaylar(kalem, stok))
            {
                if (toplam + h.Kg > durum.GetValueOrDefault(kalem)) break;
                toplam += h.Kg;
                secilen.Add(h.Id);
            }
            if (secilen.Count > 0)
                db.Partiler.Add(Parti.Olustur(kalem, secilen, stok, durum.GetValueOrDefault(kalem), simdi.AddHours(-2), Kaydeden).Deger!);
            if (perakende > 0)
                db.SatisUrunleri.Add(SatisUrunu.Olustur(kalem, perakende, toptan, true, null, simdi.AddHours(-2), Kaydeden).Deger
                    ?? throw new InvalidOperationException("OrnekSatisFiyatlari ayarı satış ürünü kurallarına uymuyor."));
        }

        (string Baslik, string Metin, int GunOnce)[] duyurular =
        [
            ("Hasat dönemi alımları başladı",
             "Bu sezonun fıstık alımları başlamıştır. Kantarımız hafta içi her gün 08.00–17.00 saatleri arasında açıktır.\n\nÜrününüzü getirirken kimliğinizi yanınızda bulundurmayı unutmayın.",
             6),
            ("Ortaklara avans ödemesi hakkında",
             "Teslim ettiğiniz ve kalitesi belirlenen ürünün değerine göre avans verilebilmektedir. Ayrıntı için kooperatif muhasebesine başvurunuz.",
             3),
            ("Cumartesi günü kantar açık",
             "Yoğunluk nedeniyle bu hafta cumartesi günü de 08.00–13.00 saatleri arasında alım yapılacaktır.",
             1),
        ];
        foreach (var (baslik, metin, gunOnce) in duyurular)
            db.Duyurular.Add(Duyuru.Olustur(new DuyuruBilgisi(baslik, metin), simdi.AddDays(-gunOnce), Kaydeden).Deger!);

        db.SaveChanges();
    }
}
