// Etkileşimli UML sınıf diyagramı ve veritabanı (ER) diyagramı.
// Veri model.js'ten gelir; model.js elle yazılmaz, koddan üretilir (araclar/ModelCikar). Dış kaynak yok.
(function () {
  'use strict';
  const M = window.MODEL;
  if (!M) return;
  const NS = 'http://www.w3.org/2000/svg';
  const FONT = getComputedStyle(document.body).fontFamily;
  const olcer = document.createElement('canvas').getContext('2d');

  function gen(metin, boyut, kalin) {
    olcer.font = (kalin ? '600 ' : '') + boyut + 'px ' + FONT;
    return olcer.measureText(metin).width;
  }
  function kisalt(metin, boyut, azami, kalin) {
    if (gen(metin, boyut, kalin) <= azami) return metin;
    let m = metin;
    while (m.length > 4 && gen(m + '…', boyut, kalin) > azami) m = m.slice(0, -1);
    return m + '…';
  }
  function s(tag, attrs, ebeveyn, metin) {
    const e = document.createElementNS(NS, tag);
    for (const k in attrs) if (attrs[k] != null) e.setAttribute(k, attrs[k]);
    if (metin != null) e.textContent = metin;
    if (ebeveyn) ebeveyn.appendChild(e);
    return e;
  }
  function h(tag, attrs, ebeveyn, metin) {
    const e = document.createElement(tag);
    for (const k in attrs) if (attrs[k] != null) e.setAttribute(k, attrs[k]);
    if (metin != null) e.textContent = metin;
    if (ebeveyn) ebeveyn.appendChild(e);
    return e;
  }
  function kacir(m) { return String(m ?? '').replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c])); }
  // Dikdörtgenin merkezinden (px, py) noktasına giden doğrunun kenarla kesiştiği nokta.
  function kenar(k, px, py) {
    const cx = k.x + k.w / 2, cy = k.y + k.h / 2, dx = px - cx, dy = py - cy;
    if (!dx && !dy) return { x: cx, y: cy };
    const t = Math.min(dx ? (k.w / 2) / Math.abs(dx) : Infinity, dy ? (k.h / 2) / Math.abs(dy) : Infinity);
    return { x: cx + dx * t, y: cy + dy * t };
  }

  // ---------------------------------------------------------------- Ortak kabuk: araç çubuğu, tuval, ayrıntı paneli
  function Kabuk(kap, o) {
    kap.classList.add('ed');
    const arac = h('div', { class: 'ed-arac' }, kap);
    const ara = h('input', { type: 'search', placeholder: o.araYer, 'aria-label': o.araYer, class: 'ed-ara' }, arac);
    const filtre = h('div', { class: 'ed-filtre', role: 'group', 'aria-label': o.filtreEtiket }, arac);
    const ek = h('div', { class: 'ed-ek' }, arac);
    const yak = h('div', { class: 'ed-yak', role: 'group', 'aria-label': 'Yakınlaştırma' }, arac);
    const bUzak = h('button', { type: 'button', title: 'Uzaklaştır', 'aria-label': 'Uzaklaştır' }, yak, '−');
    const bYakin = h('button', { type: 'button', title: 'Yakınlaştır', 'aria-label': 'Yakınlaştır' }, yak, '+');
    const bSig = h('button', { type: 'button', title: 'Tamamını göster' }, yak, 'Sığdır');
    const govde = h('div', { class: 'ed-govde' }, kap);
    const svg = s('svg', { class: 'ed-tuval', role: 'img', 'aria-label': o.etiket, tabindex: '-1' }, govde);
    const defs = s('defs', {}, svg);
    const kok = s('g', { class: 'ed-kok' }, svg);
    const panel = h('aside', { class: 'ed-panel', hidden: '', 'aria-live': 'polite' }, govde);
    const ipucu = h('p', { class: 'ed-ipucu' }, kap, o.ipucu);
    const lejant = h('div', { class: 'ed-lejant' }, kap);

    // Ok uçları
    const ucler = {
      'ok-acik': 'M0,0 L10,5 L0,10', 'ok-ucgen': 'M0,0 L10,5 L0,10 Z',
    };
    for (const id in ucler) {
      const m = s('marker', { id: o.onek + id, viewBox: '0 0 10 10', refX: '10', refY: '5', markerWidth: '9', markerHeight: '9', orient: 'auto-start-reverse', markerUnits: 'userSpaceOnUse' }, defs);
      s('path', { d: ucler[id], class: 'ed-uc ' + id }, m);
    }

    // Kaydırma ve yakınlaştırma
    const v = { x: 0, y: 0, k: 1 };
    function uygula() { kok.setAttribute('transform', `translate(${v.x.toFixed(1)},${v.y.toFixed(1)}) scale(${v.k.toFixed(4)})`); }
    function yakinlas(f, cx, cy) {
      const r = svg.getBoundingClientRect();
      if (cx == null) { cx = r.width / 2; cy = r.height / 2; }
      const k2 = Math.min(3, Math.max(0.08, v.k * f));
      v.x = cx - (cx - v.x) * (k2 / v.k); v.y = cy - (cy - v.y) * (k2 / v.k); v.k = k2; uygula();
    }
    function sigdir() {
      const b = kok.getBBox(), r = svg.getBoundingClientRect();
      if (!b.width || !r.width) return;
      v.k = Math.min((r.width - 30) / b.width, (r.height - 30) / b.height, 1.1);
      v.x = (r.width - b.width * v.k) / 2 - b.x * v.k; v.y = (r.height - b.height * v.k) / 2 - b.y * v.k; uygula();
    }
    function ortala(k) {
      const r = svg.getBoundingClientRect();
      v.k = Math.max(v.k, 0.85);
      const solPanel = panel.hidden ? 0 : panel.offsetWidth;
      v.x = (r.width - solPanel) / 2 - (k.x + k.w / 2) * v.k; v.y = r.height / 2 - (k.y + Math.min(k.h, r.height / v.k - 40) / 2) * v.k; uygula();
    }
    svg.addEventListener('wheel', e => {
      e.preventDefault();
      const r = svg.getBoundingClientRect();
      yakinlas(Math.exp(-e.deltaY * 0.0015), e.clientX - r.left, e.clientY - r.top);
    }, { passive: false });
    let surukle = null;
    svg.addEventListener('pointerdown', e => {
      if (e.button !== 0) return;
      surukle = { x: e.clientX, y: e.clientY, vx: v.x, vy: v.y, oldu: false };
      svg.classList.add('tutuldu');
    });
    window.addEventListener('pointermove', e => {
      if (!surukle) return;
      const dx = e.clientX - surukle.x, dy = e.clientY - surukle.y;
      if (Math.abs(dx) + Math.abs(dy) > 4) surukle.oldu = true;
      if (surukle.oldu) { v.x = surukle.vx + dx; v.y = surukle.vy + dy; uygula(); }
    });
    window.addEventListener('pointerup', () => {
      if (!surukle) return;
      kabuk.suruklendi = surukle.oldu; surukle = null; svg.classList.remove('tutuldu');
    });
    svg.addEventListener('keydown', e => {
      const adim = 60;
      if (e.key === '+' || e.key === '=') yakinlas(1.2);
      else if (e.key === '-') yakinlas(1 / 1.2);
      else if (e.key === '0') sigdir();
      else if (e.key === 'ArrowLeft') { v.x += adim; uygula(); }
      else if (e.key === 'ArrowRight') { v.x -= adim; uygula(); }
      else if (e.key === 'ArrowUp') { v.y += adim; uygula(); }
      else if (e.key === 'ArrowDown') { v.y -= adim; uygula(); }
      else return;
      e.preventDefault();
    });
    bUzak.addEventListener('click', () => yakinlas(1 / 1.25));
    bYakin.addEventListener('click', () => yakinlas(1.25));
    bSig.addEventListener('click', sigdir);

    function paneliAc(html) {
      panel.innerHTML = '<button type="button" class="ed-kapat" aria-label="Ayrıntıyı kapat">Kapat</button>' + html;
      panel.hidden = false;
      panel.scrollTop = 0;
    }
    function paneliKapat() { panel.hidden = true; panel.innerHTML = ''; }

    const kabuk = { kap, arac, ara, filtre, ek, svg, defs, kok, panel, lejant, ipucu, sigdir, ortala, yakinlas, paneliAc, paneliKapat, suruklendi: false, onek: o.onek };
    return kabuk;
  }

  // Grup süzgeci düğmeleri
  function filtreKur(kabuk, gruplar, secili, degisti) {
    kabuk.filtre.innerHTML = '';
    const hepsi = h('button', { type: 'button', class: 'ed-cip ed-hepsi' }, kabuk.filtre, 'Tümü');
    const dugmeler = gruplar.map(g => {
      const b = h('button', { type: 'button', class: 'ed-cip', 'aria-pressed': String(secili.has(g.ad)), title: g.ipucu || '' }, kabuk.filtre, g.etiket || g.ad);
      b.addEventListener('click', () => {
        if (secili.has(g.ad)) secili.delete(g.ad); else secili.add(g.ad);
        if (secili.size === 0) gruplar.forEach(x => secili.add(x.ad));
        guncelle(); degisti();
      });
      return b;
    });
    hepsi.addEventListener('click', () => { gruplar.forEach(x => secili.add(x.ad)); guncelle(); degisti(); });
    function guncelle() { dugmeler.forEach((b, i) => b.setAttribute('aria-pressed', String(secili.has(gruplar[i].ad)))); }
  }

  // ---------------------------------------------------------------- UML sınıf diyagramı
  function UML(kap) {
    const kabuk = Kabuk(kap, {
      onek: 'uml-', araYer: 'Sınıf ara (ör. Teslimat)', filtreEtiket: 'Modüller',
      etiket: 'UML sınıf diyagramı: SiirtFistik.Cekirdek ve personel sınıfı',
      ipucu: 'Sürükleyerek kaydırın, tekerlekle yakınlaştırın. Bir sınıfın üstüne gelince ilişkileri öne çıkar; tıklayınca bütün üyeleri ve kod açıklamaları açılır.',
    });
    const SIRA = [['Ureticiler', 'Teslimatlar', 'Kalite', 'Fiyatlar', 'Odemeler'], ['Stok', 'Satis', 'Raporlar'], ['Duyurular', 'Personeller', 'Web.Veri', 'Ortak']];
    const MODUL_AD = { 'Web.Veri': 'Web.Veri (panel)' };
    const TUR_SIRA = { class: 0, abstract: 0, record: 1, 'record struct': 1, struct: 1, static: 2, interface: 3, enum: 4 };
    const STEREO = { enum: '«enum»', record: '«record»', 'record struct': '«record struct»', struct: '«struct»', static: '«static»', interface: '«interface»', abstract: '«abstract»' };
    const tabloSinif = new Map(M.tablolar.map(t => [t.sinif, t.ad]));
    const siniflar = new Map(M.siniflar.map(c => [c.kimlik, c]));
    const moduller = [...new Set(M.siniflar.map(c => c.modul))];
    const gorunur = new Set(moduller);
    let duzey = 'ozellik', kullanim = false, secili = null;
    const kutular = new Map();
    let oklar = [];

    // Ek seçenekler
    const secim = h('select', { 'aria-label': 'Ayrıntı düzeyi' }, kabuk.ek);
    [['ad', 'Yalnızca ad'], ['ozellik', 'Özellikler'], ['tum', 'Özellik, sabit ve yöntemler']].forEach(([d, e]) => {
      const op = h('option', { value: d }, secim, e); if (d === duzey) op.selected = true;
    });
    secim.addEventListener('change', () => { duzey = secim.value; ciz(true); });
    const etk = h('label', { class: 'ed-onay' }, kabuk.ek);
    const kut = h('input', { type: 'checkbox' }, etk); etk.append(' Kullanım bağımlılıkları');
    kut.addEventListener('change', () => { kullanim = kut.checked; ciz(false); });

    filtreKur(kabuk, moduller.sort((a, b) => sira(a) - sira(b)).map(m => ({ ad: m, etiket: MODUL_AD[m] || m })), gorunur, () => ciz(true));
    function sira(m) { const d = SIRA.flat(); const i = d.indexOf(m); return i < 0 ? 99 : i; }

    kabuk.lejant.innerHTML =
      '<span><svg width="44" height="10"><line x1="2" y1="5" x2="40" y2="5" class="ed-l-iliski"/><path d="M33,1 L41,5 L33,9" class="ed-l-uc"/></svg> ilişki (özellik); yanında rol adı ve çokluk</span>' +
      '<span><svg width="44" height="10"><line x1="2" y1="5" x2="40" y2="5" class="ed-l-kullanim"/><path d="M33,1 L41,5 L33,9" class="ed-l-uc"/></svg> kullanım (yöntem parametresi ya da dönüşü)</span>' +
      '<span><b>+</b> public · <b>~</b> internal · <b>/</b> hesaplanan · <u>altı çizili</u> static</span>' +
      '<span><b class="ed-l-varlik">▬</b> «varlık»: veritabanında tablosu olan sınıf</span>';

    function satirlar(c) {
      if (c.tur === 'enum') return duzey === 'ad' ? [] : [c.degerler.map(d => ({ t: d.ad + ' = ' + d.deger }))];
      const b = [];
      if (duzey === 'ad') return b;
      const oz = (c.ozellikler || []).filter(p => !p.statik || duzey === 'tum')
        .map(p => ({ t: `${p.gorunurluk} ${p.hesaplanan ? '/' : ''}${p.ad} : ${p.tip}`, alti: p.statik }));
      if (duzey === 'tum') (c.alanlar || []).forEach(a => oz.push({ t: `${a.gorunurluk} ${a.ad} : ${a.tip}${a.sabit ? ' = ' + a.deger : ''}`, alti: a.statik }));
      b.push(oz);
      if (duzey === 'tum') b.push((c.yontemler || []).map(m => ({ t: `${m.gorunurluk} ${m.ad}(${m.parametreler.map(p => p.ad).join(', ')}) : ${m.donus}`, alti: m.statik })));
      return b;
    }

    function olc(c) {
      const st = tabloSinif.has(c.kimlik) ? '«varlık»' : STEREO[c.tur] || null;
      const bol = satirlar(c);
      let w = Math.max(gen(c.ad, 13, true), st ? gen(st, 11) : 0);
      bol.forEach(b => b.forEach(x => { w = Math.max(w, gen(x.t, 12)); }));
      w = Math.min(Math.max(w + 22, 130), 360);
      const bas = st ? 40 : 28;
      const hh = bas + bol.reduce((t, b) => t + Math.max(b.length, 0) * 15 + 10, 0);
      return { c, st, bol, w, h: hh, bas };
    }

    function ciz(sigsin) {
      kabuk.kok.innerHTML = '';
      kutular.clear(); oklar = [];
      const katOk = s('g', { class: 'ed-oklar' });
      const katKutu = s('g', { class: 'ed-kutular' });
      let y = 0;
      SIRA.forEach(satir => {
        let x = 0, satirH = 0;
        satir.concat(satir === SIRA[2] ? moduller.filter(m => !SIRA.flat().includes(m)) : []).forEach(md => {
          if (!gorunur.has(md)) return;
          const ogeler = M.siniflar.filter(c => c.modul === md)
            .sort((a, b) => (TUR_SIRA[a.tur] ?? 9) - (TUR_SIRA[b.tur] ?? 9) || (tabloSinif.has(b.kimlik) - tabloSinif.has(a.kimlik)) || a.ad.localeCompare(b.ad, 'tr'))
            .map(olc);
          if (!ogeler.length) return;
          const toplam = ogeler.reduce((t, o) => t + o.h + 16, 0);
          const hedefH = duzey === 'ad' ? 260 : duzey === 'ozellik' ? 620 : 900;
          const sutunSay = Math.min(4, Math.max(1, Math.round(toplam / hedefH)));
          const pay = toplam / sutunSay;
          const sutunlar = [[]]; let dolu = 0;
          ogeler.forEach(o => {
            if (dolu > 0 && dolu + o.h / 2 > pay && sutunlar.length < sutunSay) { sutunlar.push([]); dolu = 0; }
            sutunlar[sutunlar.length - 1].push(o); dolu += o.h + 16;
          });
          const PAD = 16, UST = 30;
          const g = s('g', { class: 'ed-modul' }, katKutu);
          let cx = x + PAD, enAlt = 0;
          sutunlar.forEach(sut => {
            const sw = Math.max(...sut.map(o => o.w));
            let cy = y + UST;
            sut.forEach(o => { o.x = cx; o.y = cy; o.w = sw; cy += o.h + 16; });
            enAlt = Math.max(enAlt, cy);
            cx += sw + 22;
          });
          const mw = cx - x - 22 + PAD, mh = enAlt - y + PAD - 16 + 6;
          const etiket = MODUL_AD[md] || md;
          s('rect', { x, y: y + 8, width: mw, height: mh - 8, rx: 5, class: 'ed-modul-zemin' }, g);
          s('rect', { x, y: y - 6, width: gen(etiket, 12, true) + 20, height: 20, rx: 3, class: 'ed-modul-sekme' }, g);
          s('text', { x: x + 10, y: y + 8, class: 'ed-modul-ad' }, g, etiket);
          ogeler.forEach(o => kutuCiz(o, g));
          x += mw + 36; satirH = Math.max(satirH, mh);
        });
        if (satirH) y += satirH + 46;
      });

      // İlişkiler
      const ciftler = new Map();
      M.iliskiler.forEach(r => {
        if (r.kaynak === r.hedef || !kutular.has(r.kaynak) || !kutular.has(r.hedef)) return;
        const tur = r.tur === 'iliski' ? 'iliski' : r.tur === 'kullanir' ? 'kullanim' : r.tur;
        const anahtar = r.kaynak + '>' + r.hedef;
        const var_ = ciftler.get(anahtar);
        if (var_) {
          if (tur === 'iliski') { if (var_.tur !== 'iliski') { var_.tur = 'iliski'; var_.adlar = []; } var_.adlar.push(r.ad + (r.cokluk ? ' ' + r.cokluk : '')); }
          else if (var_.tur === 'kullanim' && !var_.adlar.includes(r.ad + '()')) var_.adlar.push(r.ad + '()');
          return;
        }
        ciftler.set(anahtar, { kaynak: r.kaynak, hedef: r.hedef, tur, adlar: [tur === 'iliski' ? r.ad + (r.cokluk ? ' ' + r.cokluk : '') : r.ad + '()'] });
      });
      ciftler.forEach(o => {
        if (o.tur === 'kullanim' && !kullanim) return;
        const a = kutular.get(o.kaynak), b = kutular.get(o.hedef);
        const p1 = kenar(a, b.x + b.w / 2, b.y + b.h / 2), p2 = kenar(b, a.x + a.w / 2, a.y + a.h / 2);
        const g = s('g', { class: 'ed-ok ' + o.tur }, katOk);
        s('line', { x1: p1.x, y1: p1.y, x2: p2.x, y2: p2.y, 'marker-end': `url(#${kabuk.onek}${o.tur === 'kalitim' ? 'ok-ucgen' : 'ok-acik'})` }, g);
        const lx = p1.x + (p2.x - p1.x) * 0.72, ly = p1.y + (p2.y - p1.y) * 0.72;
        const metin = kisalt(o.adlar.join(', '), 11, 220);
        const tw = gen(metin, 11) + 8;
        const et = s('g', { class: 'ed-ok-etiket' }, g);
        s('rect', { x: lx - tw / 2, y: ly - 9, width: tw, height: 15, rx: 3 }, et);
        s('text', { x: lx, y: ly + 2, 'text-anchor': 'middle' }, et, metin);
        o.g = g; oklar.push(o);
      });
      kabuk.kok.appendChild(katKutu);
      kabuk.kok.appendChild(katOk);
      if (secili && !kutular.has(secili)) secili = null;
      vurgula(secili);
      if (sigsin) requestAnimationFrame(kabuk.sigdir);
    }

    function kutuCiz(o, ebeveyn) {
      const c = o.c;
      const g = s('g', { class: 'ed-kutu tur-' + c.tur.replace(' ', '-') + (tabloSinif.has(c.kimlik) ? ' varlik' : ''), tabindex: '0', role: 'button', 'aria-label': `${o.st ? o.st + ' ' : ''}${c.ad}, ${c.modul}` }, ebeveyn);
      g.dataset.k = c.kimlik;
      s('rect', { x: o.x, y: o.y, width: o.w, height: o.h, rx: 4, class: 'ed-cerceve' }, g);
      s('rect', { x: o.x + 0.75, y: o.y + 0.75, width: o.w - 1.5, height: o.bas - 0.75, rx: 3.5, class: 'ed-baslik-zemin' }, g);
      if (tabloSinif.has(c.kimlik)) s('rect', { x: o.x, y: o.y, width: o.w, height: 3, rx: 1.5, class: 'ed-varlik-serit' }, g);
      if (o.st) s('text', { x: o.x + o.w / 2, y: o.y + 16, 'text-anchor': 'middle', class: 'ed-stereo' }, g, o.st);
      s('text', { x: o.x + o.w / 2, y: o.y + (o.st ? 32 : 19), 'text-anchor': 'middle', class: 'ed-ad' + (c.tur === 'static' ? ' altcizgi' : '') }, g, c.ad);
      let y = o.y + o.bas;
      o.bol.forEach(b => {
        s('line', { x1: o.x, y1: y, x2: o.x + o.w, y2: y, class: 'ed-bolme' }, g);
        y += 5;
        b.forEach(x => {
          y += 15;
          s('text', { x: o.x + 8, y: y - 3, class: 'ed-satir' + (x.alti ? ' altcizgi' : '') }, g, kisalt(x.t, 12, o.w - 14));
        });
        y += 5;
      });
      const kutu = { x: o.x, y: o.y, w: o.w, h: o.h, g, c };
      kutular.set(c.kimlik, kutu);
      g.addEventListener('mouseenter', () => vurgula(c.kimlik));
      g.addEventListener('mouseleave', () => vurgula(secili));
      g.addEventListener('focus', () => vurgula(c.kimlik));
      g.addEventListener('click', () => { if (!kabuk.suruklendi) sec(c.kimlik); });
      g.addEventListener('keydown', e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); sec(c.kimlik); } });
    }

    function vurgula(k) {
      kabuk.svg.classList.toggle('odak', !!k);
      kutular.forEach(b => b.g.classList.remove('aktif', 'komsu'));
      oklar.forEach(o => o.g.classList.remove('aktif'));
      if (!k || !kutular.has(k)) return;
      kutular.get(k).g.classList.add('aktif');
      oklar.forEach(o => {
        if (o.kaynak === k || o.hedef === k) {
          o.g.classList.add('aktif');
          kutular.get(o.kaynak === k ? o.hedef : o.kaynak).g.classList.add('komsu');
          o.g.parentNode.appendChild(o.g);
        }
      });
    }

    function sec(k, ortalansin) {
      if (k && !gorunur.has(siniflar.get(k).modul)) { gorunur.add(siniflar.get(k).modul); filtreKur(kabuk, moduller.map(m => ({ ad: m, etiket: MODUL_AD[m] || m })), gorunur, () => ciz(true)); ciz(false); }
      secili = k; vurgula(k);
      if (!k) { kabuk.paneliKapat(); return; }
      kabuk.paneliAc(ayrinti(siniflar.get(k)));
      if (ortalansin) kabuk.ortala(kutular.get(k));
    }

    function ayrinti(c) {
      const tablo = tabloSinif.get(c.kimlik);
      let html = `<p class="ed-p-ust">${kacir(c.modul)}${tablo ? ' · tablo <b>' + kacir(tablo) + '</b>' : ''}</p>`;
      html += `<h4>${STEREO[c.tur] ? '<span class="ed-p-st">' + STEREO[c.tur] + '</span> ' : ''}${kacir(c.ad)}</h4>`;
      if (c.ozet) html += `<p class="ed-p-ozet">${kacir(c.ozet)}</p>`;
      if (c.tur === 'enum') {
        html += '<h5>Değerler</h5><table><tbody>' + c.degerler.map(d => `<tr><td><code>${kacir(d.ad)}</code></td><td class="sayi">${d.deger}</td><td>${kacir(d.ozet)}</td></tr>`).join('') + '</tbody></table>';
      } else {
        if (c.ozellikler?.length) html += '<h5>Özellikler</h5><table><thead><tr><th>Ad</th><th>Tip</th><th>Yazma</th></tr></thead><tbody>' + c.ozellikler.map(p =>
          `<tr><td><code>${p.gorunurluk} ${p.hesaplanan ? '/' : ''}${kacir(p.ad)}</code>${p.statik ? ' <small>static</small>' : ''}${p.ozet ? '<div class="ed-p-not">' + kacir(p.ozet) + '</div>' : ''}</td><td><code>${kacir(p.tip)}</code></td><td>${p.hesaplanan ? 'hesaplanır' : p.yazilir ? kacir(p.yazilir) + ' set' : 'salt okunur'}</td></tr>`).join('') + '</tbody></table>';
        if (c.alanlar?.length) html += '<h5>Sabitler ve alanlar</h5><table><tbody>' + c.alanlar.map(a =>
          `<tr><td><code>${a.gorunurluk} ${kacir(a.ad)}</code>${a.ozet ? '<div class="ed-p-not">' + kacir(a.ozet) + '</div>' : ''}</td><td><code>${kacir(a.tip)}</code></td><td>${a.sabit ? '= ' + kacir(a.deger) : a.statik ? 'static' : ''}</td></tr>`).join('') + '</tbody></table>';
        if (c.yapicilar?.length) html += '<h5>Yapıcılar</h5><ul>' + c.yapicilar.map(y =>
          `<li><code>${y.gorunurluk} ${kacir(c.ad.replace(/<.*>/, ''))}(${y.parametreler.map(p => kacir(p.ad) + ': ' + kacir(p.tip)).join(', ')})</code></li>`).join('') + '</ul>';
        if (c.yontemler?.length) html += '<h5>Yöntemler</h5><ul>' + c.yontemler.map(m =>
          `<li><code>${m.gorunurluk} ${kacir(m.ad)}(${m.parametreler.map(p => kacir(p.ad) + ': ' + kacir(p.tip)).join(', ')}) : ${kacir(m.donus)}</code>${m.statik ? ' <small>static</small>' : ''}${m.ozet ? '<div class="ed-p-not">' + kacir(m.ozet) + '</div>' : ''}</li>`).join('') + '</ul>';
      }
      const giden = M.iliskiler.filter(r => r.kaynak === c.kimlik && r.hedef !== c.kimlik && r.tur === 'iliski');
      const gelen = M.iliskiler.filter(r => r.hedef === c.kimlik && r.kaynak !== c.kimlik && r.tur === 'iliski');
      const kul = [...new Set(M.iliskiler.filter(r => r.kaynak === c.kimlik && r.tur === 'kullanir').map(r => r.hedef))].filter(x => x !== c.kimlik);
      const bag = (k, ek) => `<button type="button" class="ed-git" data-git="${kacir(k)}">${kacir(siniflar.get(k)?.ad || k)}</button>${ek ? ' <small>' + kacir(ek) + '</small>' : ''}`;
      if (giden.length) html += '<h5>Bu sınıftan çıkan ilişkiler</h5><ul class="ed-p-bag">' + giden.map(r => `<li>→ ${bag(r.hedef, r.ad + ' ' + r.cokluk)}</li>`).join('') + '</ul>';
      if (gelen.length) html += '<h5>Bu sınıfa gelen ilişkiler</h5><ul class="ed-p-bag">' + gelen.map(r => `<li>← ${bag(r.kaynak, r.ad + ' ' + r.cokluk)}</li>`).join('') + '</ul>';
      if (kul.length) html += '<h5>Kullandığı tipler</h5><p class="ed-p-bag">' + kul.map(k => bag(k)).join(' ') + '</p>';
      if (tablo) html += `<p><button type="button" class="ed-git" data-tablo="${kacir(tablo)}">Veritabanı diyagramında ${kacir(tablo)} tablosunu göster</button></p>`;
      return html;
    }

    kabuk.panel.addEventListener('click', e => {
      const b = e.target.closest('button');
      if (!b) return;
      if (b.classList.contains('ed-kapat')) sec(null);
      else if (b.dataset.git) sec(b.dataset.git, true);
      else if (b.dataset.tablo) document.dispatchEvent(new CustomEvent('ed:tablo', { detail: b.dataset.tablo }));
    });
    kabuk.svg.addEventListener('click', e => { if (!kabuk.suruklendi && !e.target.closest('.ed-kutu')) sec(null); });
    kabuk.ara.addEventListener('input', () => {
      const q = kabuk.ara.value.trim().toLocaleLowerCase('tr');
      kutular.forEach(b => b.g.classList.toggle('bulundu', !!q && b.c.ad.toLocaleLowerCase('tr').includes(q)));
    });
    kabuk.ara.addEventListener('keydown', e => {
      if (e.key !== 'Enter') return;
      const q = kabuk.ara.value.trim().toLocaleLowerCase('tr');
      const c = M.siniflar.find(x => x.ad.toLocaleLowerCase('tr') === q) || M.siniflar.find(x => x.ad.toLocaleLowerCase('tr').includes(q));
      if (c) sec(c.kimlik, true);
    });
    document.addEventListener('ed:sinif', e => { kap.closest('section')?.scrollIntoView(); setTimeout(() => sec(e.detail, true), 50); });

    ciz(true);
    return { sigdir: kabuk.sigdir };
  }

  // ---------------------------------------------------------------- Veritabanı (ER) diyagramı
  function ER(kap) {
    const kabuk = Kabuk(kap, {
      onek: 'er-', araYer: 'Tablo ya da sütun ara', filtreEtiket: 'Tablo grupları',
      etiket: 'Veritabanı diyagramı: tablolar, birincil ve yabancı anahtarlar',
      ipucu: 'Bir tablonun ya da FK sütununun üstüne gelince bağlantısı öne çıkar; tabloya tıklayınca sütunlar, indeksler ve CREATE TABLE komutu açılır.',
    });
    const DUZEN = [
      ['Ureticiler'],
      ['Teslimatlar', 'Avanslar'],
      ['OdemeListeleri', 'OdemeSatirlari'],
      ['StokHareketleri', 'Partiler'],
      ['SiparisTahsisleri', 'SiparisSatirlari', 'Siparisler'],
      ['Musteriler', 'SatisUrunleri'],
      ['GunlukFiyatlar', 'Personeller', 'Duyurular'],
    ];
    const GRUP = {
      Ureticiler: 'Alım ve ödeme', Teslimatlar: 'Alım ve ödeme', Avanslar: 'Alım ve ödeme', OdemeListeleri: 'Alım ve ödeme', OdemeSatirlari: 'Alım ve ödeme', GunlukFiyatlar: 'Alım ve ödeme',
      StokHareketleri: 'Stok', Partiler: 'Stok',
      SiparisTahsisleri: 'Satış', SiparisSatirlari: 'Satış', Siparisler: 'Satış', Musteriler: 'Satış', SatisUrunleri: 'Satış',
      Personeller: 'Yönetim', Duyurular: 'Yönetim',
    };
    const gruplar = ['Alım ve ödeme', 'Stok', 'Satış', 'Yönetim'];
    const gorunur = new Set(gruplar);
    const tablolar = new Map(M.tablolar.map(t => [t.ad, t]));
    const sinifTablo = new Map(M.tablolar.map(t => [t.sinif.split('.').pop(), t.ad]));
    let mantiksal = true, secili = null;
    const kutular = new Map();
    let baglar = [];

    // Mantıksal bağlar: adı "XId" olan, FK kısıtı olmayan sütunlar (X bir tablonun sınıfıysa).
    const mantiksalBaglar = [];
    M.tablolar.forEach(t => t.sutunlar.forEach(c => {
      if (c.pk || c.fk || !/^[A-Z]\w*Id$/.test(c.ad)) return;
      const hedef = sinifTablo.get(c.ad.slice(0, -2));
      if (hedef) mantiksalBaglar.push({ tablo: t.ad, sutun: c.ad, hedefTablo: hedef, hedefSutun: 'Id', mantiksal: true, zorunlu: !c.bos });
    }));

    const etk = h('label', { class: 'ed-onay' }, kabuk.ek);
    const kut = h('input', { type: 'checkbox', checked: '' }, etk); etk.append(' Kısıtsız (mantıksal) bağlar');
    kut.addEventListener('change', () => { mantiksal = kut.checked; ciz(false); });
    const bSql = h('button', { type: 'button', class: 'ed-dugme' }, kabuk.ek, 'Tüm SQL');
    bSql.addEventListener('click', () => { secili = null; vurgula(null); kabuk.paneliAc('<h4>Veritabanı şeması (SQLite)</h4><p class="ed-p-ozet">EF Core modelinden üretilen CREATE komutları. Şema değişince <code>siirtfistik.db</code> silinir, uygulama bu komutlarla yeniden kurar.</p><pre class="ed-sql">' + kacir(M.ddl.trim()) + '</pre>'); });
    filtreKur(kabuk, gruplar.map(g => ({ ad: g })), gorunur, () => ciz(true));

    kabuk.lejant.innerHTML =
      '<span><b class="ed-l-pk">PK</b> birincil anahtar · <b class="ed-l-fk">FK</b> yabancı anahtar · <b class="ed-l-u">U</b> tekil indeks</span>' +
      '<span><i>italik</i>: boş olabilir (NULL)</span>' +
      '<span><svg width="54" height="14"><path d="M2,7 H52" class="ed-l-fkcizgi"/><path d="M12,2 L2,7 L12,12 M16,2 V12" class="ed-l-fkcizgi"/><path d="M42,2 V12 M46,2 V12" class="ed-l-fkcizgi"/></svg> çok — bir (FK kısıtı)</span>' +
      '<span><svg width="54" height="14"><path d="M2,7 H52" class="ed-l-mantik"/></svg> kısıtsız bağ: sütun bir kimlik tutar ama veritabanında FK yok</span>';

    const SH = 19, BAS = 32;
    function olc(t) {
      let w = gen(t.ad, 14, true) + 30;
      t.sutunlar.forEach(c => { w = Math.max(w, 40 + gen(c.ad, 12, c.pk) + 18 + gen(tipYaz(c), 11) + 12); });
      return { t, w: Math.max(200, Math.ceil(w)), h: BAS + t.sutunlar.length * SH + 6 };
    }
    function tipYaz(c) { return (c.tip || '') + (c.uzunluk ? '(' + c.uzunluk + ')' : ''); }
    function tekilMi(t, sutun) { return t.indeksler.some(i => i.tekil && i.sutunlar.length === 1 && i.sutunlar[0] === sutun); }

    function ciz(sigsin) {
      kabuk.kok.innerHTML = ''; kutular.clear(); baglar = [];
      const katBag = s('g', { class: 'ed-oklar' }), katKutu = s('g', { class: 'ed-kutular' });
      let x = 0;
      DUZEN.forEach(sut => {
        const ogeler = sut.filter(a => tablolar.has(a) && gorunur.has(GRUP[a] || 'Yönetim')).map(a => olc(tablolar.get(a)));
        if (!ogeler.length) return;
        const sw = Math.max(...ogeler.map(o => o.w));
        let y = 0;
        ogeler.forEach(o => { o.x = x; o.y = y; o.w = sw; tabloCiz(o, katKutu); y += o.h + 44; });
        x += sw + 110;
      });
      // tanımlanmamış tablo kalırsa (model büyürse) sona ekle
      M.tablolar.filter(t => !DUZEN.flat().includes(t.ad) && gorunur.has(GRUP[t.ad] || 'Yönetim')).forEach((t, i) => { const o = olc(t); o.x = x; o.y = i * 300; tabloCiz(o, katKutu); });

      const hepsi = [];
      M.tablolar.forEach(t => t.fkler.forEach(f => hepsi.push({ tablo: t.ad, sutun: f.sutunlar[0], hedefTablo: f.hedefTablo, hedefSutun: f.hedefSutunlar[0], zorunlu: f.zorunlu, tekil: f.tekil, silinince: f.silinince, ad: f.ad })));
      if (mantiksal) hepsi.push(...mantiksalBaglar);
      const sayac = new Map();
      hepsi.forEach(b => {
        const a = kutular.get(b.tablo), z = kutular.get(b.hedefTablo);
        if (!a || !z) return;
        const ay = a.satirY(b.sutun), zy = z.satirY(b.hedefSutun);
        let yol, sx, tx, sdir, tdir;
        if (z.x > a.x + a.w) { sx = a.x + a.w; tx = z.x; sdir = 1; tdir = -1; }
        else if (z.x + z.w < a.x) { sx = a.x; tx = z.x + z.w; sdir = -1; tdir = 1; }
        else { sx = a.x + a.w; tx = z.x + z.w; sdir = 1; tdir = 1; }
        const anahtar = Math.round(sdir === tdir ? sx : Math.min(sx, tx));
        const n = (sayac.get(anahtar) || 0); sayac.set(anahtar, n + 1);
        if (sdir === tdir) { const ox = Math.max(sx, tx) + 26 + n * 12; yol = `M${sx},${ay} H${ox} V${zy} H${tx}`; }
        else { const mx = (sdir === 1 ? tx - 30 : tx + 30) - sdir * n * 10; yol = `M${sx},${ay} H${mx} V${zy} H${tx}`; }
        const g = s('g', { class: 'ed-ok bag' + (b.mantiksal ? ' mantiksal' : '') }, katBag);
        s('path', { d: yol, class: 'ed-bag-cizgi' }, g);
        // Çok ucu (FK tarafı): sıfır ya da çok; bir ucu (PK tarafı): zorunluysa tam bir, değilse sıfır ya da bir
        if (!b.mantiksal) {
          const cx = sx + sdir * 12;
          s('path', { d: `M${cx},${ay - 5} L${sx},${ay} L${cx},${ay + 5} M${sx},${ay} H${cx}`, class: 'ed-bag-uc' }, g);
          s('circle', { cx: sx + sdir * 17, cy: ay, r: 3.5, class: 'ed-bag-daire' }, g);
          const p1 = tx + tdir * 8, p2 = tx + tdir * 13;
          s('path', { d: `M${p1},${zy - 5} V${zy + 5}`, class: 'ed-bag-uc' }, g);
          if (b.zorunlu) s('path', { d: `M${p2},${zy - 5} V${zy + 5}`, class: 'ed-bag-uc' }, g);
          else s('circle', { cx: tx + tdir * 16, cy: zy, r: 3.5, class: 'ed-bag-daire' }, g);
        } else {
          s('circle', { cx: tx + tdir * 3, cy: zy, r: 2.5, class: 'ed-bag-nokta' }, g);
        }
        const baslik = s('title', {}, g, `${b.tablo}.${b.sutun} → ${b.hedefTablo}.${b.hedefSutun}` + (b.mantiksal ? ' (FK kısıtı yok)' : ` · silinince: ${b.silinince}`));
        void baslik;
        b.g = g; baglar.push(b);
      });
      kabuk.kok.appendChild(katKutu); kabuk.kok.appendChild(katBag);
      if (secili && !kutular.has(secili)) secili = null;
      vurgula(secili);
      if (sigsin) requestAnimationFrame(kabuk.sigdir);
    }

    function tabloCiz(o, ebeveyn) {
      const t = o.t;
      const g = s('g', { class: 'ed-kutu ed-tablo', tabindex: '0', role: 'button', 'aria-label': `Tablo ${t.ad}, ${t.sutunlar.length} sütun` }, ebeveyn);
      s('rect', { x: o.x, y: o.y, width: o.w, height: o.h, rx: 4, class: 'ed-cerceve' }, g);
      s('rect', { x: o.x + 0.75, y: o.y + 0.75, width: o.w - 1.5, height: BAS - 0.75, rx: 3.5, class: 'ed-baslik-zemin' }, g);
      s('text', { x: o.x + 10, y: o.y + 20, class: 'ed-ad' }, g, t.ad);
      s('text', { x: o.x + o.w - 8, y: o.y + 20, 'text-anchor': 'end', class: 'ed-stereo' }, g, t.sinif.split('.').pop());
      const satirlar = new Map();
      t.sutunlar.forEach((c, i) => {
        const y = o.y + BAS + i * SH;
        const sg = s('g', { class: 'ed-sutun' + (c.fk ? ' fk' : '') + (c.pk ? ' pk' : '') }, g);
        sg.dataset.sutun = c.ad;
        s('rect', { x: o.x + 1, y, width: o.w - 2, height: SH, class: 'ed-sutun-zemin' }, sg);
        const anahtar = [c.pk ? 'PK' : '', c.fk ? 'FK' : '', !c.pk && tekilMi(t, c.ad) ? 'U' : ''].filter(Boolean);
        anahtar.forEach((a, j) => s('text', { x: o.x + 8 + j * 18, y: y + 13.5, class: 'ed-anahtar a-' + a.toLowerCase() }, sg, a));
        s('text', { x: o.x + 44, y: y + 13.5, class: 'ed-satir' + (c.pk ? ' kalin' : '') + (c.bos ? ' bos' : '') }, sg, c.ad);
        s('text', { x: o.x + o.w - 8, y: y + 13.5, 'text-anchor': 'end', class: 'ed-tip' }, sg, tipYaz(c));
        satirlar.set(c.ad, y + SH / 2);
        sg.addEventListener('mouseenter', () => { if (c.fk || mantiksalBaglar.some(m => m.tablo === t.ad && m.sutun === c.ad)) vurgula(t.ad, c.ad); });
        sg.addEventListener('mouseleave', () => vurgula(t.ad));
      });
      const kutu = { x: o.x, y: o.y, w: o.w, h: o.h, g, t, satirY: ad => satirlar.get(ad) ?? (o.y + BAS / 2) };
      kutular.set(t.ad, kutu);
      g.addEventListener('mouseenter', () => vurgula(t.ad));
      g.addEventListener('mouseleave', () => vurgula(secili));
      g.addEventListener('focus', () => vurgula(t.ad));
      g.addEventListener('click', () => { if (!kabuk.suruklendi) sec(t.ad); });
      g.addEventListener('keydown', e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); sec(t.ad); } });
    }

    function vurgula(tablo, sutun) {
      kabuk.svg.classList.toggle('odak', !!tablo);
      kutular.forEach(b => { b.g.classList.remove('aktif', 'komsu'); b.g.querySelectorAll('.ed-sutun.isik').forEach(x => x.classList.remove('isik')); });
      baglar.forEach(b => b.g.classList.remove('aktif'));
      if (!tablo || !kutular.has(tablo)) return;
      kutular.get(tablo).g.classList.add('aktif');
      baglar.forEach(b => {
        const ilgili = sutun ? (b.tablo === tablo && b.sutun === sutun) : (b.tablo === tablo || b.hedefTablo === tablo);
        if (!ilgili) return;
        b.g.classList.add('aktif'); b.g.parentNode.appendChild(b.g);
        const diger = b.tablo === tablo ? b.hedefTablo : b.tablo;
        kutular.get(diger).g.classList.add('komsu');
        isikla(b.tablo, b.sutun); isikla(b.hedefTablo, b.hedefSutun);
      });
    }
    function isikla(tablo, sutun) { kutular.get(tablo)?.g.querySelector(`.ed-sutun[data-sutun="${sutun}"]`)?.classList.add('isik'); }

    function sec(ad, ortalansin) {
      const t = tablolar.get(ad);
      if (t && !gorunur.has(GRUP[ad] || 'Yönetim')) { gorunur.add(GRUP[ad] || 'Yönetim'); filtreKur(kabuk, gruplar.map(g => ({ ad: g })), gorunur, () => ciz(true)); ciz(false); }
      secili = t ? ad : null; vurgula(secili);
      if (!t) { kabuk.paneliKapat(); return; }
      kabuk.paneliAc(ayrinti(t));
      if (ortalansin) kabuk.ortala(kutular.get(ad));
    }

    function ayrinti(t) {
      let html = `<p class="ed-p-ust">${kacir(GRUP[t.ad] || '')} · sınıf <button type="button" class="ed-git" data-sinif="${kacir(t.sinif)}">${kacir(t.sinif)}</button></p><h4>${kacir(t.ad)}</h4>`;
      html += '<h5>Sütunlar</h5><table><thead><tr><th></th><th>Sütun</th><th>Tip</th><th>NULL</th></tr></thead><tbody>' + t.sutunlar.map(c =>
        `<tr><td>${[c.pk ? '<b class="ed-l-pk">PK</b>' : '', c.fk ? '<b class="ed-l-fk">FK</b>' : '', !c.pk && tekilMi(t, c.ad) ? '<b class="ed-l-u">U</b>' : ''].join(' ')}</td><td><code>${kacir(c.ad)}</code>${c.kimlikArtar ? ' <small>otomatik artar</small>' : ''}</td><td><code>${kacir(tipYaz(c))}</code> <small>${kacir(c.clrTip)}</small></td><td>${c.bos ? 'evet' : 'hayır'}</td></tr>`).join('') + '</tbody></table>';
      if (t.fkler.length) html += '<h5>Yabancı anahtarlar</h5><ul>' + t.fkler.map(f =>
        `<li><code>${kacir(f.sutunlar.join(', '))}</code> → <button type="button" class="ed-git" data-tablo="${kacir(f.hedefTablo)}">${kacir(f.hedefTablo)}</button><code>.${kacir(f.hedefSutunlar.join(', '))}</code><br><small>${kacir(f.ad)} · ${f.zorunlu ? 'zorunlu' : 'isteğe bağlı'} · silinince: ${silYaz(f.silinince)}</small></li>`).join('') + '</ul>';
      const mb = mantiksalBaglar.filter(m => m.tablo === t.ad);
      if (mb.length) html += '<h5>Kısıtsız bağlar</h5><ul>' + mb.map(m => `<li><code>${kacir(m.sutun)}</code> → <button type="button" class="ed-git" data-tablo="${kacir(m.hedefTablo)}">${kacir(m.hedefTablo)}</button><br><small>Sütun bu tablonun kimliğini tutar; veritabanında FK kısıtı yoktur, tutarlılığı kod sağlar.</small></li>`).join('') + '</ul>';
      const gelen = M.tablolar.flatMap(x => x.fkler.filter(f => f.hedefTablo === t.ad).map(f => ({ x: x.ad, f })));
      if (gelen.length) html += '<h5>Bu tabloya bağlananlar</h5><p class="ed-p-bag">' + gelen.map(g => `<button type="button" class="ed-git" data-tablo="${kacir(g.x)}">${kacir(g.x)}</button> <small>${kacir(g.f.sutunlar.join(', '))}</small>`).join(' · ') + '</p>';
      if (t.indeksler.length) html += '<h5>İndeksler</h5><ul>' + t.indeksler.map(i => `<li>${i.tekil ? '<b class="ed-l-u">U</b> ' : ''}<code>(${kacir(i.sutunlar.join(', '))})</code>${i.filtre ? ' <small>WHERE ' + kacir(i.filtre) + '</small>' : ''}</li>`).join('') + '</ul>';
      const re = new RegExp('CREATE TABLE "' + t.ad + '" \\([\\s\\S]*?\\n\\);', 'm');
      const tablo = (M.ddl.match(re) || [''])[0];
      const indeks = M.ddl.split('\n').filter(l => l.includes(' ON "' + t.ad + '" ')).join('\n');
      html += '<h5>SQL</h5><pre class="ed-sql">' + kacir((tablo + '\n\n' + indeks).trim()) + '</pre>';
      return html;
    }
    function silYaz(d) { return d === 'Cascade' ? 'Cascade (bağlı satırlar da silinir)' : d === 'Restrict' ? 'Restrict (bağlı satır varken silinemez)' : d === 'ClientSetNull' || d === 'SetNull' ? 'SetNull (bağ boşaltılır)' : d; }

    kabuk.panel.addEventListener('click', e => {
      const b = e.target.closest('button');
      if (!b) return;
      if (b.classList.contains('ed-kapat')) sec(null);
      else if (b.dataset.tablo) sec(b.dataset.tablo, true);
      else if (b.dataset.sinif) document.dispatchEvent(new CustomEvent('ed:sinif', { detail: b.dataset.sinif }));
    });
    kabuk.svg.addEventListener('click', e => { if (!kabuk.suruklendi && !e.target.closest('.ed-kutu')) sec(null); });
    kabuk.ara.addEventListener('input', () => {
      const q = kabuk.ara.value.trim().toLocaleLowerCase('tr');
      kutular.forEach(b => {
        b.g.classList.toggle('bulundu', !!q && b.t.ad.toLocaleLowerCase('tr').includes(q));
        b.g.querySelectorAll('.ed-sutun').forEach(x => x.classList.toggle('bulundu', !!q && x.dataset.sutun.toLocaleLowerCase('tr').includes(q)));
      });
    });
    kabuk.ara.addEventListener('keydown', e => {
      if (e.key !== 'Enter') return;
      const q = kabuk.ara.value.trim().toLocaleLowerCase('tr');
      const t = M.tablolar.find(x => x.ad.toLocaleLowerCase('tr').includes(q)) || M.tablolar.find(x => x.sutunlar.some(c => c.ad.toLocaleLowerCase('tr').includes(q)));
      if (t) sec(t.ad, true);
    });
    document.addEventListener('ed:tablo', e => { kap.closest('section')?.scrollIntoView(); setTimeout(() => sec(e.detail, true), 50); });

    ciz(true);
    return { sigdir: kabuk.sigdir };
  }

  // ---------------------------------------------------------------- Başlat
  const kurulanlar = [];
  document.querySelectorAll('[data-diyagram]').forEach(kap => {
    const d = kap.dataset.diyagram === 'uml' ? UML(kap) : ER(kap);
    kurulanlar.push({ kap, d, sigdi: false });
  });
  // Bölüm ilk kez göründüğünde sığdır (gizliyken ölçü alınamaz).
  if ('IntersectionObserver' in window) {
    const io = new IntersectionObserver(girdiler => girdiler.forEach(g => {
      const k = kurulanlar.find(x => x.kap === g.target);
      if (g.isIntersecting && k && !k.sigdi) { k.sigdi = true; k.d.sigdir(); }
    }), { threshold: 0.2 });
    kurulanlar.forEach(k => io.observe(k.kap));
  }
  window.addEventListener('resize', () => kurulanlar.forEach(k => k.d.sigdir()));
  document.querySelectorAll('[data-model-tarihi]').forEach(e => { e.textContent = M.olusturma; });
  document.querySelectorAll('[data-model-sayi]').forEach(e => {
    const n = { sinif: M.siniflar.length, tablo: M.tablolar.length, iliski: M.iliskiler.filter(r => r.tur === 'iliski').length,
      fk: M.tablolar.reduce((t, x) => t + x.fkler.length, 0) }[e.dataset.modelSayi];
    if (n != null) e.textContent = n;
  });
})();
