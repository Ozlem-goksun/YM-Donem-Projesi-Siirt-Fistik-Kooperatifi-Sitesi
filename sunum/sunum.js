// İçindekiler, klavyeyle gezinme, ilerleme çubuğu. Dış kaynak yok; internetsiz çalışır.
(function () {
  const bolumler = Array.from(document.querySelectorAll('section.bolum'));
  const liste = document.querySelector('.icindekiler ol');
  const sayac = document.querySelector('.ust .sayac');
  const bolumAdi = document.querySelector('.ust .bolum-adi');
  const ilerleme = document.querySelector('.ilerleme');
  const baglantilar = [];
  let sonHafta = null;

  bolumler.forEach((b, i) => {
    const hafta = b.dataset.hafta || '';
    if (hafta !== sonHafta) {
      const li = document.createElement('li');
      li.className = 'hafta-adi';
      li.textContent = hafta;
      liste.appendChild(li);
      sonHafta = hafta;
    }
    const li = document.createElement('li');
    const a = document.createElement('a');
    a.href = '#' + b.id;
    a.textContent = b.dataset.baslik;
    li.appendChild(a);
    liste.appendChild(li);
    baglantilar[i] = a;
  });

  // Sağdaki canlı site (KK-044): bölüm değişince o bölümün data-site adresine geçer. Kullanıcı pencerede başka
  // sayfaya giderse bölüm değişene kadar orada kalır. Site yalnızca aynı kökenden çerçevelenebilir.
  const onizleme = document.querySelector(".site-onizleme");
  const cerceve = onizleme && onizleme.querySelector(".so-cerceve");
  const adres = onizleme && onizleme.querySelector(".so-adres");
  const ayniKoken = /^https?:$/.test(location.protocol);
  let sonAdres = null, bekleyen = null;
  if (onizleme) {
    document.body.classList.add("so-var");
    if (!ayniKoken) { cerceve.hidden = true; onizleme.querySelector(".so-uyari").hidden = false; siteyiBekle(); }
    if (localStorage.getItem("sunum-site-gizli") === "1") document.body.classList.add("so-gizli");
    const gizleDugme = onizleme.querySelector("[data-so=gizle]");
    gizleDugme.setAttribute("aria-pressed", String(document.body.classList.contains("so-gizli")));
    gizleDugme.textContent = document.body.classList.contains("so-gizli") ? "Göster" : "Gizle";
    onizleme.addEventListener("click", e => {
      const b = e.target.closest("[data-so]");
      if (!b) return;
      if (b.dataset.so === "ac") window.open(cerceveAdresi() || sonAdres || "/", "_blank", "noopener");
      else {
        const gizli = document.body.classList.toggle("so-gizli");
        b.setAttribute("aria-pressed", String(gizli));
        b.textContent = gizli ? "Göster" : "Gizle";
        localStorage.setItem("sunum-site-gizli", gizli ? "1" : "0");
        if (!gizli && sonAdres) cerceve.src = sonAdres;
      }
    });
    cerceve.addEventListener("load", () => { const a = cerceveAdresi(); if (a) adres.textContent = a; });
  }
  // Dosya olarak açıldıysa: site çalışıyorsa sunumun site içindeki adresine geç; çalışmıyorsa birkaç saniyede bir yokla.
  function siteyiBekle() {
    const SITE = "http://localhost:5278/sunum/";
    const durum = onizleme.querySelector(".so-durum");
    function dene() {
      const s = document.createElement("script");
      s.src = SITE + "hazir.js?" + Date.now();
      s.onload = () => location.replace(SITE + location.hash);
      s.onerror = () => { s.remove(); if (durum) durum.textContent = "Site henüz yanıt vermiyor; birkaç saniyede bir yeniden deneniyor…"; setTimeout(dene, 3000); };
      document.head.appendChild(s);
    }
    dene();
  }
  function cerceveAdresi() {
    try { const l = cerceve.contentWindow.location; return l.href === "about:blank" ? null : l.pathname + l.search; } catch { return null; }
  }
  function siteyeGit(hedef) {
    if (!onizleme || !ayniKoken || !hedef || hedef === sonAdres) return;
    clearTimeout(bekleyen);
    bekleyen = setTimeout(() => {
      sonAdres = hedef;
      adres.textContent = hedef;
      if (!document.body.classList.contains("so-gizli")) cerceve.src = hedef;
    }, 300);
  }

  let gecerli = 0;
  function isaretle(i) {
    gecerli = i;
    siteyeGit(bolumler[i].dataset.site);
    baglantilar.forEach((a, j) => a.setAttribute('aria-current', j === i ? 'true' : 'false'));
    sayac.textContent = (i + 1) + ' / ' + bolumler.length;
    const b = bolumler[i];
    bolumAdi.textContent = (b.dataset.hafta ? b.dataset.hafta + ' · ' : '') + b.dataset.baslik;
    ilerleme.style.width = ((i + 1) / bolumler.length * 100) + '%';
  }

  function hangisi() {
    const orta = window.innerHeight * 0.35;
    let secilen = 0;
    bolumler.forEach((b, i) => { if (b.getBoundingClientRect().top <= orta) secilen = i; });
    return secilen;
  }
  window.addEventListener('scroll', () => { const i = hangisi(); if (i !== gecerli) isaretle(i); }, { passive: true });

  function git(i) {
    i = Math.max(0, Math.min(bolumler.length - 1, i));
    bolumler[i].scrollIntoView({ block: 'start' });
    history.replaceState(null, '', '#' + bolumler[i].id);
    isaretle(i);
  }

  document.addEventListener('keydown', (e) => {
    if (e.altKey || e.ctrlKey || e.metaKey) return;
    if (e.target.closest('input, textarea, select, .ed')) return;
    const k = e.key;
    if (k === 'ArrowRight' || k === 'PageDown' || (k === ' ' && !e.shiftKey)) { e.preventDefault(); git(hangisi() + 1); }
    else if (k === 'ArrowLeft' || k === 'PageUp' || (k === ' ' && e.shiftKey)) { e.preventDefault(); git(hangisi() - 1); }
    else if (k === 'Home') { e.preventDefault(); git(0); }
    else if (k === 'End') { e.preventDefault(); git(bolumler.length - 1); }
    else if (k === 'f' || k === 'F') {
      if (document.fullscreenElement) document.exitFullscreen();
      else document.documentElement.requestFullscreen && document.documentElement.requestFullscreen();
    }
  });

  isaretle(hangisi());
})();

// Diyagram sekmeleri (KK-046). Gizli sekmedeki diyagram ölçülemez; sekme açılınca yeniden sığdırılsın diye
// pencere boyutu olayı gönderilir. Diyagramlar arası geçiş düğmeleri (sınıftan tabloya) doğru sekmeyi açar.
(function () {
  const dugmeler = Array.from(document.querySelectorAll('[data-sekme]'));
  if (!dugmeler.length) return;
  function ac(ad) {
    dugmeler.forEach(b => b.setAttribute('aria-selected', String(b.dataset.sekme === ad)));
    document.querySelectorAll('[data-sekme-icerik]').forEach(p => { p.hidden = p.dataset.sekmeIcerik !== ad; });
    requestAnimationFrame(() => window.dispatchEvent(new Event('resize')));
  }
  dugmeler.forEach(b => b.addEventListener('click', () => ac(b.dataset.sekme)));
  dugmeler.forEach((b, i) => b.addEventListener('keydown', e => {
    if (e.key !== 'ArrowRight' && e.key !== 'ArrowLeft') return;
    e.preventDefault(); e.stopPropagation();
    const yeni = dugmeler[(i + (e.key === 'ArrowRight' ? 1 : -1) + dugmeler.length) % dugmeler.length];
    yeni.focus(); ac(yeni.dataset.sekme);
  }));
  document.addEventListener('ed:tablo', () => ac('er'));
  document.addEventListener('ed:sinif', () => ac('uml'));
})();
