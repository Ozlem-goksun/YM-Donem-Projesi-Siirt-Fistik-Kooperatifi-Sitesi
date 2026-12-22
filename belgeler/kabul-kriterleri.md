# Kabul Kriterleri

Siirt Fıstığı Alım ve Üretici Ödeme Sistemi · BMH-405 Dönem Projesi

> **Durum: TASLAK.** KK-012 gereği taslak kodla birlikte yazıldı. Proje sahibi gözden geçirip onaylayana kadar kesinleşmiş sayılmaz.
> **(V)** ile işaretli maddeler problem tanımına ya da bir karar kaydına değil, taslak sırasında yapılan bir **varsayıma** dayanır.
> Her maddenin testi `tests/SiirtFistik.Testler` altında, adında madde numarası geçen testtir.

---

## Üretici (KB-U)

| No | Kriter | Kaynak |
|---|---|---|
| KB-U-01 | T.C. kimlik numarası 11 rakamdır, 0 ile başlamaz ve kontrol basamakları tutar. Tutmayan numarayla kayıt yapılamaz. | Resmî algoritma |
| KB-U-02 | Aynı T.C. kimlik numarasıyla ikinci bir üretici kaydedilemez. | (V) |
| KB-U-03 | Ad soyad zorunludur, en fazla 100 karakterdir. Baştaki, sondaki ve arka arkaya gelen boşluklar temizlenir. | (V) |
| KB-U-04 | Yeni üretici "ortak değil" olarak kaydedilir; formda ortaklık seçimi yoktur. Ortaklığa kabulü yalnızca yönetici, üretici sayfasından yapar. Ortak numarasını sistem önerir: verilmiş en büyük sayısal numaranın bir fazlası, en az 4 hane; yönetici kâğıttaki eski numarayı yazabilir (KB-U-12). Ortak olan yeniden kabul edilemez. | KK-009, KK-037, KK-038 |
| KB-U-05 | Ortak numarası iki üreticide aynı olamaz (veritabanı da engeller). Ortak olmayan üreticide ortak numarası yoktur. | (V), KK-037 |
| KB-U-06 | Telefon isteğe bağlıdır. Girilirse boşluk, parantez ve tire atıldıktan sonra 10 veya 11 rakam olmalıdır. | (V) |
| KB-U-07 | Güncellemede herhangi bir alan hatalıysa hiçbir alan değişmez. | (V) |
| KB-U-08 | Üreticinin ortaklık durumu değiştiğinde geçmiş teslimatlarındaki ortaklık bilgisi değişmez. | KK-009 |
| KB-U-09 | Ortaklığa kabulde kabul tarihi zorunludur ve ileri bir tarih olamaz; kabulü işleyen yönetici kaydedilir. Ortak olmayanda tarih yoktur. | KK-036, KK-037 |
| KB-U-10 | IBAN isteğe bağlıdır. Girilirse boşluklar atılır, büyük harfe çevrilir; "TR" + 24 rakam (26 karakter) olmalı ve mod-97 kontrolünü geçmelidir. | KK-036, ISO 13616 |
| KB-U-11 | Üretici listesi ortaklık durumuna (tümü / ortak / ortak değil / ortaklıktan çıkan) ve hesap durumuna (hesap yok / kod verildi / açık / kilitli) göre süzülebilir; listede hesap durumu görünür. Ortak no aramasında baştaki sıfırlar gerekmez. | KK-036, KK-038 |
| KB-U-12 | Elle girilen ortak numarası düzenlenir (boşluk atılır, harf büyür; yalnız rakamsa 4 haneye tamamlanır: "13" → "0013"); en fazla 20 karakter, yalnızca harf, rakam, "-" ve "/". Başka bir üreticiye verilmiş numara (ortaklıktan çıkmışlarınki dahil, baştaki sıfırlar önemsenmez) verilemez; üreticinin kendi eski numarası verilebilir. Ortaklıktan çıkışı yalnızca yönetici işler: bitiş tarihi (ileri ve kabulden önce olamaz), neden (çıkma, çıkarılma, ölüm) zorunludur; çıkarılmada açıklama (karar) zorunludur, en fazla 200 karakter. Çıkışta üretici "ortak değil" olur, numarası eski numara olarak saklanır, geçmiş teslimatların ortaklık bilgisi değişmez. Yeniden kabul tarihi önceki bitişten önce olamaz. | KK-038, 4572 |

## Teslimat / tartım (KB-T)

| No | Kriter | Kaynak |
|---|---|---|
| KB-T-01 | Teslimat kayıtlı bir üreticiye bağlıdır. | — |
| KB-T-02 | Teslimat, tartım anındaki ortaklık durumunu saklar. | KK-009 |
| KB-T-03 | Net = Brüt − Dara. | — |
| KB-T-04 | Brüt zorunludur ve sıfırdan büyüktür. | — |
| KB-T-05 | Dara zorunludur (yoksa 0 yazılır), negatif olamaz ve brütten küçüktür. | (V) zorunluluk |
| KB-T-06 | Brüt 40.000 kg'ı geçemez (yazım hatası denetimi). | (V) |
| KB-T-07 | Ağırlıklar en fazla 2 ondalık basamak içerir. Ondalık ayırıcı virgül ya da nokta olabilir; binlik ayırıcı kabul edilmez ("1.234" → 1,234 kg → reddedilir). | (V) |
| KB-T-08 | Tartım zamanı girilmezse kayıt anı kullanılır. İleri bir tarih girilemez. | (V) |
| KB-T-09 | Sıra numarası isteğe bağlıdır, girilirse 1 veya büyüktür. Hiçbir kural sıra numarasına bağlı değildir. | KK-011 |
| KB-T-10 | Aynı üretici aynı gün birden fazla teslimat yapabilir; her biri ayrı kayıttır. | (V) — **B-002 açık** |
| KB-T-11 | Teslimat silinmez, tartım değerleri değiştirilmez. Hatalı kayıt gerekçe yazılarak iptal edilir; iptal edilen kayıt yeniden iptal edilemez. | (V) |
| KB-T-12 | İptal edilen teslimatlar günlük ve üretici toplamlarına katılmaz. | (V) |
| KB-T-13 | Günlük özet, ortaklardan ve ortak olmayanlardan alınan net miktarı ayrı gösterir. | KK-009 |
| KB-T-14 | Her teslimatta kaydeden personel saklanır; iptalde iptal eden personel ve zaman saklanır. | (V) |
| KB-T-15 | Ürün türü (ham/kuru) seçilmeden teslimat kaydedilemez. | KK-029 |
| KB-T-16 | Ürün türü yalnızca Ham veya Kuru olabilir; tanımsız bir değer reddedilir. | KK-029 |
| KB-T-17 | Ürün türü kayıttan sonra değiştirilemez. Yanlış seçildiyse kayıt gerekçeyle iptal edilip yenisi girilir. | KK-029, KB-T-11 |
| KB-T-18 | Günlük özet ham ve kuru net miktarı ayrı gösterir; iptal edilen teslimatlar katılmaz. | KK-029 |
| KB-T-19 | Teslimatın durumları: Tartıldı → Kalite belirlendi → Ödeme listesinde → Ödendi; ayrıca İptal. Yalnızca "Tartıldı" ve "Kalite belirlendi" durumunda iptal edilebilir. Ödeme listesi geri çevrilirse teslimat "Kalite belirlendi"ye döner. | KK-036 |
| KB-T-20 | Kalitesi belirlenmiş teslimat iptal edilirse stok girişi geri alınır. Stok yetmiyorsa (kullanılabilir stok, KB-PT-02), teslimatın girişi bir satış partisine alınmışsa ya da iptalden sonra üreticinin açık avansı kalan ödenmemiş net değeri aşacaksa iptal yapılamaz. | KK-036, KK-040 |

## Kalite (KB-K)

Sınırlar `appsettings.json` → `Kalite` bölümündedir ve örnektir (B-009). Aşağıdaki sayılar varsayılan değerlerdir.

| No | Kriter | Kaynak |
|---|---|---|
| KB-K-01 | Kalite yalnızca "Tartıldı" durumundaki teslimata ve bir kez girilir; sonra değiştirilemez. İptal edilmiş teslimata girilemez. Yanlışsa teslimat iptal edilip yeniden tartılır. | KK-036, KB-T-11 |
| KB-K-02 | Nem zorunludur: 0 ≤ nem < 100, en fazla 2 ondalık. Kuru fıstıkta çıtlak oranı zorunludur: 0–100 (iki uç dahil), en fazla 2 ondalık. Ham fıstıkta çıtlak oranı girilemez. | KK-036 |
| KB-K-03 | Kuru fıstığın sınıfını sistem verir: çıtlak ≥ %80 → A; ≥ %60 → B; altı → C. Sınırlar dahildir (tam %80 A'dır). | KK-036 |
| KB-K-04 | Kuru fıstıkta nem standart nemin (%7) üstündeyse, fazla puan kadar yüzde net ağırlıktan düşülür; kalan "ödemeye esas ağırlık"tır (kuruşa, yani 2 basamağa yuvarlı). Örnek: net 1.000 kg, nem %9 → düşüm 20 kg, esas 980 kg. Nem tam %7 ya da altındaysa düşüm yoktur. | KK-036 |
| KB-K-05 | Kuru fıstıkta nem red sınırının (%12) üstündeyse alım reddedilir: teslimat "Kalite reddi" gerekçesiyle iptal olur, ölçüm saklanır. Tam %12 kabul edilir. | KK-036 |
| KB-K-06 | Ham fıstıkta sınıf ve nem düşümü yoktur; ödemeye esas ağırlık net ağırlıktır. | KK-036, B-007 |
| KB-K-07 | Ölçümü giren personel (eksper) ve zaman saklanır; fişte ve kalite listesinde görünür. Kalite girişini her personel yapabilir. | KK-036 |
| KB-K-08 | Kalitesi belirlenen teslimat stoka ödemeye esas ağırlığıyla girer (ham ya da kuru A/B/C). | KK-036 |

## Günlük fiyat (KB-F)

| No | Kriter | Kaynak |
|---|---|---|
| KB-F-01 | Günlük fiyat dört kalemdir: Ham, Kuru A, Kuru B, Kuru C (TL/kg). Hepsi zorunludur, sıfırdan büyüktür, 100.000'i geçemez, en fazla 2 ondalık içerir. | KK-036 |
| KB-F-02 | Kuru B fiyatı Kuru A'dan, Kuru C fiyatı Kuru B'den yüksek olamaz (eşit olabilir). | KK-036 (V) |
| KB-F-03 | Fiyatı yalnızca yönetici girer ve düzeltir. Her gün için tek kayıt vardır; ileri bir tarihin fiyatı girilemez. Giren ve zaman saklanır. Geçmiş fiyatlar listelenir. | KK-036 |
| KB-F-04 | Hakediş tartım gününün fiyatıyla hesaplanır: ödemeye esas kg × birim fiyat, kuruşa yuvarlı (yarım kuruş yukarı). Başka günün fiyatı etkilemez. | KK-036, B-003 |
| KB-F-05 | Bir günün teslimatlarından biri ödeme listesine alındıysa o günün fiyatı değiştirilemez. | KK-036 |
| KB-F-06 | Ana sayfadaki fiyat kartı girilmiş en son fiyatı ve tarihini gösterir (Ham, Kuru A/B/C). Hiç fiyat girilmediyse ayardaki örnek fiyat ve "örnek fiyat" notu gösterilir. | KK-036, KB-S-02 |

## Avans ve kesintiler (KB-A)

Oranlar `appsettings.json` → `Kesintiler` bölümündedir ve örnektir; mevzuattan doğrulanmadı (B-010).

| No | Kriter | Kaynak |
|---|---|---|
| KB-A-01 | Her teslimatın hakedişinden stopaj (%2), borsa tescil ücreti (%0,2) ve Bağ-Kur kesintisi (%1) ayrı ayrı hesaplanır ve kuruşa yuvarlanır. Net değer = hakediş − kesintiler. Örnek: 10.000 TL → 200 + 20 + 100 = 320 TL kesinti, net değer 9.680 TL. Her üreticiye aynı oranlar uygulanır. | KK-036 |
| KB-A-02 | Avansı yalnızca yönetici verir. Tutar sıfırdan büyük, en fazla 2 ondalık olmalı ve verilebilecek azamiyi aşmamalıdır. Azami = (ödenmemiş ve fiyatı belli teslimatların net değeri × %50, kuruşa aşağı yuvarlı) − açık avanslar. | KK-036 |
| KB-A-03 | Ödenmemiş ve fiyatı belli teslimatı olmayan üreticiye avans verilemez. | KK-036 |
| KB-A-04 | Açık avans, üreticinin bir sonraki ödeme listesinde netinden düşülür. Liste geri çevrilirse avans yeniden açık olur; onaylanırsa kapanır. | KK-036 |

## Ödeme (KB-O)

| No | Kriter | Kaynak |
|---|---|---|
| KB-O-01 | Ödeme listesini her personel hazırlar. Listeye "Kalite belirlendi" durumundaki ve tartım gününün fiyatı girilmiş tüm teslimatlar alınır; üretici başına bir satır olur. Alınacak teslimat yoksa liste oluşmaz. | KK-036 |
| KB-O-02 | Satırda teslimat sayısı, ödemeye esas kg, hakediş, stopaj, borsa tescil, Bağ-Kur, avans mahsubu ve net tutar vardır. Net = hakediş − kesintiler − avans mahsubu. Satırın kesintileri teslimat kesintilerinin toplamıdır. | KK-036 |
| KB-O-03 | IBAN'ı olmayan üretici listeye alınmaz ve "atlanan" olarak nedeniyle gösterilir. Fiyatı girilmemiş günün teslimatları alınmaz; sayıları gösterilir. | KK-036 |
| KB-O-04 | Açık avansı, listedeki net değerini aşan üretici listeye alınmaz (atlanan). | KK-036 |
| KB-O-05 | Listeye alınan teslimat "Ödeme listesinde" olur; birim fiyatı ve hakedişi dondurulur. Başka bir listeye alınamaz, iptal edilemez. | KK-036 |
| KB-O-06 | Listeyi yalnızca yönetici onaylar; listeyi hazırlayan kişi onaylayamaz. Onayla teslimatlar "Ödendi" olur, avanslar kapanır, onaylayan ve zaman saklanır. | KK-036 |
| KB-O-07 | Yönetici gerekçe yazarak listeyi geri çevirebilir. Teslimatlar "Kalite belirlendi"ye, avanslar açığa döner; liste ve satırları kayıt olarak kalır. | KK-036 |
| KB-O-08 | Karar verilmiş (onaylanmış ya da geri çevrilmiş) listede yeniden karar verilemez. | KK-036 |
| KB-O-09 | Onaylanmış liste banka için dışa aktarılır: T.C. kimlik no, ad soyad, IBAN, net tutar (CSV). | KK-036 |
| KB-O-10 | **Değişmez:** Bir üreticiye ödenen net tutar ile verilen tüm avansların toplamı, teslim ettiği ve fiyatı belli ürünün net değerini (hakediş − kesintiler) hiçbir anda aşmaz. | H6 slayt notu, KK-036 |

## Üretici dökümü ve bakiye (KB-B)

| No | Kriter | Kaynak |
|---|---|---|
| KB-B-01 | Üretici sayfasında teslimatlar (tür, sınıf, ödemeye esas kg, hakediş, durum), avanslar ve ödeme satırları görünür. | KK-036 |
| KB-B-02 | Bakiye kutusu: ödenmemiş hakediş, ödenmemiş net değer, açık avans, alacak (= ödenmemiş net değer − açık avans), listede ödeme bekleyen, ödenen net. Kalite ya da fiyat bekleyen teslimat sayısı ayrıca yazılır. | KK-036 |
| KB-B-03 | Alacak hiçbir zaman eksi değildir. | KB-O-10 |

## Depo stoku (KB-DP)

| No | Kriter | Kaynak |
|---|---|---|
| KB-DP-01 | Stok ham, kuru A/B/C, kavrulmuş A/B/C ve fıstık içi olarak ayrı izlenir ve hareketlerin toplamıdır. Hiçbir kalem eksiye düşmez. | KK-036, KK-041 |
| KB-DP-02 | Site dışı satış çıkışında ürün, miktar (sıfırdan büyük, en fazla 2 ondalık, kullanılabilir stoku aşmayan) ve alıcı zorunludur. Kullanılabilir stok, depodaki miktardan satış partilerinde duran miktar çıkarılarak bulunur (KB-PT-02); işleme de bu stoktan yapılır. | KK-007, KK-036, KK-040 |
| KB-DP-03 | İşleme üç türdür: soyma (ham → kuru, sınıf seçilir), kavurma (kuru → kavrulmuş, sınıf korunur), kırma (kuru → fıstık içi). Giren kalem stoktan çıkar, çıkan kalem girer. Çıkan miktar giren miktarı, giren miktar kullanılabilir stoğu aşamaz. Randıman (çıkan ÷ giren, %) gösterilir. | KK-029, KK-036, KK-041 |
| KB-DP-04 | Stok hareketleri silinmez ve değişmez; kaydeden ve zaman saklanır. | KK-036 |
| KB-DP-05 | Kavrulmuş fıstık ve fıstık içi ayrı stok kalemleridir; satış partisine alınabilir ve satılır. Alım, tartım, alım fiyatı ve ödeme yalnızca ham ve kuru fıstıkla yapılır. | KK-041 |

## Raporlar (KB-R)

| No | Kriter | Kaynak |
|---|---|---|
| KB-R-01 | Dönem raporu, tartım tarihine göre iki ucu dahil bir aralıkta: teslimat ve iptal sayısı; ham ve kuru net miktar (ortak / ortak dışı ayrı); kalitesi belirlenmiş miktarın ham, kuru A/B/C dağılımı. | KK-036 |
| KB-R-02 | Dönem raporunda, onay tarihi aralıkta olan ödeme listelerinin hakediş, stopaj, borsa tescil, Bağ-Kur, avans mahsubu ve net toplamları gösterilir. | KK-036 |
| KB-R-03 | Borsa tescil listesi: tartım tarihi aralıktaki, kalitesi ve fiyatı belli teslimatlar; her satırda tarih, fiş no, üretici T.C. ve adı, ürün, sınıf, ödemeye esas kg, birim fiyat, tutar ve tescil ücreti. CSV olarak alınır. | KK-036 |
| KB-R-04 | Raporlarda dönemin alımı grafikle gösterilir: dönem 62 güne kadar günlük, daha uzunsa aylık (ilk ve son ay dönem sınırında kesilir). Tartım tarihine göre net kg, ham ve kuru ayrı; iptal edilen sayılmaz; alım olmayan gün/ay sıfır olarak yer alır. Aynı değerler tablo olarak da görülebilir. | KK-039 |

## Personel (KB-P)

| No | Kriter | Kaynak |
|---|---|---|
| KB-P-01 | `/panel` altındaki sayfaların tamamı personel ya da yönetici oturumu gerektirir (giriş, ilk kurulum ve "yetkiniz yok" sayfası hariç). Üretici oturumu panele giremez. Ana site oturum gerektirmez. | KK-016, KK-037 |
| KB-P-02 | İki rol vardır: yönetici ve personel. Personel sayfası (hesap ekleme, pasifleştirme, etkinleştirme) yalnızca yöneticiye açıktır; personel bu sayfaya girerse "yetkiniz yok" sayfası gelir ve menüde Personel bağlantısını görmez. Fiyat girişi, avans verme ve ödeme listesini onaylama/geri çevirme de yalnızca yöneticidedir. Diğer işlemleri (kalite girişi ve ödeme listesi hazırlama dahil) iki rol de yapar. | KK-033 (KK-013 yerine), KK-036 |
| KB-P-03 | Hiç personel yokken ilk hesap kurulum sayfasından açılır ve yönetici rolündedir; sistemde gömülü varsayılan parola yoktur. | (V), KK-033 |
| KB-P-04 | Kullanıcı adı tekildir (büyük/küçük harf farkı gözetilmez); parola en az 8 karakterdir ve özet (hash) olarak saklanır. | (V) |
| KB-P-05 | Yönetici yeni hesap eklerken rolünü (personel ya da yönetici) seçer; varsayılan personeldir. | KK-033 |
| KB-P-06 | Hesaplar silinmez, pasifleştirilir. Pasif hesap giriş yapamaz ("hesap pasifleştirilmiş" mesajı); açık oturumu bir sonraki istekte kapanır. Kişi kendi hesabını pasifleştiremez; sistemde her zaman en az bir etkin yönetici kalır. Pasif hesap yeniden etkinleştirilebilir. | KK-033 |
| KB-P-07 | Giriş sayfasında "Personel girişi" bağlantısının arkasında iki sekme vardır: "Personel" ve "Yönetici" (KB-UG-01). Personel hesabı yalnızca kendi rolünün sekmesinden girebilir; yanlış sekmede parola doğru olsa da giriş yapılmaz ve doğru sekme söylenir. | KK-034, KK-037, KK-040 |
| KB-P-08 | Herkes yalnızca kendi profilini görür (adreste kimlik yoktur). Profilde kullanıcı adı, rol, hesap açılış tarihi, kaydettiği tartım sayısı ve kaydettiği son 10 tartım gösterilir. Ad soyad düzenlenebilir (boş olamaz, en fazla 100 karakter); kullanıcı adı değiştirilemez. | KK-035 |
| KB-P-09 | Parola değiştirmek için mevcut parola doğru girilmelidir. Yeni parola en az 8 karakterdir, tekrarıyla aynıdır ve mevcut paroladan farklıdır. Hata varsa parola değişmez. | KK-035 |

## Üretici girişi ve Hesabım (KB-UG)

| No | Kriter | Kaynak |
|---|---|---|
| KB-UG-01 | Sitedeki "Giriş" bağlantısı `/giris` sayfasını Müşteri ve Üretici sekmeleriyle, Müşteri sekmesi seçili açar; Hesabım'dan yönlendirilen kişi Üretici sekmesini görür. Personel ve Yönetici sekmeleri "Personel girişi" bağlantısının arkasındadır; panelden yönlendirilen kişi doğrudan bunları görür. Oturum açmış müşteriye menüde "Siparişlerim", üreticiye "Hesabım", personele "Panel" yazar. | KK-037, KK-040 |
| KB-UG-02 | Üretici "Ortağım" ya da "Ortak değilim" seçer. Ortak; T.C. kimlik no, ortak no ve parolayla girer. Ortak olmayan; T.C. kimlik no ve parolayla girer. Yanlış seçim, yanlış numara ya da yanlış parolada giriş yapılmaz. Ortak numarasında baştaki sıfırlar önemsenmez. Hata mesajı hangi bilginin yanlış olduğunu söylemez; kayıtlı olmayan T.C. için de aynı mesaj çıkar. Parolası belirlenmemiş üretici giremez. | KK-037 |
| KB-UG-03 | Personel, üretici sayfasından bir kerelik giriş kodu verir. Kod 8 karakterdir, karıştırılabilecek karakterleri (0/O, 1/I/L, 8/B) içermez ve 7 gün geçerlidir. Yalnızca özet olarak saklanır ve yalnızca verildiği yanıtta gösterilir; kodu veren kaydedilir. Yeni kod verilince üreticinin parolası geçersiz olur, açık oturumu bir sonraki istekte kapanır ve kilit kalkar. | KK-037 |
| KB-UG-04 | İlk giriş: üretici T.C. kimlik no, giriş kodu ve yeni parolasını (en az 8 karakter, tekrarıyla aynı) girer. Kodda boşluk, tire ve büyük/küçük harf önemsenmez. Kod doğru ve süresi geçmemişse parola kaydedilir, kod silinir ve oturum açılır. Kod bir kez kullanılır. Hata varsa parola kaydedilmez. | KK-037 |
| KB-UG-05 | Parola ve kod denemelerinde 5 hatalı denemede giriş 15 dakika kapanır; kilitliyken doğru bilgiyle de girilemez. Başarılı girişte sayaç sıfırlanır. Kilit panelde görünür. | KK-037 |
| KB-UG-06 | Hesabım (`/hesabim`) yalnızca üretici oturumuna açıktır, panel yalnızca personele. Adreste üretici kimliği yoktur; üretici yalnızca kendi kayıtlarını görür. Başka üreticinin fişi istenirse "bulunamadı" yanıtı verilir. | KK-037 |
| KB-UG-07 | Hesabım; bakiye özetini (alacak, onay bekleyen ödeme, açık avans, ödenen), son ilan edilen fiyatı, teslimatları (durum, sınıf, ödemeye esas, hakediş), panelle aynı fişi, ödemeleri (geri çevrilen listeler hariç), avansları ve kayıtlı bilgileri gösterir. Bakiye panelle aynı kuralla hesaplanır (KB-B-02). IBAN ilk ve son 4 karakteri dışında maskelenir. | KK-037 |
| KB-UG-08 | Üretici IBAN'ını mevcut parolasıyla değiştirebilir. Yeni IBAN KB-U-10'a uymalıdır, boş ya da aynı olamaz. Personelin ya da üreticinin yaptığı IBAN değişikliğinin zamanı ve değiştireni saklanır (ilk kayıt değişiklik sayılmaz) ve panelde gösterilir. Hazırlanmış listedeki ödeme, liste hazırlanırken kayıtlı olan IBAN'a gider; liste hazırlandıktan sonra IBAN'ı değişen üretici, onaydan önce liste sayfasında uyarıyla gösterilir. | KK-037 |
| KB-UG-09 | Hesabım'da parola değişikliği personeldekiyle aynı kurala uyar (KB-P-09). Parola değişince diğer cihazlardaki oturumlar kapanır, bu oturum sürer. | KK-037 |
| KB-UG-10 | Geliştirme ortamında giriş sayfasının Üretici sekmesinde "Örnek üretici olarak gir", Müşteri sekmesinde "Örnek müşteri olarak gir" (bireysel) ve "Örnek firma olarak gir" (onaylı firma) düğmeleri vardır; bilgi girmeden örnek hesapla oturum açar. Örnek hesap yoksa sistemin kendi akışıyla açılır, parolası rastgeledir ve gösterilmez; parolası olan hesaba dokunulmaz. Yayın ortamında düğmeler görünmez, istek gelirse 404 döner. | KK-047 |

## Duyuru ve ana site (KB-D)

| No | Kriter | Kaynak |
|---|---|---|
| KB-D-01 | Duyuruda başlık (en fazla 150 karakter) ve metin (en fazla 4000 karakter) zorunludur. | (V) |
| KB-D-02 | Yeni duyuru kaydedildiği anda yayımlanır; yayın zamanı ve yazan personel saklanır. | (V) |
| KB-D-03 | Ana sitede yalnızca yayındaki duyurular görünür. Yayından kaldırılan duyurunun adresi "bulunamadı" döner. Yayından kaldırılan duyuru yeniden yayımlanabilir. | KK-015 |
| KB-D-04 | Duyurular en yeni üstte sıralanır; ana sayfada en yeni 3 duyuru gösterilir. | (V) |
| KB-D-05 | Duyuru düzenlenirse yayın zamanı değişmez. Hatalı düzenlemede hiçbir alan değişmez. | (V) |
| KB-D-06 | Duyuru metni düz metin olarak gösterilir; içine yazılan HTML çalıştırılmaz. | Güvenlik |
| KB-D-07 | Ana sitede üretici veya teslimat bilgisi gösterilmez. | KK-015 |
| KB-D-08 | Duyuru arşivlenebilir. Arşivlenen duyuru yayından kalkar, sitede görünmez, paneldeki ana listede değil Arşiv sekmesinde görünür ve doğrudan yayımlanamaz. Arşivden çıkarılan duyuru "yayında değil" olarak listeye döner; başlığı, metni ve yayın zamanı değişmez. | KK-033 |
| KB-D-09 | Duyuru kalıcı olarak silinebilir. Silmeden önce ayrı bir onay sayfası gösterilir; silinen duyurunun site adresi "bulunamadı" döner. Arşivleme ve silmeyi her personel yapabilir. | KK-033 |

## Ana site (KB-S)

| No | Kriter | Kaynak |
|---|---|---|
| KB-S-01 | Ana site `/` adresinde oturum gerektirmeden açılır; menüde Ana sayfa, Ürünler, Hakkımızda, Nasıl ortak olunur, Alım noktası ve iletişim vardır. Açılışta iki yol yan yana durur: "Fıstık satın alın" (Ürünler) ve "Fıstığınızı bize satın" (alım fiyatı). | KK-018, KK-040 |
| KB-S-02 | Ana sayfadaki "Günün alım fiyatı" kartı yöneticinin girdiği en son fiyatı ve tarihini gösterir: Ham (yaş) fıstık ve Kuru fıstık A/B/C, ₺/kg. Hiç fiyat girilmediyse ayardaki (`OrnekFiyatlar`) örnek fiyatlar ve "örnek fiyat" notu gösterilir. Ham/kuru aşamalarında Ham ve Kuru A fiyatı kullanılır. | KK-018, KK-029, KK-030, KK-036 |
| KB-S-03 | Sitede sepet yoktur; satış tek sayfalık sipariş formuyla yapılır (KB-SA). Alım fiyatının altında bunun üreticiden alım fiyatı olduğu, Ürünler sayfasında satış fiyatı olduğu yazar. Menüde "Giriş" bağlantısı vardır; herkese açık sayfalarda üretici bazında bilgi gösterilmez, üretici kendi bilgisini yalnızca oturum açınca görür (KB-UG). | KK-018, KK-037, KK-040 |
| KB-S-04 | Ana sayfadaki ham/kuru bölümünde kuru fıstık için en düşük sınıf fiyatı "₺/kg'dan başlayan fiyatlarla" diye gösterilir; altında fiyatın kalite sınıfına göre arttığı yazar. Ham için tek fiyat gösterilir. | KK-037 |

## Müşteri (KB-M)

| No | Kriter | Kaynak |
|---|---|---|
| KB-M-01 | Müşteri `/kayit` sayfasında kendisi kaydolur: tür (bireysel ya da firma), ad soyad (en fazla 100 karakter), e-posta, telefon (10 ya da 11 hane) ve parola (en az 8 karakter, tekrarıyla aynı) zorunludur. E-posta küçük harfe çevrilerek saklanır ve tekildir. Parola özet olarak saklanır. Kayıttan sonra oturum açılır. | KK-040 |
| KB-M-02 | Firma olarak kaydolan müşteri ayrıca firma unvanı (en fazla 150 karakter), 10 haneli vergi numarası ve vergi dairesi girer. Firma "Onay bekliyor" durumunda başlar ve onaylanana kadar perakende fiyatla alır. | KK-040 |
| KB-M-03 | Firma başvurusunu yalnızca yönetici onaylar ya da gerekçeyle (en fazla 200 karakter) reddeder. Toptan fiyattan yalnızca onaylı firma alabilir. Bireysel müşteri için onay ya da ret yapılmaz. | KK-040 |
| KB-M-04 | Müşteri `/giris` sayfasının Müşteri sekmesinden e-posta ve parolayla girer. Hata mesajı hangi bilginin yanlış olduğunu ve e-postanın kayıtlı olup olmadığını söylemez. 5 hatalı denemede giriş 15 dakika kapanır (KB-UG-05 ile aynı kural). | KK-040 |
| KB-M-05 | Müşteri sayfaları (`/siparislerim`) yalnızca müşteri oturumuna açıktır. Adreste müşteri kimliği yoktur; müşteri yalnızca kendi siparişlerini görür, başkasının siparişi istenirse "bulunamadı" yanıtı verilir. | KK-040 |
| KB-M-06 | Müşteri parolasını mevcut parolasıyla değiştirir (KB-P-09 ile aynı kural). Parola değişince diğer cihazlardaki oturumlar kapanır, bu oturum sürer. | KK-040 |

## Satış partisi (KB-PT)

| No | Kriter | Kaynak |
|---|---|---|
| KB-PT-01 | Personel aynı kalemin (Ham, Kuru A/B/C) stok girişlerinden seçerek satış partisi oluşturur. Aday girişler: bir partide olmayan teslimat girişleri (iptal edilen teslimatınki hariç) ve işleme girişleri. Partinin miktarı seçilen girişlerin toplamı, hasat yılı en eski girişin yılıdır; numarası `P{yıl}-{sıra}` biçimindedir. | KK-040 |
| KB-PT-02 | Partinin miktarı kalemin partiye alınmamış (kullanılabilir) depo stoğunu aşamaz. Partideki fıstık site dışı satış, işleme ve teslimat iptaline kullanılamaz; girişi partide olan teslimat iptal edilemez. Sitede yalnızca partilerdeki fıstık satılır. | KK-040 |
| KB-PT-03 | Müşteri sipariş satırında kooperatifin adını, partinin numarasını ve hasat yılını görür; üretici adını görmez. Panelde partinin hangi teslimat fişlerinden ve işleme kayıtlarından oluştuğu ve hangi siparişlere gittiği görülür. | KK-015, KK-040 |

## Satış ve sipariş (KB-SA)

| No | Kriter | Kaynak |
|---|---|---|
| KB-SA-01 | Her stok kalemi (Ham, Kuru A/B/C, Kavrulmuş A/B/C, Fıstık içi) için bir satış ürünü vardır. Perakende ve toptan kilo fiyatını (sıfırdan büyük, en fazla 2 ondalık) ve "satışta" bilgisini yalnızca yönetici girer; toptan fiyat perakendeden yüksek olamaz. Ürünler sayfası (`/Urunler`) oturum gerektirmez ve ürünleri gruplar hâlinde (Çiğ kabuklu, Kavrulmuş, Fıstık içi, Taze) gösterir: kilo fiyatı, her paketin fiyatı (paket kg × kilo fiyatı, kuruşa yuvarlanmış), koli fiyatları, stok durumu, satılan partinin numarası ve hasat yılı. | KK-040, KK-041 |
| KB-SA-02 | Siparişte en az bir paketin adedi yazılır. Paket büyüklüğü ayardaki paketlerden ya da kolilerden biridir. Adet tam sayıdır, eksi olamaz, en fazla 999 olur. Bir ürünün bütün paketleri birlikte satılabilir miktarı aşamaz. Satışta olmayan ürün sipariş edilemez. Sayı olarak okunamayan adet hata verir. | KK-040, KK-041 |
| KB-SA-03 | Perakende paketleri (örnek 250 g, 500 g, 1 kg) herkes perakende fiyatla alır. Toptan kolileri (örnek 10 kg, 25 kg) yalnızca yöneticinin onayladığı firma alır; koliye toptan fiyat uygulanır. Bireysel müşteriye ve onaysız firmaya koli satılmaz. Koli içeren sipariş "Toptan koli içerir" olarak işaretlenir. | KK-040, KK-041 |
| KB-SA-04 | Teslim şekli (kargo ya da alım noktası), teslim alacak kişi (en fazla 100 karakter) ve telefon zorunludur. Kargoda adres zorunludur (en fazla 300 karakter) ve sabit kargo ücreti eklenir; alım noktasından teslimde ücret yoktur ve adres saklanmaz. Not isteğe bağlıdır (en fazla 300 karakter). | KK-040 |
| KB-SA-05 | Sipariş verildiği anda miktar partilerden en eskisinden başlayarak ayrılır; ayrılan miktar başka siparişe satılamaz. Satırın kilo fiyatı ve paket fiyatı sipariş anında donar; sonradan değişen fiyat verilmiş siparişi etkilemez. | KK-040, KK-041 |
| KB-SA-06 | Siparişin durumları: Ödeme bekleniyor → Hazırlanıyor → Kargoda ya da Teslime hazır → Teslim edildi; ayrıca İptal. Ödeme beklenirken müşteri havale bilgisini (alıcı, IBAN, tutar, açıklamaya yazılacak sipariş numarası) görür. Hesap bilgileri örnektir ve bu yazılır. | KK-040 |
| KB-SA-07 | Personel ödeme hesaba geçince onaylar; sipariş "Hazırlanıyor" olur ve her satır için depodan "Sipariş çıkışı" hareketi yazılır. Ödemesi onaylanmış sipariş yeniden onaylanamaz. | KK-040 |
| KB-SA-08 | Kargolu sipariş hazırlanınca kargoya verilir (takip numarası isteğe bağlı, en fazla 50 karakter); alım noktasından alınacak sipariş "Teslime hazır" olur. İkisi de sonra "Teslim edildi" olarak işaretlenir. Sıra atlanamaz. | KK-040 |
| KB-SA-09 | Sipariş yalnızca ödeme beklenirken iptal edilir: müşteri kendi siparişini gerekçesiz, personel gerekçeyle (en fazla 200 karakter). İptal edilen siparişin ayrılan miktarı satışa döner. Ödemesi alınmış sipariş sistemde iptal edilemez (B-014). | KK-040 |
| KB-SA-10 | Müşteri sipariş ayrıntısında ürünleri, paket ve adedi (ör. 2 × 250 g), miktarı, paket ve kilo fiyatını, tutarı, kargo ücretini, toplamı, teslim bilgisini ve durum geçmişini görür. | KK-040, KK-041 |
