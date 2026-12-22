// Ana sayfa "Ham da getir, kuru da" bölümü (KK-021, KK-029): kaydırma eşiği geçilince
// ham aşama kısa bir yumuşak geçişle kuru aşamaya döner; geri kaydırınca ham aşamaya döner.
// Geçiş başladıktan sonra kendi tamamlanır; arada yarım kalmaz.
// Yalnızca 768 piksel ve üstünde, "hareketi azalt" kapalıyken çalışır.
// Aksi hâlde iki aşama alt alta, durgun kalır. Ekran genişliği değişirse mod da değişir.
(function () {
    const bolum = document.getElementById('fistikGecis');
    if (!bolum) return;
    const sahne = bolum.querySelector('.gecis-sahne');
    const uygun = window.matchMedia('(min-width: 768px) and (prefers-reduced-motion: no-preference)');

    // Bölüm iki aşamaya bölünür; sınır ortadadır (KK-031). İleri giderken %50'de kuruya geçer,
    // geri gelirken %40'ın altında hama döner. Geçiş kısa bir yumuşak solmayla tamamlanır (CSS).
    // Aradaki pay, eşiğin tam üstünde durunca ileri geri titremeyi önler.
    const KURUYA = 0.50, HAMA = 0.40;
    let kuru = false;
    let bekliyor = false;

    function ustYukseklik() {
        return parseFloat(getComputedStyle(document.documentElement).getPropertyValue('--ust-yukseklik')) || 0;
    }

    function guncelle() {
        bekliyor = false;
        if (!bolum.classList.contains('etkin')) return;
        const ust = ustYukseklik();
        const kutu = bolum.getBoundingClientRect();
        // Sahnenin yapışık kaldığı kaydırma mesafesi: bölüm yüksekliği eksi sahne yüksekliği
        const yol = kutu.height - sahne.offsetHeight;
        const ilerleme = yol > 0 ? Math.min(Math.max((ust - kutu.top) / yol, 0), 1) : 0;

        if (!kuru && ilerleme >= KURUYA) kuru = true;
        else if (kuru && ilerleme <= HAMA) kuru = false;

        bolum.classList.toggle('kuru', kuru);
    }

    function iste() {
        if (!bekliyor) {
            bekliyor = true;
            requestAnimationFrame(guncelle);
        }
    }

    function modSec() {
        bolum.classList.toggle('etkin', uygun.matches);
        if (!uygun.matches) {
            kuru = false;
            bolum.classList.remove('kuru');
        }
        iste();
    }

    window.addEventListener('scroll', iste, { passive: true });
    window.addEventListener('resize', iste);
    uygun.addEventListener('change', modSec);
    modSec();
})();
