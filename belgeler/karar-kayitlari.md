# Karar Kayıtları

Siirt Fıstığı Alım ve Üretici Ödeme Sistemi · BMH-405 Dönem Projesi

Her kararda şunlar yazılır: bağlam, değerlendirilen seçenekler, verilen karar, gerekçe ve sonuçları.
Kararları proje sahibi verir. Claude seçenekleri ve ödünleşimleri hazırlar.

---

## KK-001 · Tek kişilik çalışma
- **Tarih:** 2026-12-10
- **Bağlam:** Proje ikili gruplar için tasarlanmış (belirtici + doğrulayıcı). Bu projeyi tek kişi yapıyor.
- **Karar:** Proje tek başına yürütülecek. Claude yardımcı olarak kullanılacak (ders kuralı: AI kullanımı serbest).
- **Sonuç:** Belirtici ve doğrulayıcı rolleri aynı kişide. Testlerin bağımsızlığının nasıl sağlanacağı KK-004'te kararlaştırılacak.

## KK-002 · Çalışma yöntemi
- **Tarih:** 2026-12-10
- **Seçenekler:** (a) Claude taslak çıkarır, proje sahibi karar verip inceler · (b) Çekirdek kuralları proje sahibi yazar · (c) Adım adım birlikte
- **Karar:** (c) Adım adım birlikte. Her modülde önce kavram ve seçenekler konuşulur, karar verilir, sonra birlikte yazılır.
- **Gerekçe:** Sözlü savunmada (%20) sistemin tamamını açıklamak ve canlı değişiklik yapmak gerekiyor. "Teori sizde mi?" sorusunun cevabı evet olmalı.

## KK-003 · Belgelerin yeri
- **Tarih:** 2026-12-10
- **Karar:** Proje belgeleri `YM_Proje/belgeler/` altında Markdown olarak tutulacak.
- **Gerekçe:** Düz metin, sürümlemesi ve karşılaştırması kolay, kodla birlikte durabilir.

## KK-004 · Test bağımsızlığı — AÇIK
- **Bağlam:** Spesifikasyon güdümlü döngüde testler koddan önce ve ondan bağımsız yazılmalı (Hafta 3).
- **Seçenekler:** (a) Kabul kriterleri ve test paketi kod yazılmadan tamamlanır · (b) Proje sahibi belirtici olur, Claude koda bakmadan doğrulayıcı olur · (c) Önce hocaya tek kişilik grup kuralı sorulur
- **Karar:** _(bekliyor)_

## KK-005 · Programlama dili ve teknoloji
- **Tarih:** 2026-12-11
- **Seçenekler:** (a) C# / ASP.NET Core · (b) Python / Flask · (c) JavaScript / Node.js
- **Karar:** (a) C# / ASP.NET Core Razor Pages, veritabanı SQLite (EF Core), testler xUnit.
- **Gerekçe:** Bilgisayarda .NET 10 kurulu, ek kurulum gerekmiyor. Güçlü tipler durum makinesi ve iş kuralları için uygun.
- **Sonuç:** İş kuralları web katmanından ayrı bir kütüphanede (`SiirtFistik.Cekirdek`) tutulur; testler doğrudan bu kütüphaneyi sınar. Arayüz sözleşmesi gelirse karar yeniden gözden geçirilir.

## KK-006 · İşletme modeli: kooperatif
- **Tarih:** 2026-12-11
- **Bağlam:** Problem tanımı "alım firması ya da kooperatif" diyor (bkz. B-001). Problem tanımı belgesi elimizde olmadığı için bu karar bir **varsayım**dır.
- **Seçenekler:** (a) Alım firması: tek fiyat, tek ödeme · (b) Kooperatif: ortaklık, avans, sonradan fiyat farkı, aidat/sermaye payı kesintileri · (c) İkisini de destekleyen yapılandırılabilir sistem
- **Karar:** (b) Kooperatif.
- **Gerekçe:** Proje sahibinin tercihi. Avans, kesinti ve ödeme konuları bu modelde doğal olarak öne çıkıyor.
- **Sonuçlar:** Ödeme birkaç adıma yayılır (avans → ara/son ödeme). Üretici kaydında ortak / ortak olmayan ayrımı gerekir. Durum makinesi ve test sayısı artar.

## KK-007 · Tüketiciye satış kapsam dışı
- **Tarih:** 2026-12-11
- **Bağlam:** Tüketiciye satış yapan bir site fikri konuşuldu.
- **Karar:** Tüketici sitesi (ürün, sepet, sipariş) kapsam dışında. Kooperatifin yaptığı satışlar yalnızca **depodan stok çıkışı** olarak kaydedilir.
- **Gerekçe:** Proje "Alım ve Üretici Ödeme Sistemi"dir. Sekiz konunun hepsi iç işleyişle ilgilidir ve gizli testler tüketici tarafını ölçmez.

## KK-008 · Genel ilke: gerçek uygulamaya uygunluk
- **Tarih:** 2026-12-11
- **Karar:** Problem tanımının boş bıraktığı yerlerde Türkiye'deki gerçek tarım satış kooperatifi uygulaması örnek alınır. Yasal çerçeve 4572 sayılı Tarım Satış Kooperatif ve Birlikleri Hakkında Kanun'dur. Kanunun ana sözleşmeye bıraktığı konuları (alım fiyatı hesabı, ödeme yöntemi, kesintiler) bu projenin spesifikasyonu belirler.

## KK-009 · Ortak olmayan üreticiden alım
- **Tarih:** 2026-12-11
- **Bağlam:** 4572/m.3, gerektiğinde diğer üreticilerin ürünleriyle de çalışmaya izin veriyor. m.6, ortak dışı işlemlerin gelir-gider farkının ayrı izlenmesini istiyor.
- **Karar:** Ortak olmayan üreticiden de alım yapılır. Her teslimatta üreticinin ortaklık durumu kaydedilir. Ortak ve ortak dışı işlemler raporlarda ayrı gösterilir.
- **Sonuç:** Üretici kaydında "ortak mı" bilgisi zorunlu. Teslimat, o anki ortaklık durumunu da saklamalı, çünkü üretici sonradan ortak olabilir.

## KK-010 · Panel yalnızca kooperatif personeline açık
- **Tarih:** 2026-12-11
- **Seçenekler:** (a) Yalnızca personel paneli · (b) Ek olarak ortaklar için salt okunur panel
- **Karar:** (a) Sistemi yalnızca kooperatif personeli kullanır. Üreticiler (ortak olsun olmasın) sisteme giriş yapmaz, fiş ve makbuz alır.
- **Sonuç:** Ortak / ortak olmayan ayrımı bir giriş türü değil, üretici kaydındaki bir bilgidir. Personel rollerinin ayrı olup olmayacağı açık (B-005).

## KK-011 · Randevu yok, sıra numarası bilgi amaçlı
- **Tarih:** 2026-12-11
- **Bağlam:** TMO randevulu alım yapıyor; Siirt fıstığında kooperatif randevusuna dair kaynak bulunamadı.
- **Seçenekler:** (a) Randevu yok · (b) İsteğe bağlı randevu · (c) Zorunlu randevu (TMO modeli)
- **Karar:** (a) Randevu yok. Üretici geliş sırasıyla tartılır. Sıra numarası teslimat kaydına yalnızca bilgi olarak girilir; hiçbir kural sıra numarasına bağlı değildir.

## KK-012 · Önce taslak kod, sonra düzeltme
- **Tarih:** 2026-12-11
- **Karar:** Kapsam kararları tamamlanmadan çalışan bir taslak panelle başlanır; eksik kurallar taslak üzerinde netleştirilir.
- **Risk:** Ders, testlerin koddan önce ve bağımsız yazılmasını öneriyor (H3). Bu yüzden her modülün kabul kriterleri en geç o modül kodlanırken yazılacak ve testleri kabul kriterlerinden türetilecek.

## KK-013 · Tek personel rolü
- **Tarih:** 2026-12-11
- **Bağlam:** B-005. Personelin ayrı rollerle mi tek rolle mi tanımlanacağı açıktı.
- **Seçenekler:** (a) Taslakta giriş yok · (b) Tek personel rolü · (c) Ayrı roller (kantar, kalite, muhasebe, yönetici)
- **Karar:** (b) Tek personel rolü. Her personel kullanıcı adı ve parolayla giriş yapar ve her işlemi yapabilir.
- **Sonuç:** Kayıtlarda işlemi yapan personel saklanır (KB-T-14), böylece ileride ayrı rollere geçilirse geçmiş izlenebilir.
- **Not:** KK-033 bu kararı değiştirir (iki rol: yönetici ve personel).

## KK-014 · İlk taslağın kapsamı
- **Tarih:** 2026-12-11
- **Seçenekler:** (a) Üretici + teslimat · (b) Üretici + teslimat + avans · (c) Tüm modüllerin boş iskeleti
- **Karar:** (a) İlk taslak yalnızca üretici kaydı ve teslimat (tartım) kaydını kapsar. Kalite, fiyat, avans/ödeme ve stok sonraki adımlarda eklenir.
- **Sonuç:** Kabul kriterleri `belgeler/kabul-kriterleri.md` içinde KB-U ve KB-T maddeleri olarak yazıldı (TASLAK, onay bekliyor).

## KK-015 · Herkese açık ana site: tanıtım ve duyurular — KK-018 ile güncellendi
- **Tarih:** 2026-12-11
- **Bağlam:** Proje sahibi panelin yanında bir ana site istedi. KK-007 (tüketici satışı yok) ve KK-010 (sistemi yalnızca personel kullanır) ile çelişmemesi gerekiyordu.
- **Seçenekler:** (a) Tanıtım + duyurular · (b) Yalnızca tanıtım · (c) Tanıtım + günlük alım bilgisi · (d) Tüketiciye satış
- **Karar:** (a) Ana site herkese açık, salt okunur tanıtım sayfalarından (hakkımızda, ürün teslimi, ortaklık, iletişim) ve duyurulardan oluşur. Duyuruları personel panelden yazar, yayımlar ve yayından kaldırır.
- **Sonuç:** KK-007 ve KK-010 değişmez: sitede satış yok, ziyaretçi ve üretici giriş yapmaz, üretici bazında hiçbir bilgi gösterilmez. Kurum ve iletişim bilgileri örnektir ve sitede bu belirtilir.

## KK-016 · Adres yapısı
- **Tarih:** 2026-12-11
- **Seçenekler:** (a) Site `/`, panel `/panel` · (b) Panel `/`, site `/site`
- **Karar:** (a) Ana site kök adreste, personel paneli `/panel` altında. Giriş sayfası `/panel/giris`.

## KK-017 · Örnek veri
- **Tarih:** 2026-12-11
- **Karar:** Geliştirme ortamında, veritabanında hiç üretici yoksa 12 hayalî üretici (8 ortak, 4 ortak olmayan), son 5 güne yayılmış tartımlar (biri iptal edilip düzeltilmiş) ve 3 duyuru yüklenir. `appsettings.Development.json` içindeki `OrnekVeriYukle` ayarıyla kapatılır.
- **Gerekçe:** Panelin ve özetlerin dolu haliyle gösterilebilmesi.
- **Sonuç:** Örnek kayıtlar da çekirdek kurallardan geçirilerek oluşturulur; kurala uymayan örnek veri uygulamayı başlatmaz. T.C. numaraları 9 ile başlayan sıralı numaralardan kontrol basamağı hesaplanarak üretilir.

## KK-018 · Ana sitenin kapsamı ve sayfaları (KK-015'i günceller)
- **Tarih:** 2026-12-11
- **Karar (proje sahibi):** Ana site, kooperatifin herkese açık tanıtım sitesidir ve yalnızca bilgi verir. Satış, sepet ve üretici girişi yoktur (KK-007, KK-010). Sayfalar: Ana sayfa, Hakkımızda, Nasıl ortak olunur, Alım noktası ve iletişim.
- **Ana sayfanın sırası:** açılış (görsel yer tutucu, kooperatif adı, tek cümlelik tanıtım) → "Günün alım fiyatı" kutusu → "Neden kooperatif?" (adil tartım, şeffaf fiyat, zamanında ödeme, ortaklık hakları) → nasıl ortak olunur özeti → alım noktası, çalışma saatleri, iletişim → alt bilgi.
- **Günün alım fiyatı:** Fiyat modülü henüz yok. Kutuda "Bugünün fiyatı henüz açıklanmadı" yazar. Fiyat modülü ayrıca konuşulacak; o zamana kadar bu kutuya kod bağlanmaz.
- **Proje sahibinin Claude'a bıraktığı noktalar (geçici, gözden geçirilecek):**
  - Duyurular kaldırılmadı. Ayrı menü maddesi yok; ana sayfada alım noktası bölümünün altında son duyurular listelenir. Tüm duyurular sayfası bu bölümden ve alt bilgiden açılır. Gerekçe: panelde çalışan bir işlev; kaldırılması KB-D kriterlerini de iptal ederdi.
  - "Ürün teslimi" sayfası kaldırıldı; içeriği (teslim adımları, gerekenler, fiş iptali) "Alım noktası ve iletişim" sayfasına taşındı.
- **Sonuç:** Eski adresler (`/Ortaklik`, `/Iletisim`, `/UrunTeslimi`) kaldırıldı. Yeni adresler: `/NasilOrtakOlunur`, `/AlimNoktasi`. Site henüz yayında olmadığı için yönlendirme konmadı.

## KK-019 · Görsel kimlik
- **Tarih:** 2026-12-11
- **Karar (proje sahibi):** Renk paleti (zemin, kabuk, kabuk-koyu, bordo, yeşil, metin, hata), yasaklar ve biçim kuralları `CLAUDE.md` → "Tasarım kuralları" bölümündedir. Renkler `wwwroot/css/site.css` içinde CSS değişkeni olarak tanımlıdır.
- **Panel:** Veri giriş ekranı gibi davranır (GOV.UK Design System ve Tabler dili). Bordo yalnızca birincil aksiyonlarda.
- **Ana site:** Beyaz zemin, kabuk renkli şeritler, bordo vurgu. Gerçek fotoğraf gelene kadar düz renkli yer tutucu.
- **Uygulamada verilen küçük kararlar (proje sahibi Claude'a bıraktı):** Panelin üst şeridi `--metin` rengindedir (GOV.UK'deki koyu üst şerit gibi). Bordo butonun üzerine gelme hali için bir koyu ton (`--bordo-koyu`) eklendi. Soluk metin `--metin` renginin saydam halidir. Hata ikonu CSS ile eklenen bir SVG uyarı üçgenidir; emoji kullanılmaz. "Günün alım fiyatı" kutusu fiyat açıklanmadığı sürece nötrdür, yeşil yalnızca fiyat açıklandığında kullanılır.

## KK-020 · Ana sitenin yeniden tasarımı: yoğun yeşil ve gerçek görseller (KK-019'u günceller)
- **Tarih:** 2026-12-11
- **Karar (proje sahibi):**
  - Ana sitenin tasarım dili için nutnutshop.com örnek alınır. Yalnızca yapı alınır; logo, metin ve birebir düzen kopyalanmaz.
  - Renkler KK-019 paletinden gelir, ancak yeşil ana sitede daha yoğun kullanılır.
  - Proje sahibinin verdiği görseller kullanılır: ham fıstık (`slayt-2.webp`), kuru fıstık (`slayt-1.webp`), kâsede fıstık (`karsilama-2.webp`).
- **Uygulama (proje sahibi Claude'a bıraktı, gözden geçirilecek):**
  - Referans siteden alınanlar: üstte ince sabit bilgi şeridi, ortada logo ve altında menü, büyük harfli ve hafif aralıklı başlıklar, görselli ürün karoları, ikonlu dört özellik kartı.
  - Alınmayanlar: kayan yazı bantları ve döner galeriler, çünkü dekoratif animasyon yasak.
  - Yeşil ana sitede kimlik rengi olarak kullanılır: bilgi şeridi, logo, açılış alanı, fiyat kutusunun başlık bandı, bölüm başlığı çizgileri, ortaklık şeridi, iç sayfa başlıkları ve alt bilgi.
  - Panelde yeşil yalnızca olumlu durum için kullanılmaya devam eder.
  - Bordo birincil butonda kalır.
  - Açılış iki sütundur: solda düz yeşil metin alanı, sağda kâse görseli. Görsel 656 px olduğu için tam genişliğe gerilmez.
  - Ana sayfaya fiyat kutusundan sonra "Siirt fıstığı" bölümü (ham ve kuru hali) eklendi. KK-018'deki sıranın geri kalanı değişmedi.
- **Not:** Verilen görseller yapay zekâyla üretilmiş görünüyor. CLAUDE.md'deki görsel kuralı buna göre güncellendi: proje sahibinin verdiği görseller kullanılır, Claude kendi başına stok ya da yapay görsel eklemez.

## KK-021 · Ham → kuru fıstık kaydırma geçişi (KK-020'yi günceller)
- **Tarih:** 2026-12-11
- **Bağlam:** Ham (`slayt-2`) ve kuru (`slayt-1`) fıstık görselleri aynı kadrajda.
- **Karar (proje sahibi):** İki görsel ana sayfada aynı yerde üst üste durur. Başta ham hali görünür, aşağı kaydırdıkça kuru hali belirir. Görseller kutu veya kart içinde gösterilmez.
- **Kural istisnası:** CLAUDE.md dekoratif animasyonu yasaklar. Bu geçiş içerik taşıdığı (fıstığın ham ve kuru hali) ve proje sahibi istediği için tek istisnadır. Kendi kendine oynamaz, yalnızca kaydırmaya bağlıdır.
- **Uygulama (Claude):**
  - Bölüm ekrana sabitlenir; görsel ve açıklama metni birlikte değişir.
  - Küçük bir "Ham ─ Kuru" ilerleme çizgisi gösterilir.
  - JavaScript yoksa ya da tarayıcıda "hareketi azalt" açıksa iki görsel yan yana, durgun gösterilir.
- **Güncelleme (2026-12-11, proje sahibi):** Geçiş artık kaydırmayla adım adım ilerlemez, çünkü arada yarım kalıyordu. Kaydırma bir eşiği geçince geçiş yaklaşık 0,7 saniyede kendiliğinden tamamlanır; geri kaydırınca ham hale aynı şekilde döner. Kesik bir değişim değil, yumuşak bir geçiş; başka bir dokunuş gerekmez. Claude'un ayrıntıları: kuruya %45'te geçer, hama %30'un altında döner. Aradaki pay, eşikte ileri geri titremeyi önler.

## KK-022 · Ana sitede renklerin dengeli kullanımı (KK-020'yi günceller)
- **Tarih:** 2026-12-11
- **Karar (proje sahibi):** Ana sitede palet daha dengeli kullanılır; yeşil tek başına baskın olmaz.
- **Uygulama (proje sahibi Claude'a bıraktı):**
  - **Yeşil (kimlik):** logo, açılış alanı, "Günün alım fiyatı" başlığı, özellik ikonları, Ham ─ Kuru çizgisi.
  - **Bordo (vurgu):** üstteki bilgi şeridi, birincil butonlar, menüde seçili sayfa, bölüm başlıklarının altındaki kısa çizgi, adım numaraları, bağlantılar.
  - **Kabuk (şerit):** ortaklık özeti bölümü, iç sayfaların başlık şeridi.
  - **Kabuk-koyu (çizgi):** alım noktası maddelerinin üst çizgisi, adım kutularının çerçevesi.
  - **Metin:** alt bilgi zemini.
  - "Neden kooperatif?" bölümü beyaz zemine alındı; özellikler kart içinde değil.
- **Güncelleme (2026-12-11, proje sahibi):** Alt bilgi koyu metin rengi yerine bordo zeminli olur; üstteki bilgi şeridiyle aynı ton kullanılır.

## KK-023 · Açılış görseli: arka planı saydam kâse (KK-020'yi günceller)
- **Tarih:** 2026-12-11
- **Karar (proje sahibi):** Açılıştaki kâse görseli (`karsilama-2.webp`) yerine `slayt-3.webp` kullanılır; beyaz arka planı silinir.
- **Uygulama (Claude):**
  - Kenara bağlı beyaz alan saydam yapıldı. Nesnenin içindeki açık renkli kısımlar korundu.
  - Kenarlar 2 piksel yumuşatıldı ve boş kenarlar kırpıldı: 1080×1080 → 952×945.
  - Dosya `wwwroot/img/fistik-kase.webp` olarak, kayıplı webp (kalite 85, saydamlıklı) kaydedildi.
  - Görsel açılışta kırpılmadan, alana sığdırılarak gösterilir.
  - `karsilama-2.webp` sitede artık kullanılmıyor; kök klasörde duruyor.
- **Güncelleme (2026-12-11, proje sahibi):** Görselin bulunduğu yarının yeşil zemini kaldırıldı; görsel beyaz zeminde duruyor. Yeşil yalnızca metin tarafında kalıyor. Claude'un ayrıntıları: yeşil alan sol kenarda boşluk bırakmasın diye açılıştaki 1320 piksel genişlik sınırı kaldırıldı, yeşil ekranın sol yarısını tam kaplıyor. Görselin en fazla 660 piksel genişlik sınırı korunuyor. Açılışın altına ince bir kabuk-koyu çizgi eklendi.
- **Güncelleme 2 (2026-12-11, proje sahibi):** Açılış bölümünden yeşil tamamen kaldırıldı ve alttaki çizgi de silindi. Bölüm baştan sona beyaz zeminde. Claude'un ayrıntıları: yazılar metin rengine döndü; ikinci buton ("Alım noktası") çerçeveli nötr butona çevrildi; birincil buton bordo kaldı.
- **Güncelleme 3 (2026-12-11, proje sahibi, deneme):** Açılış bölümünün zemini kabuk rengi yapıldı. Claude'un ayrıntısı: çerçeveli butonun üzerine gelince zemin beyaz olur, kabuk zemin üzerinde fark görünsün diye.

## KK-024 · Logo ve kooperatifin adı
- **Tarih:** 2026-12-12
- **Karar (proje sahibi):**
  - Proje sahibinin yapay zekâyla hazırladığı logo (`Logo.png`) sitede kullanılır.
  - Logodaki "2007", proje sahibinin üniversitesinin kuruluş yılıdır. Metinlerde kuruluş yılı olarak kullanılmaz.
  - Kooperatifin adı logoya uyarlanır: **Siirt Fıstığı Kooperatifi**. Logoda çoğul ("Kooperatifleri") yazıyor; site tek bir kooperatifi anlattığı için ad tekil seçildi.
- **Uygulama (Claude):**
  - Logonun arka planı zaten saydamdı. Site için küçük sürümler üretildi: `wwwroot/img/logo-256.webp`, sekme simgesi `logo-32.png` ve Apple cihazlar için `logo-180.png`. ASP.NET şablonundan kalan `favicon.ico` silindi.
  - Logo şu yerlerde kullanılır: ana sitenin üst kısmı (logo ve yanında ad), panelin giriş sayfası, tartım fişi, sekme simgesi.
  - Logo alt bilgide kullanılmaz: zemin bordo olduğu için logodaki bordo hilal kaybolur.
  - Logonun içindeki yazı küçük boyutta okunmadığı için ad, logonun yanında metin olarak da yazılır.
  - Eski ad ("Fıstık Tarım Satış Kooperatifi") sayfalardan kaldırıldı. Eski karar kayıtlarında geçtiği yerler tarihsel kayıt olduğu için değiştirilmedi.
- **Güncelleme (2026-12-12, proje sahibi):** `Logo.png` yeni sürümüyle değiştirildi. Logodaki ad artık tekil ("Siirt Fıstığı Kooperatifi") ve sitedeki adla birebir aynı. Logo, üst kısımda ortada değil sol kenarda kullanılır. Claude'un ayrıntıları: küçük sürümler yeni dosyadan yeniden üretildi. Menü ve "Personel girişi" aynı satırda sağa alındı; "Personel girişi" ince bir çizgiyle menüden ayrılır. Mobilde menü düğmesi sağda durur ve menü alta açılır.
- **Ek (2026-12-12, Claude):** Proje sahibi uygulamayı her seferinde istemle başlatmak istemediği için kök klasöre `calistir.bat` eklendi. Çift tıklanınca siteyi başlatır ve tarayıcıda http://localhost:5278 adresini açar.

## KK-025 · Sabit üst kısım, menü ve sayfa geçişleri, girişten ana siteye dönüş
- **Tarih:** 2026-12-12
- **Karar (proje sahibi):**
  - Ana sitenin üst kısmı (logo ve menü) kaydırınca kaybolmaz.
  - Menü başlıkları arasında geçiş akıcı olur. Seçili başlığın altındaki bordo çizgi "çat diye" değişmez; sayfalar da aynı şekilde yumuşak geçer.
  - Personel giriş ekranından ana siteye dönülebilir.
  - Bu geçişler, dekoratif animasyon yasağına KK-021'den sonraki ikinci istisnadır.
- **Uygulama (Claude):**
  - Üst kısım ekranın üstüne yapışır. Bilgi şeridi kayıp gider. 80 pikselden fazla kaydırınca logo küçülür (72 → 48 piksel), en üste dönünce büyür; ekranda daha az yer kaplasın diye. Ana sayfadaki fıstık geçişi ve bağlantıyla gidilen bölümler üst kısmın altında kalmayacak şekilde kaydırılır.
  - Menüde bordo çizgi, üzerine gelince soldan uzar (yaklaşık 0,3 sn); seçili sayfada tam durur.
  - Sayfalar arası geçiş tarayıcının görünüm geçişi özelliğiyle yapılır (`wwwroot/css/sayfa-gecisi.css`): içerik kısa bir solmayla değişir (0,24 sn), üst kısım yerinde kalır, bordo çizgi eski başlıktan yenisine kayar. Chrome, Edge ve Safari destekler; Firefox'ta sayfa geçişsiz, normal açılır. Yalnızca ana sitede geçerlidir; panel veri giriş ekranı olduğu için hızlı ve geçişsiz kalır.
  - "Hareketi azalt" açıksa bu geçişlerin hiçbiri oynamaz.
  - Panelde giriş yapılmamışken (giriş ve ilk kurulum sayfaları) üst şeritte "Ana siteye dön" bağlantısı görünür. Giriş formunun altına da ana sayfa bağlantısı eklendi.

## KK-026 · Giriş sayfasında logo ve renk uyumu
- **Tarih:** 2026-12-12
- **Karar (proje sahibi):** Personel giriş sayfası, logo ve renkler bakımından ana siteyle uyumlu olur.
- **Uygulama (Claude):**
  - Bu görünüm giriş yapılmamışken açılan sayfalarda geçerli: giriş ve ilk kurulum. Giriş yapıldıktan sonraki panel ekranları değişmedi; veri giriş ekranı olarak kalıyor.
  - Üstte ana sitedeki gibi beyaz şerit var. Logo ve ad solda, sağda "Ana siteye dön" bağlantısı. Şeridin üst kenarında ince bordo çizgi var (ana sitedeki bordo bilgi şeridinin karşılığı).
  - Zemin kabuk rengi. Form, kabuk-koyu çizgili tek bir beyaz kutunun içinde. Başlık büyük harfle yazılı, altında bordo kısa çizgi var. Giriş butonu bordo, alt bilgi bordo.
  - KK-025'te panel üst şeridine eklenen "Ana siteye dön" bağlantısı bu yeni üst kısma taşındı. Formun içindeki büyük logo kaldırıldı; logo artık üst kısımda.
- **Güncelleme (2026-12-12, proje sahibi):** Kabuk rengindeki geniş, boş zemin gözü yorduğu için aynı renklerle başka bir düzen denendi. Claude'un uygulaması:
  - Geniş ekranda sayfa ikiye bölünür. Solda kabuk zeminde "Alım paneli" başlığı ve kâse görseli, sağda beyaz zeminde form durur; form kutusu kaldırıldı.
  - Kabuk artık boş bir zemin değil, görselin arka planı.
  - 992 pikselin altında yalnızca form, beyaz zeminde görünür.
- **Güncelleme 2 (2026-12-12, proje sahibi):**
  - Giriş sayfasının sol yarısında artık `karsilama-2.webp` görseli kullanılıyor (bakır kâsede fıstık, çay, çuval). Görsel sol yarıyı tamamen kaplıyor.
  - Görsel site için `wwwroot/img/fistik-sofra.webp` adıyla kopyalandı.
  - "Alım paneli" tanıtımı sol altta, düz beyaz bir kutuda duruyor. Kutunun üst kenarında bordo çizgi var; ana sayfa açılışıyla aynı dil.
  - **Açık nokta:** görsel 656×656 piksel. Sol yarıyı kaplamak için büyütülüyor: 1440 piksel ekranda yaklaşık 1,1 kat, 1920 piksel ekranda yaklaşık 1,5 kat. "Görseller kendi boyutundan büyük gösterilmez" kuralıyla çelişiyor. Daha büyük bir sürüm gelirse değiştirilir.

## KK-027 · Her ekran boyutuna uyum
- **Tarih:** 2026-12-12
- **Karar (proje sahibi):** Site her ekran boyutunda düzgün görünür. Küçük ekranda menü görünür olur; büyük ekranda yanlar boş kalmaz.
- **Uygulama (Claude):**
  - Küçük ekranda menü düğmesinin simgesi hiç çizilmiyordu: Bootstrap simgesi yalnızca `.navbar` içinde çalışır. Düğme kendi simgesiyle ve yanında "Menü" yazısıyla yeniden yapıldı; açıkken simge çarpıya döner. Açılan menü tam genişlikte, rahat dokunulan satırlardan oluşur.
  - Menü 992 pikselin altında düğmenin arkasına girer (önceden 768). Orta genişlikte menünün iki satıra bölünmesi böylece önlendi.
  - Açılış bölümü kapsayıcının içine alındı: yazı logoyla aynı hizada başlar. Başlık ve yazı boyutu ekrana göre büyüyüp küçülür. Telefonda butonlar yan yana tam genişlikte durur, görsel küçülür.
  - Geniş ekranda ana sitenin ve giriş sayfasının içerik genişliği 1320 pikselden en çok 1520 piksele (1800 piksel ve üstünde 1680'e) çıkar. Kenarlarda her zaman boşluk kalır. Metin sayfalarında satır uzunluğu okunabilirlik için en çok 48rem (yaklaşık 770 piksel) ile sınırlı kalır.
  - Kısa sayfalarda alt bilgi ekranın altına yaslanır; altında beyaz boşluk kalmaz.
  - Telefon (390 piksel), tablet (900–1024) ve geniş ekran (1440, 1920) görünümleri Edge ekran görüntüleriyle kontrol edildi.

## KK-028 · Açılışta tam genişlik fıstık dalı fotoğrafı (deneme)
- **Tarih:** 2026-12-12
- **İstek (proje sahibi):** Yeni eklenen fotoğraf (`siirt-fistigi-aa-1908065.jpg`), üst kısmın altındaki ilk bölümde, bölümün tamamını kaplayacak şekilde denenir.
- **Uygulama (Claude, deneme):**
  - Fotoğraf `wwwroot/img/fistik-dal.webp` olarak kaydedildi (1280×720, kalite 82).
  - Fotoğraf bölümün tamamını kaplar. Yazı ve butonlar solda, düz beyaz bir kutuda durur; kutunun üst kenarında bordo çizgi var. Gradyan ya da cam efekti kullanılmadı.
  - Telefonda fotoğraf üstte 16:9 bant olur; yazı altında, kabuk zeminde durur.
  - Kâse görseli (`fistik-kase.webp`) açılıştan kalktı; dosya duruyor (giriş sayfasında kullanılıyor).
- **Açık noktalar:**
  - Fotoğraf 1280 piksel genişliğinde. 1280 pikselden geniş ekranlarda bölümü kaplamak için büyütülüyor; 1920 piksel ekranda yaklaşık 1,5 kat. Bu, "görseller kendi boyutundan büyük gösterilmez" kuralıyla çelişiyor ve hafif yumuşaklık görünüyor.
  - Dosya adı, fotoğrafın bir haber ajansına (AA) ait olabileceğini düşündürüyor. Kullanım hakkı proje sahibince kontrol edilmeli.

## KK-029 · Ürün türü: ham ve kuru alım, kooperatif tesisinde işleme (B-006'yı çözer)
- **Tarih:** 2026-12-12
- **Karar (proje sahibi):**
  - Kooperatif fıstığı iki hâlde satın alır:
    - **Ham (yaş):** dış kabuğu üstünde, dalından yeni toplanmış.
    - **Kuru:** dış kabuğu ayrılmış, kurutulmuş.
  - Ham gelen fıstığı kooperatif kendi tesisinde işler: soyma, yıkama, kurutma.
  - Ham ve kuru için ayrı günlük kilo alış fiyatı olur.
  - Fason işleme (üreticinin malını ücretle işleyip geri vermek) kapsam dışıdır.
- **Sonuç:**
  - Teslimat kaydında ürün türü (ham/kuru) zorunlu bilgidir.
  - Günlük fiyat iki kalemlidir.
- **Uygulama kararları (proje sahibi Claude'un önerilerini onayladı):**
  - Yeni tartım formunda ürün türü boş gelir. Personel her tartımda bilinçli seçer.
  - Ürün türü kayıttan sonra değiştirilemez. Yanlış seçildiyse kayıt gerekçeyle iptal edilip yenisi girilir (KB-T-11 ile aynı ilke).
  - Günlük özette ham ve kuru net miktar ayrı gösterilir; iki ürünün kilosu toplanmaz.
  - Ham ve kuru için dara ve azami ağırlık kuralları şimdilik aynı kalır (B-008 açık).
- **Ana siteye etkisi:**
  - KK-021'deki ham → kuru geçiş bölümünün metni kooperatifin işleme rolüne göre yeniden yazıldı: "Ham da getir, kuru da".
  - Bölümün yüksekliği yarıya indi. Geçişte eski metin tamamen kaybolduktan sonra yenisi gelir.
  - Geçiş mobilde ve "hareketi azalt" açıkken kapalıdır; iki aşama alt alta, durgun gösterilir.
  - "Günün alım fiyatı" kartı iki satırlı oldu: ham (yaş) ve kuru, ₺/kg.
  - Alım noktası ve Hakkımızda sayfalarındaki "yalnızca kuru" izlenimi veren metinler düzeltildi.
- **Uygulama notu (Claude):** Form okuyucusunun (model bağlama) hata mesajları Türkçeleştirildi (`Program.cs`). Örneğin tanımsız bir ürün türü değeri gelirse "… değeri geçerli değil" yazar; önceden İngilizce çıkıyordu. Veritabanı şeması değiştiği için `siirtfistik.db` silindi; ilk açılışta yeniden kurulum gerekir.

## KK-030 · Ham/kuru bölümünde yeni içerik ve yazı biçimi, örnek fiyatlar
- **Tarih:** 2026-12-12
- **Karar (proje sahibi):**
  - Ana sayfadaki ham → kuru kaydırma animasyonu korunur: görsel geçişi ve kaydırma mantığı aynen kalır. Yalnızca içerik ve yazı biçimi değişir.
  - Bölüm başlığı ve HAM—KURU ilerleme çubuğu kaldırılır.
  - Her aşamada en üstte çok büyük tek kelime yer alır: "HAM" bordo, "KURU" yeşil, Archivo 800, ekran genişliğine göre ölçeklenir.
  - Kelimenin altında üç satır bilgi gelir (16 px, normal kalınlık, metin rengi).
  - En altta büyük rakamla örnek fiyat ve "örnek fiyat · günlük ilan edilir" notu durur.
  - Örnek fiyatlar: ham (yaş) 400 ₺/kg, kuru 1.000 ₺/kg. Aynı değerler "Günün alım fiyatı" kartında "örnek fiyat" notuyla gösterilir.
  - Fiyatlar tek bir yerde tanımlanır. Günlük fiyat modülü yazılmaz.
  - Yazı tipi: Archivo projenin içine konur (A seçeneği). Dışarıdan bağlantıyla yükleme (B) ve sistem fontuyla yaklaşma (C) seçilmedi.
- **Uygulama (Claude):**
  - Archivo'nun yalnızca 800 kalınlıktaki Latin alt kümesi `wwwroot/fonts/archivo-800-latin.woff2` olarak eklendi (14 KB, Google Fonts'tan bir kez indirildi). Lisansı `wwwroot/fonts/OFL.txt` (SIL Open Font License 1.1). Site açılırken dışarıya istek gitmez.
  - Archivo yalnızca HAM/KURU kelimelerinde ve aşamalardaki fiyat rakamlarında kullanılır. Diğer her yerde sistem fontları kalır.
  - Örnek fiyatlar `appsettings.json` → `OrnekFiyatlar` (`HamTlKg`, `KuruTlKg`) bölümünde tanımlı. `OrnekFiyatAyarlari` sınıfıyla okunur; fiyat kartı ve aşamalar aynı değeri kullanır. Günlük fiyat modülü yazılınca bunun yerine geçecek.
  - Görünür bölüm başlığı kaldırıldı. Ekran okuyucular için gizli bir başlık ("Ham ve kuru fıstık alımı") bırakıldı.
  - Mobilde ve "hareketi azalt" açıkken iki aşama alt alta, durgun görünür (KK-029'daki gibi).
  - Test projesi yalnızca çekirdeği kapsadığı için KB-S-02 elle ve ekran görüntüsüyle doğrulandı.

## KK-031 · Inter yazı tipi, başlık biçimi, ham/kuru kaydırma mesafesi, içerik genişliği (KK-030'un yazı tipi kısmını değiştirir)
- **Tarih:** 2026-12-12
- **Karar (proje sahibi):**
  - **Yazı tipi:** sitenin başlık ve gövde yazı tipi Archivo yerine Google Fonts'tan Inter olur.
  - **Başlık biçimi:**
    - Başlıklar büyük harfe çevrilmez.
    - 600 kalınlık, harf aralığı −0.02em, satır yüksekliği 1.1.
    - İki satırlı başlıklarda ikinci satır daha açık tonda olabilir (`.baslik-ikincil`).
    - Yalnızca HAM ve KURU kelimeleri büyük harf ve 800 kalınlıkta kalır.
  - **Ham/kuru bölümü:**
    - Animasyon mantığı korunur. Her aşama yaklaşık bir ekran boyu kaydırma kaplar; bölüm toplamı yaklaşık 200–220vh olur.
    - İçerik sabit kapsayıcıda, ekranın dikeyde ortasında durur; kaydırırken boş beyaz alan görünmez.
    - Geçiş aşama sınırında ani değil, kısa bir aralıkta yumuşak olur.
  - **Genişlik:**
    - Ana sitenin içerik kapsayıcısı en çok yaklaşık 1280 piksel, yan boşluk `clamp(24px, 5vw, 64px)`.
    - Ham/kuru bölümünde metin ve görsel iki eşit sütun, aralarında geniş boşluk (64–96 px). Metin satırları en çok yaklaşık 60 karakter.
    - Görselin boyutu değişmez.
  - Mobilde ve "hareketi azalt" açıkken iki aşama alt alta, durgun kalır.
- **Uygulama (Claude):**
  - **Inter dosyaları:**
    - KK-030'daki "dışarıya istek yok" ilkesiyle tutarlı olsun diye Inter Google Fonts'tan bir kez indirilip projenin içine kondu: `wwwroot/fonts/inter-latin.woff2` ve `inter-latin-ext.woff2`. Değişken ağırlık 400–800, toplam yaklaşık 130 KB.
    - Latin-ext alt kümesi Türkçe harfler (ğ, ş, ı, İ) ve ₺ için gerekli.
    - Lisans `wwwroot/fonts/OFL.txt` (SIL OFL 1.1). Archivo dosyaları kaldırıldı.
  - **Inter'in kapsamı:** Inter gövde yazı tipi olarak panelde de geçerlidir, çünkü iki taraf aynı stil dosyasını kullanır. Paneldeki başlık biçimi değişmedi.
  - **Büyük harf:**
    - Menü, küçük üst etiketler, alt bilgi başlıkları ve fiyat kartı başlık bandı büyük harf kaldı; istek yalnızca başlıklar içindi.
    - Logodaki ad da büyük harf kaldı.
  - **Başlıklardaki uygulama:**
    - Açılış başlığında ikinci satır ("Kooperatifi") açık tonda gösterilir.
    - Giriş sayfasının başlıkları da aynı biçime geçti.
    - Aşamalardaki fiyat rakamları 700 kalınlıkta, çünkü 800 yalnızca HAM/KURU için.
  - **Kaydırma:**
    - Bölüm 220vh oldu. Sahne ekranı doldurur, içerik dikeyde ortalanır.
    - Kuruya geçiş eşiği ortaya alındı: ileri %50, geri %40.
    - Geçiş, eşikte başlayan 0,6 saniyelik yumuşak solmayla tamamlanır. KK-021'deki "geçiş başlayınca kendi tamamlanır" mantığı korundu.
  - **Kapsayıcı:**
    - KK-027'deki 1520/1680 piksellik geniş ekran kapsayıcısı, istenen 1280 piksel ve esnek yan boşlukla değiştirildi.
    - Görsel boyutları (ham/kuru en çok 420 piksel, sabitlenmiş hâlde ekran yüksekliğinin en çok yarısı) değişmedi.

## KK-032 · Inter geri alındı (KK-031'in yazı tipi kısmını geri alır)
- **Tarih:** 2026-12-12
- **Karar (proje sahibi):** KK-031'deki yazı tipi değişikliği geri alınır. Yalnızca yazı tipi; başlık biçimi kalır.
- **Sonuç:**
  - Yazı tipleri KK-030'daki hâline döndü: sitede ve panelde sistem fontları; ana sayfadaki HAM/KURU kelimeleri ve aşama fiyat rakamlarında Archivo 800.
  - Inter dosyaları kaldırıldı. Archivo dosyası (`wwwroot/fonts/archivo-800-latin.woff2`) ve lisansı (`OFL.txt`) geri kondu.
  - KK-031'in başlık biçimi korunur: büyük harfe çevirme yok, 600 kalınlık, −0.02em harf aralığı, 1.1 satır yüksekliği, `.baslik-ikincil`. HAM/KURU büyük harf ve 800 kalınlıkta.
  - KK-031'in kaydırma ve genişlik kısımları da değişmeden kalır.

## KK-033 · Yönetici rolü, personel pasifleştirme, duyuru arşivi ve silme (KK-013'ü değiştirir)
- **Tarih:** 2026-12-12
- **Bağlam:** Proje sahibi iki eksik gördü: personeli yine personel ekliyordu ve duyuru silinemiyordu. KK-013 (tek personel rolü) ve KB-D-03 ("duyuru silinmez") bunlarla çelişiyordu.
- **Kararlar (proje sahibi):**
  - **Giriş:** Ayrı bir yönetici giriş sayfası yoktur. Herkes aynı giriş sayfasını kullanır; rolü sistem ayırır. *(KK-034 ile değişti: giriş sayfasında iki sekme.)*
  - **İzin modeli:** İki sabit rol vardır, işlem bazlı izin kutucukları yoktur.
    - Yönetici her işlemi yapar ve personeli yönetir.
    - Personel tartım, teslimat, üretici ve duyuru işlerini yapar; personel ekleyemez.
  - **Duyuru:** Hem arşivleme (geri alınabilir) hem kalıcı silme vardır. İkisini de her personel yapabilir.
  - **Personel ekranı:** Yönetici personeli pasifleştirebilir. Parola sıfırlama ve sonradan rol değiştirme bu adımda istenmedi.
- **Uygulama (Claude):**
  - **İlk hesap:** İlk kurulumda açılan hesap yöneticidir.
  - **Yeni hesap:** Yönetici yeni hesap eklerken rolünü seçer; varsayılan personeldir. Rol değiştirme olmadığı için ikinci bir yönetici ancak bu yolla eklenebilir.
  - **Pasifleştirme kuralları:**
    - Hesaplar silinmez, pasifleştirilir; böylece kayıtlardaki "kaydeden personel" izlenebilir kalır (KB-T-14).
    - Pasif hesap yeniden etkinleştirilebilir.
    - Kişi kendi hesabını pasifleştiremez ve sistemde en az bir etkin yönetici kalır. Kural çekirdekte (`PersonelKurallari`) durur ve test edilir.
  - **Oturum denetimi:** Her istekte hesabın etkin olduğu ve rolünün değişmediği denetlenir. Pasifleştirilen personelin açık oturumu bir sonraki istekte kapanır.
  - **Yetki politikası:** Personel sayfası "Yonetici" politikasıyla korunur, yani yetki yalnızca menüyü gizleyerek sağlanmaz; doğrudan adres ve form gönderimi de engellenir. Yetkisiz giriş `/panel/yetkiyok` sayfasına yönlenir.
  - **Duyuru arşivi:**
    - Arşivlenen duyuru yayından da kalkar ve doğrudan yayımlanamaz; önce arşivden çıkarılır.
    - Arşivden çıkan duyuru "yayında değil" olarak döner.
  - **Kalıcı silme:** Silme ayrı bir onay sayfasından yapılır; JavaScript onay kutusu kullanılmadı (GOV.UK örneği).
  - **Veritabanı:** Şema değişti (`Personel.Rol`, `Personel.EtkinMi`, `Duyuru.ArsivdeMi`); `siirtfistik.db` silindi, ilk kurulum yeniden yapılır.
- **Değişen kriterler:** KB-P-02 ve KB-P-03 değişti; KB-P-05 ve KB-P-06 eklendi. KB-D-03'teki "duyuru silinmez" cümlesi kaldırıldı; KB-D-08 ve KB-D-09 eklendi. B-005'e not düşüldü.

## KK-034 · Giriş sayfasında personel ve yönetici sekmeleri (KK-033'ün giriş kısmını değiştirir)
- **Tarih:** 2026-12-12
- **Bağlam:** KK-033'ten sonra proje sahibi giriş sayfasında personel girişinin ayrıca görünmediğini belirtti. Tek giriş formunda hangi rolle girildiği belli değildi.
- **Karar (proje sahibi):** Giriş sayfasında "Personel girişi" ve "Yönetici girişi" diye iki seçenek olur. Hesap yalnızca kendi rolünün sekmesinden girer; yanlış sekmeden giren hata alır.
- **Uygulama (Claude):**
  - **Sayfa ve adresler:** İki ayrı sayfa yerine tek sayfada iki sekme vardır. Adresler:
    - Personel girişi (varsayılan): `/panel/giris`
    - Yönetici girişi: `/panel/giris?rol=Yonetici`
  - **Sekmelerin çalışması:**
    - Sekmeler düz bağlantıdır, JavaScript gerektirmez.
    - Seçili sekmenin altında bordo çizgi vardır.
    - Başlık, açıklama ve düğme metni sekmeye göre değişir.
  - **Yanlış sekme:**
    - Rol denetimi parola doğrulandıktan sonra yapılır. Böylece hesabın rolü yalnızca parolayı bilen kişiye söylenir.
    - Mesaj doğru sekmeyi gösterir (ör. "Bu bir yönetici hesabı. "Yönetici girişi" sekmesinden girin.").
  - **Diğer ayrıntılar:**
    - Tanımsız bir `rol` değeri personel sekmesi sayılır.
    - Giriş sonrası dönülecek adres (`ReturnUrl`) iki sekmede de korunur.
  - **Kural:** Kural çekirdekte durur (`PersonelKurallari.GirisSekmesiUygunMu`) ve KB-P-07 testleriyle denetlenir.

## KK-035 · Tam genişlikte üst kısım, panelde logo ve yeşil menü bandı, profil sayfası
- **Tarih:** 2026-12-12
- **Bağlam:**
  - Geniş ekranda (1920 piksel) logo ve menü 1280 piksellik kapsayıcıda kaldığı için yanlarda 320'şer piksel boşluk vardı.
  - Panelin üst şeridi paletten çıkarılmış koyu tondaydı (metin rengi) ve logo yoktu.
  - Personelin kendi parolasını değiştirebileceği bir yer yoktu.
- **Kararlar (proje sahibi):**
  - **Üst kısım:** Yalnızca logo ve menünün olduğu üst kısım kenarlara yaklaşır; sayfa içeriği 1280 pikselde kalır. Aynısı giriş sayfası için de geçerlidir.
  - **Panel üst kısmı:**
    - Panelde de logo kullanılır.
    - Koyu şerit kaldırılır; panelin bant kısımlarında yeşil kullanılır.
    - Bu, "panelde yeşil yalnızca olumlu durum" kuralını genişletir (CLAUDE.md güncellendi).
  - **Profil:** Panele Profil sayfası eklenir. Sayfada şunlar olur:
    - Parola değiştirme
    - Ad soyad düzenleme
    - Hesap bilgileri ve son işlemler
- **Uygulama (Claude):**
  - **Üst kısmın genişliği:** Üst kısım tam genişliktedir, yan boşluk `clamp(24px, 5vw, 64px)`. Sitede bilgi şeridi ve alt bilgi değişmedi.
  - **Panel üst kısmının düzeni:**
    - Üstte beyaz bir satır vardır. Solda logo durur ("Siirt Fıstığı / Kooperatifi · Alım paneli"); sağda "Siteyi aç", kişinin adı (yöneticide "Yönetici" etiketiyle) ve Çıkış düğmesi.
    - Altında yeşil bir menü bandı vardır. Bağlantılar beyaz ve büyük harftir; seçili sayfanın altında beyaz çizgi olur.
  - **Logo neden yeşil bantta değil:** Logo yeşil zemine konmadı, çünkü logonun yeşil halkası ve yeşil adı o zeminde kaybolur. Bu yüzden logo beyaz satırda, yeşil yalnızca menü bandında.
  - **Profil sayfası (`/panel/profil`):**
    - Kişinin adına tıklanınca açılır. Herkes yalnızca kendi profilini görür.
    - Kullanıcı adı değiştirilemez, çünkü kayıtlarda "kaydeden personel" olarak saklanır.
    - Ad soyad değişince üstteki ad hemen güncellenir.
    - Yeni parola mevcut paroladan farklı olmalıdır.
    - Son işlemler, kişinin kaydettiği son 10 tartımdır; toplam tartım sayısı da gösterilir.
  - **Kurallar:** Çekirdekte durur (`PersonelKurallari.AdSoyadHatalari`, `ParolaDegisikligiHatalari`). Parola uzunluğu sınırı (8) artık tek yerde tanımlıdır.

## KK-036 · Kalite, günlük fiyat, avans ve kesintiler, toplu ödeme, depo stoku, raporlar, üretici bakiyesi
- **Tarih:** 2026-12-20
- **Bağlam:**
  - Hafta 3 slayt 24'teki problem tanımı sekiz konu sayar: üretici kaydı, kantar tartımı, kalite sınıflandırması, günlük fiyat, avans ve kesintiler, ödeme, depo stoku, raporlama.
  - Sistemde yalnızca üretici kaydı ve tartım vardı. Teslimatlar "Tartıldı" durumunda kalıyordu.
  - Hafta 6 notundaki değişmez: "bir üreticiye yapılan toplam ödeme, teslim aldığı ürünün değerinden fazla olamaz". Hafta 7'de dış sistemler kantar ve banka olarak geçer.
  - Problem tanımı belgesi ve gizli testlerin dayandığı "arayüz sözleşmesi" klasörde yok.
- **Kararlar (proje sahibi):**
  - **Fiyat:**
    - Teslimata tartım gününün fiyatı uygulanır (B-003 kapandı).
    - Yönetici her gün dört fiyat girer: Ham, Kuru A, Kuru B, Kuru C.
    - Ham fıstık tek fiyattandır (B-007 kapandı).
  - **Kalite:**
    - Eksper nem ve çıtlak oranını ölçer; sınıfı sistem hesaplar.
    - Standart nemin üstündeki nem ağırlıktan düşülür. Red sınırı vardır. Sınıf yalnızca kuru fıstıkta uygulanır.
    - Kaliteyi her personel girebilir. Giren kişi eksper olarak saklanır ve yöneticiye kalite listesinde ve fişte gösterilir (imzalı eksper raporu gibi, hesap verebilirlik için).
  - **Kesintiler:** Stopaj, borsa tescil ve Bağ-Kur oranları ayardan gelir, herkese aynı uygulanır. Örnek değerler: %2, %0,2, %1 (B-010).
  - **Avans:** Teslim edilen ürünün değeriyle sınırlıdır: ödenmemiş net değerin en çok %50'si.
  - **Ödeme:** Toplu liste, tek onay. Proje sahibi gerçek uygulamayı sordu; Claude müstahsil makbuzu ve toplu ödeme listesi uygulamasını anlattı.
  - **Stok:** Satış çıkışı ve işleme vardır: ham fıstık çıkar, kuru fıstık sınıfıyla girer.
  - **Üretici:**
    - "Ortak / Ortak değil" açıkça seçilir; listede ortaklık filtresi vardır.
    - Ek kimlik bilgisi Claude'un analiziyle belirlendi:
      - Herkese IBAN (ödeme banka ile yapılır).
      - Ortaklara ortaklığa giriş tarihi (zorunlu).
    - ÇKS numarası ve sermaye payı şimdilik eklenmedi.
- **Uygulama (Claude):**
  - **Kalite (`Cekirdek/Kalite`):**
    - Sınıf yalnızca çıtlak oranından gelir: A ≥ %80, B ≥ %60, altı C.
    - Nem ayrıca ağırlık düşümüyle işlenir. Böylece nem iki kez cezalandırılmaz. Soru örneğinde A için nem ≤ %7 de vardı; bu sapma bilerek yapıldı.
    - Düşüm = net × (nem − %7)/100, kuruşa yuvarlı.
    - Nem %12'nin üstündeyse teslimat "Kalite reddi" gerekçesiyle iptal olur; ölçüm saklanır.
    - Kalite bir kez girilir. Yanlışsa teslimat iptal edilip yeniden tartılır (tartım kuralıyla aynı).
    - Sınırlar ayardadır (`Kalite`, B-009).
  - **Fiyat:**
    - Her güne tek kayıt; ileri tarih girilemez.
    - A ≥ B ≥ C kuralı vardır.
    - Bir günün teslimatı ödeme listesine alınınca o günün fiyatı kilitlenir.
    - Fiyatı girilmemiş günün teslimatları ödeme listesine alınmaz; sayıları gösterilir.
  - **Kesintiler:**
    - Her teslimat için ayrı hesaplanır ve kuruşa yuvarlanır; ödeme satırı bunların toplamıdır.
    - Böylece borsa tescil listesi ile ödeme listesi kuruşu kuruşuna tutar.
  - **Avans:**
    - Avansı yalnızca yönetici verir (para çıkışı).
    - Avans sonraki ödeme listesinde netten düşülür. Liste geri çevrilirse avans yeniden açılır, onaylanırsa kapanır.
    - Açık avansı ürün değerinin üstüne çıkaracak teslimat iptali yapılmaz.
  - **Ödeme:**
    - Personel hazırlar; önce önizleme gösterilir.
    - IBAN'ı olmayan üretici ve açık avansı netini aşan üretici "atlanan" olarak gösterilir.
    - Teslimatın fiyatı ve hakedişi listeye alınınca dondurulur.
    - Yönetici onaylar ya da gerekçeyle geri çevirir. **Listeyi hazırlayan onaylayamaz (iki imza kuralı).**
    - Onaylı liste banka için CSV olarak alınır; bankaya gönderim sistem dışıdır.
  - **Değişmez (KB-O-10):** Ödenen net ile verilen avansların toplamı, ürünün net değerini aşmaz. Rastgele işlem sıralarıyla test edilir.
  - **Stok:**
    - Stok hareketlerin toplamıdır; hareketler silinmez.
    - Teslimat ödemeye esas ağırlığıyla girer.
    - Hiçbir kalem eksiye düşmez. Stok yetmiyorsa teslimat iptali de yapılmaz.
  - **Raporlar:**
    - Dönem raporu: alım tartım tarihine, ödemeler onay tarihine göre.
    - Borsa tescil listesi CSV olarak alınır.
  - **Üretici sayfası:** Döküm (hakedişle), bakiye kutusu, avanslar ve ödemeler.
  - **Ana sayfa:**
    - Ana sayfadaki fiyat kartı en son girilen fiyatı gösterir: Ham ve Kuru A/B/C.
    - Hiç fiyat yoksa ya da fiyat örnek veriyle girildiyse "örnek fiyat" yazar. Örnek veri fiyatları da `OrnekFiyatlar` ayarından gelir (KK-030).
  - **Panel:** Menüye Kalite, Fiyat, Ödemeler, Stok, Raporlar eklendi. Panoda bekleyen işler gösterilir.
  - **Kabul kriterleri:** KB-K, KB-F, KB-A, KB-O, KB-B, KB-DP, KB-R ve KB-U-09…11, KB-T-19…20. Testler bunlardan türetildi.

## KK-037 · Üretici girişi, yöneticinin verdiği ortak numarası, sitede "Giriş" ve "'dan başlayan" kuru fiyat
- **Tarih:** 2026-12-20
- **Bağlam:**
  - Proje sahibi, sitedeki "Personel girişi" yerine "Giriş" bağlantısı istedi. Açılan sayfada üretici girişi de olacak.
  - Üretici girişinde "ortak / ortak değil" seçilecek; ortak, kendisine verilen numarayı da girecek.
  - Bu karar, KK-010 ve KK-018'deki "üretici giriş yapmaz" hükmünü değiştirir. KK-015'teki "üretici bazında hiçbir bilgi gösterilmez" hükmü herkese açık site için geçerli kalır: üretici yalnızca oturum açınca, yalnızca kendi bilgisini görür.
  - Üreticinin sayfasında bakiyesi, ödemeleri ve IBAN'ı görünür. T.C. kimlik numarası gizli bir bilgi değildir, bu yüzden tek başına giriş için yetmez (KVKK).
- **Seçenekler ve kararlar (proje sahibi):**
  - **Kimlik doğrulama:**
    - Seçenekler: (a) Parola; ilk kodu personel verir · (b) Parolasız; T.C. + ortak no ya da fiş no · (c) Parola; ilk parolayı personel belirler.
    - **Karar (a).** Ortak, T.C., ortak no ve parolayla girer; ortak olmayan, T.C. ve parolayla girer. Personel bir kerelik giriş kodu verir; üretici bu kodla ilk girişte kendi parolasını belirler.
  - **Ortak numarasını kim verir:**
    - Seçenekler: (a) Yönetici verir, sistem üretir · (b) Yönetici elle yazar · (c) Personel yazar (önceki durum).
    - **Karar (a).** Ortaklığa kabul yönetim kurulunun işidir (4572 s. Kanun). Yeni üretici "ortak değil" kaydedilir. Kabulü yalnızca yönetici işler; numarayı sistem verir. KK-036'daki formdan ortaklık seçimi kaldırıldı.
  - **Üretici sayfasının içeriği:**
    - Seçenekler: (a) Önerilen içerik, yalnızca okunur · (b) Önerilen içerik + üretici IBAN'ını değiştirebilir · (c) Yalnızca teslimat ve bakiye.
    - **Karar (b).**
- **Proje sahibinin Claude'a bıraktığı uygulama seçimleri:**
  - **Giriş sayfası:**
    - Tek giriş sayfası `/giris` (eski adres `/panel/giris` de çalışır). Üç sekmesi var: Üretici, Personel, Yönetici.
    - Sitedeki "Giriş" bağlantısı Üretici sekmesini açar. Panelden yönlendirilen kişi Personel sekmesini görür.
    - Menüde oturum açmış üreticiye "Hesabım", personele "Panel" yazar.
  - **Giriş kodu:**
    - 8 karakterden oluşur ve karıştırılabilecek karakterler (0/O, 1/I/L, 8/B) kullanılmaz. 7 gün geçerlidir ve bir kez kullanılır.
    - Kod yalnızca özet olarak saklanır ve verildiği anda bir kez gösterilir.
    - Yeni kod verilince eski parola geçersiz olur ve açık oturum kapanır; unutulan parola da böyle sıfırlanır.
    - Kodu her personel verebilir. Kodu kimin verdiği kaydedilir.
  - **Hatalı giriş:**
    - Hata mesajı hangi bilginin yanlış olduğunu söylemez. Kayıtlı olmayan T.C. için de aynı mesaj çıkar, böylece kimin üretici olduğu anlaşılmaz.
    - 5 hatalı denemede (parola ve kod denemeleri birlikte sayılır) giriş 15 dakika kapanır.
  - **Ortak numarası:**
    - Kayıtlı en büyük sayısal numaranın bir fazlası, en az 4 hane (0001, 0002…).
    - Girişte baştaki sıfırlar önemsenmez ("13" = "0013").
    - Kabul tarihi ileri bir tarih olamaz; kabulü işleyen yönetici kaydedilir.
    - Örnek verideki "O-001" biçimi "0001" yapıldı.
  - **Yetki:**
    - Panel yalnızca personel ve yöneticiye, Hesabım yalnızca üreticiye açıktır.
    - Üretici adreste kimlik görmez. Başka üreticinin fişini isterse sayfa bulunamadı yanıtı alır.
  - **Hesabım sayfaları:**
    - Özet: alacak, onay bekleyen ödeme, açık avans, bugüne kadar ödenen, son ilan edilen fiyat.
    - Teslimatlarım, fiş (panelle aynı fiş), ödemelerim, avanslarım.
    - Bilgilerim: IBAN maskeli gösterilir; IBAN ve parola değiştirilebilir. Ad, telefon ve köy kooperatif bürosunda değişir.
  - **IBAN değişikliği (B seçeneğinin riskine karşı):**
    - Mevcut parola gerekir. IBAN boş bırakılamaz.
    - Değişiklik zamanı ve değiştiren (personel ya da "üretici") saklanır ve panelde görünür.
    - Hazırlanmış bir ödeme listesindeki ödeme, liste hazırlanırken kayıtlı olan IBAN'a gider. Listeden sonra IBAN'ı değişen üretici, onaydan önce panelde uyarıyla gösterilir.
  - **Ana sayfa:** Ham/kuru bölümünde kuru için en düşük sınıf fiyatı "₺/kg'dan başlayan fiyatlarla" diye gösterilir (proje sahibinin isteği).
- **Sonuç:**
  - Kabul kriterleri: KB-UG-01…09 eklendi; KB-U-04, 05, 09 ve KB-P-01, 07 ile KB-S-03 güncellendi.
  - Açık noktalar B-012'ye yazıldı.

## KK-038 · Site taraması: eski ortak numarası, ortaklıktan çıkış, hesap sütunu, örnek isimler (B-012'yi kapatır)
- **Tarih:** 2026-12-20
- **Bağlam:**
  - Proje sahibi, KK-037'den sonra sitenin gereksiz ve eksik yönleriyle taranmasını istedi.
  - Taramanın ardından şunları istedi: kullanılmayan görselin silinmesi, üretici listesine hesap durumunun eklenmesi, kalite tablosunda Çıtlak ve Sınıf sütunlarının ayrılması, B-012'deki eksiklerin tamamlanması.
  - Ayrıca aynı dersi alan arkadaşları da Claude kullandığı için örnek üretici adlarının ayırt edici olmasını istedi.
- **Kararlar (proje sahibi istedi, ayrıntıları Claude önerdi):**
  - **Ana sayfa:** Kuru fıstık fiyatı "₺/kg'dan başlayan fiyatlarla" diye yazılır.
  - **Kâğıttaki ortak numarası (B-012):**
    - Ortaklığa kabulde numarayı sistem önerir: verilmiş en büyük sayısal numaranın bir fazlası.
    - Yönetici önerilen numarayı değiştirip kâğıtta kayıtlı eski numarayı yazabilir.
    - Numara düzenlenir; yalnız rakamsa 4 haneye tamamlanır.
    - Başka bir üreticiye verilmiş numara, sahibi ortaklıktan çıkmış olsa bile verilmez.
  - **Ortaklıktan çıkış (B-012):**
    - Yalnızca yönetici işler. Bitiş tarihi ve neden (çıkma, çıkarılma, ölüm; 4572 s. Kanun ve ana sözleşme) zorunludur. Çıkarılmada yönetim kurulu kararı açıklamaya yazılır.
    - Kayıt silinmez; üretici "ortak değil" olur ve ürün teslimine devam edebilir.
    - Numarası "eski ortak numarası" olarak saklanır. Geçmiş teslimatların ortaklık bilgisi değişmez (KB-U-08).
    - Çıkan üretici girişte "Ortak değilim" seçer.
    - Yeniden kabulde kendi eski numarası önerilir; yeniden kabul tarihi önceki bitişten önce olamaz.
  - **Üretici listesi:**
    - "Hesap" sütunu eklendi: Yok / Kod verildi / Kodun süresi doldu / Açık / Kilitli.
    - Hesap durumuna ve "ortaklıktan çıkanlar"a göre filtre eklendi.
    - Ortak no aramasında baştaki sıfırlar gerekmez; eski numarayla da aranır.
  - **Alım noktası sayfası:**
    - Teslim adımları, KK-036'daki akışa göre güncellendi: kalite adımı ve tartım gününün fiyatı. Ödeme toplu listeyle banka hesabına yapılır.
    - Getirilecekler listesine IBAN eklendi.
    - Giriş kodunun kantarda ya da büroda alındığı yazıldı.
  - **Ortaklık adımları:** Ana sayfadaki ve "Nasıl ortak olunur" sayfasındaki adımlara ortak numarasıyla hesaba girildiği eklendi.
  - **Gereksizler:**
    - Kullanılmayan `fistik-kase.webp` görseli silindi (KK-023, KK-028).
    - Şablondan kalan boş `js/site.js` silindi.
  - **Örnek isimler:**
    - Örnek veri ve testlerdeki yaygın ad-soyadlar (Yılmaz, Kaya, Demir, Aslan…) bölgede rastlanan, daha az yaygın ad-soyadlarla değiştirildi.
    - Tüm kişiler hayalîdir.
- **Sonuç:**
  - KB-U-04 ve KB-U-11 güncellendi, KB-U-12 eklendi.
  - Testler `OrtaklikTestleri.cs` dosyasında.
  - B-012 kapandı.

## KK-039 · Panel grafikleri: fiyat geçmişi, günlük alım, kalite dağılımı
- **Tarih:** 2026-12-20
- **Bağlam:** Proje sahibi, grafikle gösterilebilecek yerleri sordu. Önerilen üç grafiği ("bir deneyelim") onayladı.
- **Kararlar:**
  - **Yerler:**
    - Fiyat sayfasında fiyat geçmişi: dört çizgi (Kuru A, B, C ve Ham), son 60 kayıt.
    - Raporlarda dönemin alımı: yığılmış sütun, ham ve kuru ayrı. 62 güne kadar günlük, daha uzun dönemde aylık (KB-R-04).
    - Raporlarda kalite dağılımı: yatay çubuk.
  - **Kapsam dışı:**
    - Ana sitede grafik yok. Üretici bilgisi gösterilmez, örnek veri de istatistik gibi görünmemeli.
    - Panoda grafik yok; bekleyen işler ve günün özeti yeterli.
  - **Teknik:**
    - Grafik sunucuda, her istekte veritabanındaki güncel veriden düz SVG olarak çizilir (`Veri/Grafik.cs`). Kütüphane ve dış dosya yoktur.
    - Grafik sayfa yenilenince güncellenir, kendiliğinden yenilenmez.
    - Grafiğin verisini hazırlayan dilimleme hesabı çekirdektedir (`Raporlar/AlimSerisi.cs`) ve test edilir.
  - **Biçim:**
    - Tek eksen, 0 tabanı. Çizgiler 2px, sütunlar en çok 24px, ucu 4px yuvarlak ve tabanı düz; yığılan parçalar arasında 2px boşluk.
    - Izgara ince ve düz. Animasyon, gölge ve gradyan yoktur.
    - Metin hiçbir zaman seri renginde değildir.
  - **Etiketler:**
    - Çizgi grafiğinde uç değerler, birbirine çarpmıyorsa doğrudan yazılır; çarpıyorsa yalnızca açıklama kalır.
    - Sütun grafiğinde yalnızca en yüksek sütunun toplamı yazılır.
  - **Etkileşim:**
    - Üzerine gelince ya da klavyeyle odaklanınca ipucu çıkar (`js/grafik.js`, metin `textContent` ile). Çizgi grafiğinde dikey imleç de gösterilir.
    - Değerlerin hepsi tabloda da vardır: fiyat tablosu, kalite tablosu ve alım için "Tablo olarak göster".
  - **Renkler:**
    - Yeni CSS değişkenleri: `--grafik-ham #A8326E`, `--grafik-kuru-a #2E5A12`, `--grafik-kuru-b #4E7A27` (= `--yesil`), `--grafik-kuru-c #8DB35E`, `--grafik-izgara #E6E1D9`.
    - Renk kalemi izler: Ham her grafikte gül (ham fıstık kabuğunun rengi), kuru A→C koyudan açığa tek yeşil skala (kalite sırası).
    - Panelde bordo yalnızca birincil butonda kaldığı için grafikte kullanılmadı.
  - **Renk denetimi:** Renk körlüğü denetiminden geçirildi.
    - Kahverengi ile yeşil, kırmızı-yeşil renk körlüğünde ayırt edilemediği için Ham'a kahverengi verilmedi (ΔE 1,5).
    - Gül ile yeşil arasında ΔE 9,1 (hedef ≥ 8), normal görüşte 27.
    - Yeşil skala, sıralı skala denetiminden geçti.
    - En açık yeşilin (Kuru C) zemine kontrastı 2,4:1. Bu yüzden değerler tabloda ve etiketlerde de yazılır.
- **Sonuç:**
  - KB-R-04 eklendi; testleri `AlimSerisiTestleri.cs` dosyasında.
  - CLAUDE.md renk tablosuna grafik renkleri eklendi.

## KK-040 · Tüketiciye ve firmalara satış, satış partileri, müşteri girişi (KK-007'yi değiştirir)
- **Tarih:** 2026-12-21
- **Bağlam:**
  - Proje sahibi sitenin yalnızca üretici ile kooperatif arasında kaldığını, tüketiciye satış bölümü eklenmesini istedi.
  - Toptan alan dükkân daha ucuza, kiloyla alan tüketici daha pahalıya almalı.
  - Satışta malın kimden alındığının gösterilip gösterilemeyeceği soruldu.
  - KK-007 (tüketiciye satış kapsam dışı) bu kararla değişir. Gizli testlerin satış tarafını ölçmediği hatırlatıldı; proje sahibi yine de eklenmesini istedi.
- **Kaynak bilgisi (proje sahibinin seçimi: "Parti no + kooperatif"):**
  - Kooperatif aynı sınıftaki fıstığı birleştirerek satar; gerçek uygulamada paket üzerinde üretici adı değil, kooperatif, sınıf, hasat yılı ve parti numarası yazar.
  - Üretici adı herkese açık sitede gösterilmez (KK-015).
  - Panelde partinin hangi teslimat fişlerinden ve işleme kayıtlarından oluştuğu görülür (iç izlenebilirlik).
- **Toptan (proje sahibinin seçimi: "Miktar eşiği + firma hesabı"):**
  - Toptan fiyattan yalnızca vergi numarasıyla firma olarak kaydolan ve yöneticinin onayladığı müşteri alır.
  - Onaylı firmanın bir siparişteki toplam miktarı eşiğe (örnek 50 kg) ulaşırsa siparişin bütün satırlarına toptan fiyat uygulanır.
  - Bireysel müşteri ve onay bekleyen ya da reddedilen firma her zaman perakende fiyatla alır.
- **Giriş (proje sahibinin seçimi: "1. seçenek, ama 'Kooperatif çalışanı' yerine 'Personel' yazsın"):**
  - Müşteri kendisi kaydolur (`/kayit`), e-posta ve parolayla girer.
  - `/giris` sayfası Müşteri ve Üretici sekmeleriyle açılır; varsayılan sekme Müşteri'dir.
  - Personel ve Yönetici sekmeleri "Personel girişi" bağlantısının arkasındadır. Panelden yönlendirilen kişi doğrudan personel görünümünü görür.
  - Müşteri girişinde üretici girişindeki kilit kuralı uygulanır (5 hatalı denemede 15 dakika).
- **Ödeme (proje sahibinin seçimi: "Havale/EFT + kargo veya gel-al"):**
  - Kart formu yoktur. Sipariş "Ödeme bekleniyor" olarak açılır; müşteri havale bilgisini ve açıklamaya yazacağı sipariş numarasını görür.
  - Ödeme hesaba geçince personel onaylar; ürün o anda depodan çıkar.
  - Teslim kargoyla (sabit ücret) ya da alım noktasından (ücretsiz) olur.
- **Claude'un proje sahibi adına önerdiği ayrıntılar (gözden geçirilecek):**
  - **Satış partisi:** Personel aynı kalemin stok girişlerini (teslimat girişi, işleme girişi) seçerek parti oluşturur. Sitede yalnızca partiye alınmış fıstık satılır.
    - Partinin miktarı kalemin partiye alınmamış depo stoğunu aşamaz.
    - Partiye alınan fıstık elle satış, işleme ve teslimat iptaline kullanılamaz; girişi partide olan teslimat iptal edilemez.
  - **Satış ürünü:** Her stok kalemi (Ham, Kuru A/B/C) için bir ürün. Perakende ve toptan kilo fiyatını ve "satışta" bilgisini yönetici girer; toptan fiyat perakendeden yüksek olamaz.
  - **Sepet yok:** Tek sayfalık sipariş formunda her ürün için miktar yazılır (KK-029'daki "sepet kapsam dışı" ilkesi korunur).
  - **Miktar:** 0,5 kg ve katları.
  - **Ayırma:** Sipariş verildiği anda miktar partilerden en eskisinden başlayarak ayrılır; böylece aynı fıstık iki müşteriye satılamaz. Fiyat sipariş anında donar.
  - **İptal:** Müşteri ve personel yalnızca ödeme beklenirken iptal eder; personel gerekçe yazar. Ayrılan miktar satışa döner.
  - **Ödeme alındıktan sonra iade** tanımlanmadı (B-014).
  - **Durumlar:** Ödeme bekleniyor → Hazırlanıyor → Kargoda / Teslime hazır → Teslim edildi; ayrıca İptal.
  - **Adresler:** Müşteri sayfaları `/siparislerim` (Siparişlerim, Sipariş ver, Bilgilerim ve parola), herkese açık ürünler `/Urunler`, kayıt `/kayit`.
  - **Değerler:** Eşik, miktar adımı, kargo ücreti ve havale hesabı örnektir; yalnızca `appsettings.json` → `Satis` bölümünde durur. Örnek verideki satış fiyatları `appsettings.Development.json` → `OrnekSatisFiyatlari` bölümündedir.
- **Sayfalar arası geçiş (proje sahibi Claude'a bıraktı, "ben düzeltirim"):**
  - Ana sayfa açılışında iki yol yan yana: "Fıstık satın alın" (Ürünler) ve "Fıstığınızı bize satın" (sayfadaki alım fiyatına iner).
  - Alım fiyatı kartının altında bunların alım fiyatı olduğu, satış fiyatlarının Ürünler sayfasında olduğu yazar; Ürünler sayfası da tersini söyler.
  - Ana sayfada alım fiyatı ve ham/kuru bölümünden sonra "Kooperatiften fıstık alın" şeridi (satıştaki ürünlerin perakende fiyatı) gelir; ortaklık ve iletişim bölümleri sonra.
  - Menü: Ana sayfa · Ürünler · Hakkımızda · Nasıl ortak olunur · Alım noktası ve iletişim · Giriş. Oturum açmış müşteriye "Siparişlerim", üreticiye "Hesabım", personele "Panel" yazar.
  - Alt bilgide Ürünler, Müşteri girişi · Kayıt ol, Üretici girişi, Personel girişi bağlantıları vardır.
  - Ürünler sayfasındaki "Sipariş ver" oturum yoksa girişe, girişten sonra o ürün seçili sipariş formuna götürür.
  - Panelde Stok'un yanında Satış menüsü: Siparişler, Müşteriler, Ürünler ve fiyat, Satış partileri.
- **Sonuç:**
  - Kabul kriterleri: KB-M, KB-PT ve KB-SA bölümleri eklendi; KB-DP-02, KB-P-07, KB-S-01, KB-S-03, KB-T-20 ve KB-UG-01 güncellendi.
  - Testler `SatisTestleri.cs` dosyasında.
  - B-013 (ödenmiş teslimatta sonradan bulunan hata), B-014 (ödemesi alınmış siparişin iadesi) ve B-015 (satıştaki örnek değerler) açıldı.
  - CLAUDE.md kapsam, giriş ve satış satırları güncellendi.

## KK-041 · Paketli satış ve toptan koli, kavrulmuş fıstık ve fıstık içi, Ürünler sayfasının yenilenmesi (KK-040'ın eşik ve miktar kuralını değiştirir)
- **Tarih:** 2026-12-21
- **Bağlam:**
  - Proje sahibi Ürünler sayfasının daha çekici ve okunaklı olmasını istedi. Toptan satışın paketli ürünlerden farklı olmasını ve birkaç seçenek sunulmasını istedi.
  - Proje sahibi fıstık soyma, fıstık içi ve kabuk satışı olup olmadığını sordu.
  - Claude'un cevabı:
    - Soyma zaten işleme olarak vardır (ham → kuru).
    - Fıstık içi kayda değer: çıtlamayan taneler kırılıp iç olarak satılır.
    - Kabuk düşük değerlidir (kompost, yem, yakacak) ve mağazaya uygun değildir.
- **Proje sahibinin seçimleri:**
  - **"Perakende paket + toptan koli":** 250 g, 500 g ve 1 kg paketleri herkes perakende fiyatla alır. 10 kg ve 25 kg koliyi yalnızca onaylı firma toptan fiyatla alır.
    - KK-040'taki 50 kg toptan eşiği ve 0,5 kg miktar adımı kalkar.
    - Siparişte kilo değil, paket başına adet yazılır.
  - **"Fıstık içi: evet, ekle"**
  - **"Kavrulmuş da olsun"**
  - **"Kabuk: hayır"**
- **Claude'un proje sahibi adına önerdiği ayrıntılar (gözden geçirilecek):**
  - **Hâl:** Kavrulmuş ve iç, yeni teslimat türü değildir; stok kaleminin "hâli"dir (`UrunHali`: çiğ, kavrulmuş, iç). Tartım, alım fiyatı, ödeme ve raporlar değişmez.
    - Stok kalemleri: Ham, Kuru A/B/C, Kavrulmuş A/B/C, Fıstık içi.
    - Kavrulmuş fıstık sınıfını korur; fıstık içinin sınıfı yoktur.
  - **İşleme üç türdür, kaydı aynıdır:**
    - Soyma: ham → kuru, sınıf seçilir.
    - Kavurma: kuru → kavrulmuş, aynı sınıf.
    - Kırma: kuru → iç.
    - Her birinde çıkan miktar giren miktarı aşamaz; randıman gösterilir.
  - **Paket fiyatı:** paket kg × kilo fiyatı, kuruşa yuvarlanır. Küçük paket için ayrıca pay eklenmez. Satır tutarı = paket fiyatı × adet.
  - **Kurallar:**
    - Bir paketten en fazla 999 adet alınır.
    - Bir ürünün bütün paketleri birlikte satılabilir stoğu aşamaz.
    - Onaylı firma paket alırsa perakende fiyat uygulanır.
  - **Ürünler sayfası:**
    - Ürünler gruplanır (Çiğ kabuklu · Kavrulmuş · Fıstık içi · Taze ham). Her grupta bir görsel, sınıf başına kısa açıklama, kilo fiyatı, paket fiyatları, koli fiyatları, stok ve parti bilgisi gösterilir.
    - Sayfanın altında "Nasıl sipariş verilir?" ve "Dükkânlar ve şirketler için" bölümleri vardır.
  - **Görseller (yalnızca verilen dosyalar):** çiğ kabuklu → `fistik-kuru`, kavrulmuş → `fistik-sofra`, taze → `fistik-ham`. Fıstık içi için görsel yok; yer tutucu duruyor (görsel istendi).
  - **Değerler:** Paket ve koli büyüklükleri `appsettings.json` → `Satis` bölümündedir. Örnek satış fiyatları `appsettings.Development.json` → `OrnekSatisFiyatlari:Urunler` bölümündedir.
- **Sonuç:**
  - KB-DP-03, KB-SA-01, -02, -03, -05 ve -10 güncellendi; KB-DP-05 eklendi.
  - B-015 güncellendi; B-016 açıldı.
  - Testler `SatisTestleri.cs` ve `StokVeRaporTestleri.cs` dosyalarında.

## KK-042 · Paket çizimleri ve mağaza düzeni (görsel kuralına istisna)
- **Tarih:** 2026-12-21
- **Bağlam:**
  - Proje sahibi ürün görsellerini Claude'un oluşturmasını istedi: üstünde logo ve fıstık olan klasik kuruyemiş paketi; çiğ, kavrulmuş ve fıstık içi için.
  - Proje sahibi ürün türlerinin daha çok mağaza hissi verecek şekilde gruplanmasını da istedi.
  - CLAUDE.md, Claude'un **kendi başına** görsel eklemesini yasaklıyordu. Bu istek proje sahibinden geldiği için kural bu kadarıyla genişler.
- **Karar:**
  - **Paket çizimi:** Claude'un çizdiği SVG çizimidir (`Pages/Shared/_FistikPaketi.cshtml`). Proje sahibinin verdiği örnek pakete (`antep-fistigi-6c4f.jpg`) benzer.
    - Kraft kâğıttan, kilitli bir pakettir. Şeffaf pencerede proje sahibinin verdiği fıstık fotoğrafları görünür: çiğ kabukluda `fistik-kuru`, kavrulmuşta `fistik-sofra`.
    - Örnekteki firmanın adı, logosu ve yazıları kullanılmaz.
    - Gradyan yoktur: kâğıt dokusu SVG gürültü filtresiyle verilir; kenar gölgesi ve pencere parlaması düz, yarı saydam şekillerdir.
    - Ortadaki etiket bandının rengi ürünü izler: çiğ yeşil, kavrulmuş bordo, fıstık içi koyu.
    - Etikette logo, kooperatif adı, ürün adı ve sınıf yazar. Logo beyaz alanda durur, bordo zemine konmaz.
    - Fıstık içinin fotoğrafı yoktur; bu yüzden o pakette pencere yoktur. Fotoğraf gelince pencere eklenir.
    - Sayfada "Paket görselleri çizimdir." notu yazar.
  - **Çizim renkleri:** `--cizim-*` değişkenleri yalnızca bu çizimde kullanılır.
  - **Fotoğraflar:** `fistik-kuru` ve `fistik-sofra` Ürünler sayfasında yalnızca paket penceresinde görünür; ana sayfada olduğu gibi duruyor. Paketlenmeyen taze fıstık kartında `fistik-ham` fotoğrafı kullanılır.
  - **Mağaza düzeni (Claude'un önerisi):**
    - Solda yapışkan kategori listesi (ürün sayısıyla) ve satış bilgileri (paket, koli, teslim, ödeme); sağda her kategori başlığı altında ürün kartları.
    - Kart sırası: görsel (kabuk zemin), sınıf, açıklama, kilo fiyatı, paket fiyatları, toptan koli, stok ve parti, "Sipariş ver".
    - Tükenen üründe görsel soluklaşır ve "Tükendi" etiketi görünür; düğme yerine "Yeni parti bekleniyor" yazar.
    - Dar ekranda kategoriler bir düğme sırasına dönüşür.
  - Sipariş formunda her ürünün yanında paketin küçük çizimi görünür.

## KK-043 · Sunuma koddan üretilen UML ve veritabanı diyagramları; Hafta 1 bölümlerinin yenilenmesi
- **Tarih:** 2026-12-22
- **Bağlam:** Proje sahibi şunları istedi:
  - Sunumun "No Silver Bullet" makalesi ve Hafta 1 slaytlarındaki istemlere göre gözden geçirilmesi.
  - Eksiksiz bir UML diyagramı.
  - Birincil ve yabancı anahtarları gösteren bir veritabanı diyagramı.
  - İkisinin de etkileşimli olması.
- **Karar:**
  - **Kaynak:** Diyagramlar elle çizilmez, koddan üretilir. `araclar/ModelCikar`:
    - Çekirdek kütüphanesini (ve panelin `Personel` sınıfını) yansımayla,
    - veritabanını EF Core modeliyle okur,
    - `sunum/model.js` dosyasını yazar.
    - Çalıştırma: `dotnet run --project araclar/ModelCikar -p:GenerateDocumentationFile=true -- sunum/model.js`.
    - Kod açıklamaları (`/// summary`) diyagramın ayrıntı paneline girer.
  - **Etkileşim (`sunum/diyagram.js`, dış kaynak yok):**
    - Sürükleyerek kaydırma, tekerlekle yakınlaştırma, sığdırma.
    - Arama; modül ya da tablo grubu süzgeci.
    - Üstüne gelince ilişkilerin öne çıkması; tıklayınca ayrıntı paneli.
    - Sınıftan tablosuna, tablodan sınıfına geçiş.
  - **UML:**
    - Her tip için özellikler, sabitler, yöntemler, yapıcılar ve enum değerleri.
    - Ayrıntı düzeyi seçilebilir.
    - Yöntem parametrelerinden gelen kullanım bağımlılıkları ayrıca açılabilir.
    - Veritabanında tablosu olan sınıflar «varlık» olarak işaretlenir.
  - **Veritabanı:**
    - PK, FK ve tekil indeks işaretleri; çok-bir uçları.
    - Silme davranışı (Restrict/Cascade).
    - Her tablonun CREATE komutu.
    - FK kısıtı olmayan kimlik sütunları kesik çizgiyle ayrı gösterilir.
  - **Hafta 1 bölümleri:**
    - Slayttaki istemlere göre (ısınma, öz/araz alıştırması, durum patlaması, sessiz hata, derleyici ve LLM, Brooks'un önerileri) bu projenin gerçek olaylarıyla yeniden yazıldı.
    - Kullanılan olaylar: satış partisi hatası, proje sahibinin satış cümlesi, KK-040…042.
    - Makaleden yapılan alıntılar sayfa numarasıyla verildi.
- **Sonuç:**
  - Diyagram çizilince FK kısıtı olmayan üç bağ görüldü; B-017 açıldı.
  - Sunum 27 bölüm oldu.

## KK-044 · Sunumun yanında canlı site; not kriterleri bölümü kaldırıldı
- **Tarih:** 2026-12-22
- **Bağlam:**
  - Proje sahibi sunumun sonundaki proje notu kriterleri bölümünün kaldırılmasını istedi.
  - Sunum açılınca ekranın beşte dördünde sunumun, beşte birinde ise sunumla birlikte hareket eden gerçek sitenin örnek olarak gösterilmesini istedi.
- **Karar:**
  - "Değerlendirmeye karşılık" bölümü (not payları tablosu) kaldırıldı. Sunum 26 bölüm.
  - Sağda, ekran genişliğinin beşte biri kadar bir pencerede gerçek site açılır. Her bölümde bir `data-site` adresi yazılıdır; bölüm değişince pencere o sayfaya geçer. Örnekler:
    - Isınma → Satış partileri
    - Durum makinesi → Teslimatlar
    - Ödeme bölümleri → Ödemeler
  - Pencerede kullanıcı başka sayfaya giderse bölüm değişene kadar orada kalır.
  - Pencerenin üstünde "Aç" (yeni sekmede) ve "Gizle/Göster" düğmeleri vardır. 1000 pikselin altında pencere gösterilmez.
- **Claude'un önerdiği ayrıntı (gözden geçirilecek):**
  - ASP.NET Core, form içeren sayfaları yalnızca aynı kökenden çerçeveletir (X-Frame-Options: SAMEORIGIN).
  - Bu yüzden sunum, sitenin kendisinden `/sunum` adresinde sunulur: `Program.cs`, proje kökündeki `sunum/` klasörü varsa onu bu adreste yayınlar.
  - Sunum dosya olarak açılırsa pencerede nasıl açılacağı yazar: siteyi başlatıp `http://localhost:5278/sunum/` adresine gitmek.
  - Panel sayfaları için pencerede bir kez personel girişi yapılır; sunum otomatik giriş yapmaz.

## KK-045 · Sunumun dili: ödev sunumu ve hafif bir müşteri senaryosu
- **Tarih:** 2026-12-22
- **Bağlam:** Proje sahibi sunumun bir konu anlatımına benzediğini söyledi. Biçimin korunmasını ama sunumun öğrencinin ödev sunumu gibi olmasını istedi. Ayrıca abartmadan şöyle bir senaryo istedi: kooperatif kurmak isteyen bir kurum mühendise gelmiş.
- **Karar:**
  - Bölümler, diyagramlar, tablolar ve rakamlar aynen kaldı.
  - Ders anlatımı ifadeleri çıkarıldı: "slayt N", "önce kendiniz sınıflandırın", "Isınma", "Alıştırma", "sözlü savunma".
  - Anlatım birinci ağızdan, yaptığımız iş olarak yazıldı.
  - Senaryo kapakta ve girişte kuruldu: Siirt'teki üreticiler kooperatif kurmak istiyor ve alım ile ödeme sistemi için bize geldi. Satış isteği "müşteri geri geldi" olarak anlatıldı.
  - Kapakta senaryonun dersin problem tanımına dayandığı yazar; kooperatif, kişiler ve değerlerin örnek olduğu ve müşterinin cevaplarının proje sahibinin kararları olduğu da belirtilir.

## KK-046 · Sunum 12 bölüme indirildi
- **Tarih:** 2026-12-22
- **Bağlam:** Ödevin yönergesinde sunum en fazla 10 slayt; proje sahibi "bir iki aşsak sıkıntı olmaz ama 24 çok fazla" dedi ve en önemli konuların kalmasını istedi.
- **Karar (Claude'un seçimi, proje sahibine bırakılmış):**
  - Kalan 12 bölüm:
    1. Kapak
    2. Müşterinin talebi
    3. "Çalışıyor" yetmedi
    4. Dört özsel zorluk (öz/araz özeti içinde)
    5. Teori nerede yaşar?
    6. Çalışma düzenimiz
    7. Bir cümle, beş belirsizlik (Hafta 4'e taşındı; belirsizlik kaydının özeti içinde)
    8. Senaryodan kritere
    9. Teslimat durum makinesi
    10. Sınıf ve veritabanı diyagramı (iki diyagram tek bölümde, sekmeli)
    11. Müşteri geri geldi
    12. Kapanış
  - Çıkan bölümler: öz ve araz, alıştırma, aynı cümle üç uygulama, derleyici ve LLM, Brooks'un önerileri, Naur, belirsizlik tablosu, vurgu, kapsam diyagramı, kalite senaryosu, sözleşme, bilgi gizleme, bağlaşım.
  - Önceki 26 bölümlük sürüm `sunum/tam-surum.html` olarak saklandı. Soru-cevapta ya da yedek slayt olarak kullanılabilir.

## KK-047 · Sunum için bilgi girmeden örnek hesapla giriş
- **Tarih:** 2026-12-22
- **Bağlam:** Proje sahibi, sunumda hızlı göstermek için üretici ve müşteri girişine bilgi girmeden temsili hesapla giriş yapan bir düğme istedi.
- **Karar:**
  - Giriş sayfasına üç düğme eklendi:
    - Üretici sekmesinde "Örnek üretici olarak gir": örnek veriden teslimatı en çok olan ortak üretici.
    - Müşteri sekmesinde "Örnek müşteri olarak gir": Elif Yıldız, bireysel.
    - Müşteri sekmesinde "Örnek firma olarak gir": Aydın Kuruyemiş, yönetimce onaylı; toptan koli alabilir.
  - Hesaplar sistemin kendi kurallarıyla açılır (`Veri/OrnekHesaplar.cs`):
    - Üreticiye giriş kodu verilip ilk parola belirlenir.
    - Müşteri kayıt olur; firma onaylanır.
    - Parolalar rastgeledir ve hiçbir yerde gösterilmez. Parolası zaten olan hesaba dokunulmaz.
    - Sayfa açılırken (GET) veritabanı değişmez; hesap yalnızca düğmeye basınca açılır.
  - KB-UG-10 kabul kriteri eklendi.
- **Claude'un önerdiği güvenlik sınırı (gözden geçirilecek):**
  - Parolasız giriş, gerçek sitede arka kapı olur.
  - Bu yüzden düğmeler yalnızca geliştirme ortamında (`ASPNETCORE_ENVIRONMENT=Development`) görünür ve çalışır.
  - Yayın ortamında düğmeler görünmez; istek gelirse 404 döner. Bu, geçici sunucuda iki ortamda da denendi.
