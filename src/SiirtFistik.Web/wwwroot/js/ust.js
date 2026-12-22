// Ana sitenin üst kısmı (KK-025): kaydırınca sabit kalır, aşağı inince küçülür.
// Yüksekliği --ust-yukseklik değişkenine yazılır; bağlantıyla gidilen bölüm başlığı
// ve ana sayfadaki fıstık geçişi üst kısmın altında kalmasın diye kullanılır.
(function () {
    const ust = document.querySelector('.site-ust');
    if (!ust) return;

    // İki eşik: 80 pikselden sonra küçülür, 10 pikselin altında büyür.
    // Aradaki pay, eşiğin üstünde durunca ileri geri titremeyi önler.
    const KUCULT = 80, BUYUT = 10;
    let kucuk = false;
    let bekliyor = false;

    function guncelle() {
        bekliyor = false;
        const y = window.scrollY;
        if (!kucuk && y > KUCULT) kucuk = true;
        else if (kucuk && y < BUYUT) kucuk = false;
        ust.classList.toggle('kucuk', kucuk);
    }

    function yukseklikYaz() {
        document.documentElement.style.setProperty('--ust-yukseklik', ust.offsetHeight + 'px');
    }

    window.addEventListener('scroll', function () {
        if (!bekliyor) { bekliyor = true; requestAnimationFrame(guncelle); }
    }, { passive: true });

    new ResizeObserver(yukseklikYaz).observe(ust);
    guncelle();
    yukseklikYaz();
})();
