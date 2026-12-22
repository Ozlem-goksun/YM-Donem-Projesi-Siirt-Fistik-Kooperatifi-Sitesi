// Panel grafiklerinin ipucu ve imleci (KK-039). Grafik sunucuda çizilir; bu dosya yalnızca üzerine gelme ve
// klavye odağında değerleri gösterir. Metinler textContent ile yazılır. Aynı değerler sayfadaki tabloda da vardır.
(function () {
    "use strict";

    document.querySelectorAll("figure.grafik").forEach(function (grafik) {
        var veriEtiketi = grafik.querySelector("script.grafik-veri");
        var svg = grafik.querySelector("svg");
        if (!veriEtiketi || !svg) return;
        var veri = JSON.parse(veriEtiketi.textContent);
        var imlec = svg.querySelector(".grafik-imlec");

        var ipucu = document.createElement("div");
        ipucu.className = "grafik-ipucu";
        ipucu.setAttribute("role", "presentation");
        ipucu.hidden = true;
        grafik.appendChild(ipucu);

        function yaz(i) {
            var d = veri[i];
            ipucu.replaceChildren();
            var baslik = document.createElement("div");
            baslik.className = "grafik-ipucu-baslik";
            baslik.textContent = d.baslik;
            if (d.baslik) ipucu.appendChild(baslik);
            d.satirlar.forEach(function (s) {
                var satir = document.createElement("div");
                satir.className = "grafik-ipucu-satir";
                var anahtar = document.createElement("span");
                anahtar.className = "grafik-anahtar-cizgi";
                anahtar.style.background = "var(" + s.renk + ")";
                var deger = document.createElement("strong");
                deger.textContent = s.deger;
                var ad = document.createElement("span");
                ad.textContent = s.ad;
                satir.append(anahtar, deger, ad);
                ipucu.appendChild(satir);
            });
            if (d.toplam) {
                var toplam = document.createElement("div");
                toplam.className = "grafik-ipucu-toplam";
                toplam.textContent = d.toplam;
                ipucu.appendChild(toplam);
            }
        }

        function goster(hedef, istemciX, istemciY) {
            var i = Number(hedef.dataset.i);
            yaz(i);
            ipucu.hidden = false;
            svg.querySelectorAll(".grafik-dolgu").forEach(function (p) {
                p.classList.toggle("soluk", p.dataset.i !== hedef.dataset.i);
            });
            if (imlec && hedef.dataset.x) {
                imlec.setAttribute("x1", hedef.dataset.x);
                imlec.setAttribute("x2", hedef.dataset.x);
                imlec.classList.add("gorunur");
            }
            // Konum: işaretçinin sağ üstü; sığmazsa soluna. Klavye odağında hedefin ortası.
            var kutu = grafik.getBoundingClientRect();
            if (istemciX === undefined) {
                var h = hedef.getBoundingClientRect();
                istemciX = h.left + h.width / 2;
                istemciY = h.top + h.height / 3;
            }
            var x = istemciX - kutu.left + 14;
            if (x + ipucu.offsetWidth > kutu.width) x = istemciX - kutu.left - ipucu.offsetWidth - 14;
            ipucu.style.left = Math.max(0, x) + "px";
            ipucu.style.top = Math.max(0, istemciY - kutu.top - ipucu.offsetHeight - 8) + "px";
        }

        function gizle() {
            ipucu.hidden = true;
            if (imlec) imlec.classList.remove("gorunur");
            svg.querySelectorAll(".grafik-dolgu.soluk").forEach(function (p) { p.classList.remove("soluk"); });
        }

        svg.querySelectorAll(".grafik-hedef").forEach(function (hedef) {
            hedef.addEventListener("pointermove", function (e) { goster(hedef, e.clientX, e.clientY); });
            hedef.addEventListener("pointerleave", gizle);
            hedef.addEventListener("focus", function () { goster(hedef); });
            hedef.addEventListener("blur", gizle);
        });
    });
})();
