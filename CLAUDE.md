# CLAUDE.md

Siirt Fıstığı Alım ve Üretici Ödeme Sistemi · BMH-405 dönem projesi. Bu dosyadaki kurallara her oturumda uyulur.

## Çalışma yöntemi

- Kararları proje sahibi verir. Claude seçenekleri ve ödünleşimleri hazırlar (KK-002). Karar gerektiren bir nokta çıkarsa Claude kendi seçmez, sorar.
- Verilen her karar `belgeler/karar-kayitlari.md` dosyasına, son numaradan devam ederek yazılır. Açık sorular `belgeler/belirsizlik-kaydi.md` dosyasında tutulur.
- Bir modül kodlanırken kabul kriterleri `belgeler/kabul-kriterleri.md` dosyasına yazılır. Testler bu kriterlerden türetilir ve test adı madde numarasını taşır, ör. `KB_T_05_...` (KK-012).
- Problem tanımının boş bıraktığı yerlerde gerçek tarım satış kooperatifi uygulaması (4572 sayılı Kanun) örnek alınır (KK-008).
- Kapsam dışı: sepet, kart ile ödeme, fason işleme (KK-029, KK-040), kabuk satışı (KK-041). Tüketiciye ve firmalara satış KK-040 ile kapsama girdi (KK-007 değişti).
- Üretici kendi hesabına girer (`/hesabim`, KK-037): ilk parolayı personelin verdiği bir kerelik kodla belirler; ortak, ortak numarasıyla da girer. Ortaklığa kabulü ve ortaklıktan çıkışı yalnızca yönetici yapar; ortak numarasını sistem önerir, kâğıttaki eski numara da girilebilir (KK-038). Ortak giriş sayfası `/giris`: Müşteri · Üretici sekmeleri; Personel · Yönetici "Personel girişi" bağlantısının arkasında (KK-040).
- Kooperatif fıstığı ham ve kuru olarak alır; ham fıstığı kendi tesisinde işler. Teslimatta ürün türü zorunludur (KK-029). Günlük fiyat dört kalemdir: Ham, Kuru A/B/C; teslimata tartım gününün fiyatı uygulanır (KK-036).
- Teslimat akışı: Tartıldı → Kalite belirlendi → Ödeme listesinde → Ödendi (ya da İptal). Ödeme toplu listeyle yapılır; listeyi hazırlayan onaylayamaz (KK-036).
- Satış (KK-040): müşteri `/kayit` ile kendisi kaydolur, e-posta ve parolayla girer (`/siparislerim`). Sitede yalnızca satış partilerindeki fıstık satılır; parti, personelin seçtiği stok girişlerinden oluşur ve müşteriye kooperatif, sınıf, hasat yılı ve parti no gösterilir, üretici adı gösterilmez. Perakende paketleri (250 g, 500 g, 1 kg) herkes alır; toptan koliyi (10, 25 kg) yalnızca yöneticinin onayladığı firma toptan fiyatla alır (KK-041). Mağazada çiğ ve kavrulmuş kabuklu fıstık ile fıstık içi de satılır; bunlar stok kaleminin hâlidir (`UrunHali`), teslimat türü değildir. İşleme: soyma, kavurma, kırma. Ödeme havale/EFT ile; personel onaylayınca ürün depodan çıkar. Örnek değerler `appsettings.json` → `Satis` bölümünde.
- Kalite sınırları ve kesinti oranları örnektir; değerleri yalnızca `appsettings.json` → `Kalite` ve `Kesintiler` bölümlerinde durur (B-009, B-010).

## Kod

- `src/SiirtFistik.Cekirdek`: iş kuralları. Veritabanından ve arayüzden bağımsızdır. Kural buraya yazılır, sayfaya yazılmaz.
- `src/SiirtFistik.Web`: ana site (`Pages/`, adres `/`), personel paneli (`Pages/Panel/`, adres `/panel`, personel oturumu gerektirir), üretici sayfası (`Pages/Hesabim/`, adres `/hesabim`, üretici oturumu gerektirir) ve müşteri sayfası (`Pages/Siparislerim/`, adres `/siparislerim`, müşteri oturumu gerektirir).
- `tests/SiirtFistik.Testler`: xUnit testleri.
- Ders sunumu `sunum/` klasöründedir ve site çalışırken `http://localhost:5278/sunum/` adresinden açılır (`sunum.bat`); sağdaki pencerede canlı site bölümle birlikte değişir (KK-044).
- `araclar/ModelCikar`: sunumdaki UML ve veritabanı diyagramlarının verisini (`sunum/model.js`) koddan üretir (KK-043). Model ya da şema değişince yeniden çalıştırılır: `dotnet run --project araclar/ModelCikar -p:GenerateDocumentationFile=true -- sunum/model.js`.
- Çalıştırma: `dotnet run --project src/SiirtFistik.Web`. Şema değişince `src/SiirtFistik.Web/siirtfistik.db` silinir.
- **Her değişiklikten sonra `dotnet build` ve `dotnet test` çalıştırılır; testler geçmelidir.**

## Tasarım kuralları (KK-019, KK-020)

### Renkler

Renkler `src/SiirtFistik.Web/wwwroot/css/site.css` içinde CSS değişkeni olarak tanımlıdır. Sayfalarda doğrudan renk kodu yazılmaz, bu değişkenler kullanılır.

| Değişken | Değer | Kullanım |
|---|---|---|
| `--zemin` | `#FFFFFF` | Zemin |
| `--kabuk` | `#E9DCC0` | Yalnızca zemin ve şerit. **Yazı rengi olarak asla.** |
| `--kabuk-koyu` | `#B89B6E` | Yalnızca çizgi ve süs |
| `--bordo` | `#7B1E3A` | Ana vurgu, birincil buton |
| `--yesil` | `#4E7A27` | Panelde: olumlu durum (kaydedildi, ödendi, günün fiyatı) ve üstteki menü bandı (KK-035). Ana sitede: kimlik rengi (KK-022). |
| `--metin` | `#2B2420` | Metin |
| `--hata` | `#A61B1B` | Hata. Her zaman ikon ve metinle birlikte. |
| `--grafik-ham` / `--grafik-kuru-a` / `-b` / `-c` | `#A8326E` / `#2E5A12` / `#4E7A27` / `#8DB35E` | Yalnızca panel grafikleri (KK-039). Renk kalemi izler: Ham her grafikte gül, Kuru A→C koyudan açığa yeşil. Yazı rengi olarak kullanılmaz. |
| `--cizim-kraft` / `--cizim-kraft-koyu` / `--cizim-kabuk` | `#C89E68` / `#9C7444` / `#D9C39A` | Yalnızca ürün paketi çizimi (KK-042): kraft kâğıt, koyu tonu, pencere zemini. Yazı rengi olarak kullanılmaz. |

### Yasaklar

Gradyan, emoji, cam efekti, belirgin gölge, her şeyi yuvarlak kartlara koymak, dekoratif animasyon, uydurma istatistik, sahte müşteri yorumu. Örnek fiyatlar uydurma sayılmaz, çünkü sitede örnek olduğu yazılır; değerleri yalnızca `appsettings.json` → `OrnekFiyatlar` bölümünde durur (KK-030).

İstisnalar ("Hareketi azalt" açıksa hiçbiri oynamaz):

- KK-021: ana sayfadaki ham → kuru fıstık geçişi. Kaydırma eşiği geçilince kısa bir yumuşak geçişle tamamlanır; kendi kendine tekrar oynamaz. Mobilde (768 pikselin altında) kapalıdır; iki aşama alt alta durgun gösterilir (KK-029).
- KK-025: ana sitede sabit üst kısmın küçülmesi, menüdeki bordo çizginin kayması ve sayfalar arası kısa solma. Panelde sayfa geçişi yok.

### Biçim

- Köşe yarıçapı 4–6px.
- Tek yazı tipi ailesi: sistem fontları. Tek istisna: ana sayfadaki HAM/KURU kelimeleri ve aşama fiyat rakamları için Archivo 800 (projenin içinde, `wwwroot/fonts`; KK-030, KK-032).
- Başlıklar büyük harfe çevrilmez: 600 kalınlık, `letter-spacing: -0.02em`, `line-height: 1.1`. İki satırlı başlıkta ikinci satır `.baslik-ikincil` ile açık tonda olabilir. Yalnızca ana sayfadaki HAM ve KURU kelimeleri büyük harf ve 800 kalınlıkta (KK-031).
- Başlıklar sade, gereksiz boşluk yok.
- Görsel olarak yalnızca proje sahibinin verdiği dosyalar kullanılır (`wwwroot/img/`). Claude kendi başına stok ya da yapay görsel eklemez. İstisna: proje sahibinin istediği ürün paketi çizimi (`_FistikPaketi`, SVG, düz renk; KK-042). Görsel yoksa düz renkli yer tutucu (`.yer-tutucu`) kullanılır.
- Görseller kendi boyutundan büyük gösterilmez (bulanıklaşmasın).
- Kooperatifin adı: **Siirt Fıstığı Kooperatifi** (KK-024). Logo `wwwroot/img/logo-256.webp`, kaynak dosya `Logo.png`. Logo üst kısımda sol kenarda durur; bordo zemine konmaz (hilal kaybolur). Logodaki 2007 metinde kuruluş yılı olarak kullanılmaz.

### Panel (personel)

- Veri giriş ekranı gibi davranır: yoğun tablolar, net formlar, hızlı arama.
- Referans dil: GOV.UK Design System ve Tabler.
- Bordo yalnızca birincil aksiyonlarda kullanılır (`btn-primary`). İkincil aksiyonlar `btn-outline-secondary` olur.
- Üst kısım: beyaz satırda solda logo, sağda hesap (adına tıklayınca Profil) ve Çıkış; altında yeşil menü bandı. Koyu (metin rengi) zeminli şerit kullanılmaz (KK-035).
- Nötr durumlar `.etiket` ile, olumlu durumlar yeşil rozetle gösterilir.

### Ana site

- Sıcak ve doğal ama sade, renkler dengeli (KK-022): yeşil kimlik (logo, günün fiyatı, ikonlar); açılış bölümü kabuk zeminde, bordo vurgu (bilgi şeridi, birincil buton, seçili menü, başlık altı kısa çizgi), kabuk şerit (`.serit`, iç sayfa başlıkları), kabuk-koyu çizgi, alt bilgi bordo. Yeşil tek başına baskın olmaz.
- Menü ve küçük etiketler büyük harf ve hafif aralıklıdır; başlıklar büyük harfe çevrilmez (KK-031).
- İçerik kapsayıcısı en çok 1280 piksel, yan boşluk `clamp(24px, 5vw, 64px)` (KK-031). Logo ve menünün olduğu üst kısım tam genişliktir; aynı yan boşlukla kenarlara yakın durur (KK-035). Giriş sayfasında da böyle.
- Tasarım dili için örnek: nutnutshop.com (KK-020). Referans siteler yalnızca ilham kaynağıdır. Logoları, metinleri ve birebir düzenleri kopyalanmaz. Kayan bant ve döner galeri kullanılmaz.
- Kurum ve iletişim bilgileri örnektir ve sitede bu belirtilir.
