# Siirt Fıstığı Alım ve Üretici Ödeme Sistemi

BMH-405 dönem projesi. Bir tarım satış kooperatifinin üreticiden fıstık alımını ve ödemesini, depo stokunu ve tüketiciye satışını yöneten sistem. Kooperatif, kişiler ve değerler örnektir.

**Neler var:**
- **Alım:** Üretici kaydı ve ortaklık (ortak numarası, ortaklıktan çıkış), kantar tartımı, kalite (nem, çıtlak, sınıf), günlük alım fiyatı.
- **Ödeme:** Avans ve kesintiler; dört göz ilkeli toplu ödeme listesi ve banka CSV'si.
- **Stok ve raporlar:** Depo stoku ve işleme (soyma, kavurma, kırma), raporlar ve grafikler, borsa tescil listesi.
- **Üretici hesabı:** Üretici kendi hesabına girer (`/hesabim`).
- **Satış:** Satış partileri; ürünler sayfası; müşteri kaydı ve siparişi (paket, onaylı firmaya toptan koli, havale ile ödeme) (`/siparislerim`).
- **Ana site:** Duyurular ve tanıtım sitesi.

## Çalıştırma

En kolayı: kök klasördeki `calistir.bat` dosyasına çift tıklayın. Site başlar ve tarayıcıda açılır. Durdurmak için açılan pencereyi kapatın.

Terminalden:

```
dotnet run --project src/SiirtFistik.Web
```

- **Ana site:** http://localhost:5278
- **Personel paneli:** http://localhost:5278/panel. İlk açılışta hesap olmadığı için **İlk kurulum** sayfası gelir; orada açılan ilk hesap yöneticidir. Diğer personeli yönetici, paneldeki **Personel** sayfasından ekler.
- **Giriş:** http://localhost:5278/giris. Müşteri ve Üretici sekmeleri vardır; personel girişi bu sayfadaki bağlantıdadır. Müşteri `/kayit` ile kendisi kaydolur.

Geliştirme ortamında boş veritabanına örnek veri yüklenir: üreticiler, tartımlar, fiyatlar, ödemeler, stok, satış partileri ve duyurular.

Veritabanı `src/SiirtFistik.Web/siirtfistik.db` dosyasıdır (SQLite). Şema değişince bu dosya silinir; uygulama yeniden oluşturur.

## Sunum

`sunum.bat` siteyi başlatır ve ders sunumunu http://localhost:5278/sunum/ adresinde açar. Sunumun sağındaki pencerede canlı site durur ve bölüm değişince ilgili sayfaya geçer (KK-044). Sunum dosyası (`sunum/index.html`) doğrudan açılırsa, site çalışınca kendiliğinden bu adrese geçer.

Sunumdaki UML ve veritabanı diyagramlarının verisi koddan üretilir. Model ya da şema değişince yeniden üretin (KK-043):

```
dotnet run --project araclar/ModelCikar -p:GenerateDocumentationFile=true -- sunum/model.js
```

## Testler

```
dotnet test
```

Test adları `belgeler/kabul-kriterleri.md` içindeki madde numaralarını taşır (ör. `KB_T_05_...`). Testler yalnızca iş kurallarını (Çekirdek) sınar. Web katmanındaki kriterler (yetki, sayfa içeriği, veritabanı kısıtları) elle denenir.

## Klasörler

| Klasör | İçerik |
|---|---|
| `src/SiirtFistik.Cekirdek` | İş kuralları. Veritabanından ve arayüzden bağımsız. |
| `src/SiirtFistik.Web` | Ana site (`Pages/`), personel paneli (`Pages/Panel/`), üretici hesabı (`Pages/Hesabim/`), müşteri sayfaları (`Pages/Siparislerim/`); veritabanı, oturum açma, örnek veri. |
| `tests/SiirtFistik.Testler` | Kabul kriterlerinden türetilen birim testleri. |
| `belgeler/` | Karar kayıtları, belirsizlik kaydı, kabul kriterleri. |
| `sunum/` | Ders sunumu (HTML; dış kaynak yok). |
| `araclar/ModelCikar` | Sunumdaki diyagram verisini koddan üreten araç. |
