using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Html;

namespace SiirtFistik.Web.Veri;

/// <summary>Grafikteki bir seri: adı ve site.css'teki renk değişkeni (ör. "--grafik-ham").</summary>
public sealed record GrafikSerisi(string Ad, string Renk);

/// <summary>
/// Panel grafikleri (KK-039). Sunucuda, her istekte güncel veriden düz SVG olarak çizilir; kütüphane ve dış dosya yoktur.
/// Kurallar: tek eksen, 0 tabanı, 2px çizgi, en çok 24px sütun, ucu 4px yuvarlak ve tabanı düz,
/// dokunan dolgular arasında 2px boşluk, ızgara ince ve düz. Renkler yalnızca CSS değişkeninden gelir.
/// Metin hiçbir zaman seri renginde değildir. Üzerine gelince ya da odaklanınca ipucu gösterilir
/// (wwwroot/js/grafik.js); aynı değerler sayfadaki tabloda da vardır.
/// </summary>
public static class Grafik
{
    /// <summary>Kalemlerin sabit renkleri: her grafikte aynı kalem aynı renktir.</summary>
    public static readonly GrafikSerisi Ham = new("Ham", "--grafik-ham");
    public static readonly GrafikSerisi Kuru = new("Kuru", "--grafik-kuru-b");
    public static readonly GrafikSerisi KuruA = new("Kuru A", "--grafik-kuru-a");
    public static readonly GrafikSerisi KuruB = new("Kuru B", "--grafik-kuru-b");
    public static readonly GrafikSerisi KuruC = new("Kuru C", "--grafik-kuru-c");

    public static GrafikSerisi Kalem(SiirtFistik.Cekirdek.Teslimatlar.UrunTuru tur, SiirtFistik.Cekirdek.Kalite.KaliteSinifi? sinif) =>
        tur == SiirtFistik.Cekirdek.Teslimatlar.UrunTuru.Ham ? Ham
        : sinif switch { SiirtFistik.Cekirdek.Kalite.KaliteSinifi.A => KuruA, SiirtFistik.Cekirdek.Kalite.KaliteSinifi.B => KuruB, _ => KuruC };

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    private const int Ust = 14, Alt = 30, Sol = 64, YaziBoyu = 12;

    private static string S(double d) => Math.Round(d, 1).ToString("0.#", Inv);
    private static string E(string s) => WebUtility.HtmlEncode(s);

    /// <summary>Okunur eksen adımı: 1, 2, 2,5 ya da 5'in on katları. Tepe değeri adımın katına yuvarlanır.</summary>
    public static (decimal Adim, decimal Tepe) Olcek(decimal enBuyuk, int hedefAdim = 4)
    {
        if (enBuyuk <= 0)
            return (1, 4);
        var ham = (double)enBuyuk / hedefAdim;
        var kat = Math.Pow(10, Math.Floor(Math.Log10(ham)));
        var oran = ham / kat;
        var adim = (decimal)((oran <= 1 ? 1 : oran <= 2 ? 2 : oran <= 2.5 ? 2.5 : oran <= 5 ? 5 : 10) * kat);
        return (adim, Math.Ceiling(enBuyuk / adim) * adim);
    }

    // ------------------------------------------------------------------ çizgi

    /// <summary>
    /// Zamana göre çizgi grafiği (fiyat geçmişi). Tarih ekseni gerçek gün aralığıyla çizilir; eksik gün çizginin
    /// iki ucunu birleştirir. Uç değerler, birbirine çarpmıyorsa doğrudan etiketlenir; çarpıyorsa yalnızca açıklama kalır.
    /// </summary>
    public static IHtmlContent Cizgi(string baslik, IReadOnlyList<DateOnly> tarihler,
        IReadOnlyList<(GrafikSerisi Seri, IReadOnlyList<decimal> Degerler)> seriler, Func<decimal, string> bicim, int genislik = 680, int yukseklik = 260, Func<decimal, string>? eksen = null)
    {
        if (tarihler.Count == 0 || seriler.Count == 0)
            return HtmlString.Empty;

        const int sag = 112; // uç etiketleri için
        var cizimG = genislik - Sol - sag;
        var cizimY = yukseklik - Ust - Alt;
        var (adim, tepe) = Olcek(seriler.SelectMany(s => s.Degerler).DefaultIfEmpty(0).Max());
        var ilk = tarihler[0].DayNumber;
        var aralik = Math.Max(1, tarihler[^1].DayNumber - ilk);
        double X(DateOnly g) => tarihler.Count == 1 ? Sol + cizimG / 2.0 : Sol + (g.DayNumber - ilk) * (double)cizimG / aralik;
        double Y(decimal v) => Ust + cizimY - (double)(v / tepe) * cizimY;

        var sb = Bas(baslik, genislik, yukseklik);
        Izgara(sb, adim, tepe, Y, Sol, Sol + cizimG, eksen ?? bicim);
        foreach (var i in EtiketSirasi(tarihler.Count, Math.Max(2, cizimG / 70)))
            sb.Append($"<text class=\"grafik-eksen\" x=\"{S(X(tarihler[i]))}\" y=\"{yukseklik - 10}\" text-anchor=\"middle\">{tarihler[i]:dd.MM}</text>");

        // İmleç (crosshair): grafik.js taşır.
        sb.Append($"<line class=\"grafik-imlec\" x1=\"0\" x2=\"0\" y1=\"{Ust}\" y2=\"{Ust + cizimY}\" />");

        foreach (var (seri, d) in seriler)
        {
            var noktalar = string.Join(' ', tarihler.Select((t, i) => $"{S(X(t))},{S(Y(d[i]))}"));
            if (tarihler.Count > 1)
                sb.Append($"<polyline class=\"grafik-cizgi\" style=\"stroke:var({seri.Renk})\" points=\"{noktalar}\" />");
            sb.Append($"<circle class=\"grafik-nokta\" style=\"fill:var({seri.Renk})\" cx=\"{S(X(tarihler[^1]))}\" cy=\"{S(Y(d[^1]))}\" r=\"4\" />");
        }

        // Uç etiketleri: aralarında 15 pikselden az kalan varsa hiçbiri yazılmaz (kaydırıp çizgiden koparmak yerine).
        var uclar = seriler.Select(s => (s.Seri, Deger: s.Degerler[^1], Y: Y(s.Degerler[^1]))).OrderBy(u => u.Y).ToList();
        if (uclar.Zip(uclar.Skip(1)).All(p => p.Second.Y - p.First.Y >= 15))
            foreach (var u in uclar)
                sb.Append($"<text class=\"grafik-etiket\" x=\"{S(X(tarihler[^1]) + 10)}\" y=\"{S(u.Y + 4)}\">{E(u.Seri.Ad)} · {E(bicim(u.Deger))}</text>");

        // Üzerine gelme hedefleri: her tarih için tam yükseklikte, komşu tarihe kadar uzanan şerit.
        var ipuclari = new List<object>();
        for (var i = 0; i < tarihler.Count; i++)
        {
            var x = X(tarihler[i]);
            var sol = i == 0 ? Sol : (X(tarihler[i - 1]) + x) / 2;
            var sagX = i == tarihler.Count - 1 ? Sol + cizimG : (X(tarihler[i + 1]) + x) / 2;
            var satirlar = seriler.Select(s => new { ad = s.Seri.Ad, renk = s.Seri.Renk, deger = bicim(s.Degerler[i]) }).ToList();
            ipuclari.Add(new { baslik = Bicim.Tarih(tarihler[i]), satirlar });
            var aciklama = Bicim.Tarih(tarihler[i]) + ": " + string.Join(", ", satirlar.Select(r => $"{r.ad} {r.deger}"));
            sb.Append($"<rect class=\"grafik-hedef\" data-i=\"{i}\" data-x=\"{S(x)}\" x=\"{S(sol)}\" y=\"{Ust}\" width=\"{S(Math.Max(1, sagX - sol))}\" height=\"{cizimY}\" tabindex=\"0\" aria-label=\"{E(aciklama)}\" />");
        }
        return Bitir(sb, ipuclari, Aciklama(seriler.Select(s => s.Seri), cizgi: true));
    }

    // ------------------------------------------------------------------ yığılmış sütun

    /// <summary>
    /// Yığılmış sütun grafiği (günlük alım). Seriler alttan üste sırayla yığılır; parçalar arasında 2px boşluk vardır.
    /// Yalnızca en yüksek sütunun toplamı yazılır; diğerleri eksenden, ipucundan ve tablodan okunur.
    /// </summary>
    public static IHtmlContent Sutun(string baslik, IReadOnlyList<string> etiketler, IReadOnlyList<string> uzunEtiketler,
        IReadOnlyList<(GrafikSerisi Seri, IReadOnlyList<decimal> Degerler)> seriler, Func<decimal, string> bicim, int genislik = 1000, int yukseklik = 240, Func<decimal, string>? eksen = null)
    {
        var n = etiketler.Count;
        if (n == 0)
            return HtmlString.Empty;

        const int sag = 16;
        var cizimG = genislik - Sol - sag;
        var cizimY = yukseklik - Ust - Alt;
        var toplamlar = Enumerable.Range(0, n).Select(i => seriler.Sum(s => s.Degerler[i])).ToList();
        var (adim, tepe) = Olcek(toplamlar.Max());
        var yuva = (double)cizimG / n;
        var kalinlik = Math.Min(24, yuva * 0.6);
        double Y(decimal v) => Ust + cizimY - (double)(v / tepe) * cizimY;
        double Ortala(int i) => Sol + yuva * (i + 0.5);

        var sb = Bas(baslik, genislik, yukseklik);
        Izgara(sb, adim, tepe, Y, Sol, Sol + cizimG, eksen ?? bicim);
        foreach (var i in EtiketSirasi(n, Math.Max(2, cizimG / 56)))
            sb.Append($"<text class=\"grafik-eksen\" x=\"{S(Ortala(i))}\" y=\"{yukseklik - 10}\" text-anchor=\"middle\">{E(etiketler[i])}</text>");

        var enYuksek = toplamlar.IndexOf(toplamlar.Max());
        var ipuclari = new List<object>();
        for (var i = 0; i < n; i++)
        {
            var x = Ortala(i) - kalinlik / 2;
            var taban = Ust + cizimY;
            // En üstteki dolu parça yuvarlak uç alır; parçalar arasında 2px zemin boşluğu kalır.
            var sonDolu = seriler.Select((s, k) => (s, k)).LastOrDefault(p => p.s.Degerler[i] > 0).k;
            var birikim = 0m;
            for (var k = 0; k < seriler.Count; k++)
            {
                var v = seriler[k].Degerler[i];
                if (v <= 0)
                    continue;
                var alt = Y(birikim) - (birikim > 0 ? 2 : 0);
                birikim += v;
                var ust = Y(birikim);
                if (alt - ust < 0.5)
                    continue;
                sb.Append($"<path class=\"grafik-dolgu\" data-i=\"{i}\" style=\"fill:var({seriler[k].Seri.Renk})\" d=\"{Dikdortgen(x, ust, kalinlik, alt - ust, k == sonDolu)}\" />");
            }
            if (i == enYuksek && toplamlar[i] > 0)
                sb.Append($"<text class=\"grafik-etiket\" x=\"{S(Ortala(i))}\" y=\"{S(Y(toplamlar[i]) - 6)}\" text-anchor=\"middle\">{E(bicim(toplamlar[i]))}</text>");

            var satirlar = seriler.Select(s => new { ad = s.Seri.Ad, renk = s.Seri.Renk, deger = bicim(s.Degerler[i]) }).ToList();
            ipuclari.Add(new { baslik = uzunEtiketler[i], satirlar, toplam = "Toplam " + bicim(toplamlar[i]) });
            var aciklama = uzunEtiketler[i] + ": " + string.Join(", ", satirlar.Select(r => $"{r.ad} {r.deger}"));
            sb.Append($"<rect class=\"grafik-hedef\" data-i=\"{i}\" x=\"{S(Sol + yuva * i)}\" y=\"{Ust}\" width=\"{S(yuva)}\" height=\"{cizimY}\" tabindex=\"0\" aria-label=\"{E(aciklama)}\" />");
        }
        return Bitir(sb, ipuclari, Aciklama(seriler.Select(s => s.Seri), cizgi: false));
    }

    // ------------------------------------------------------------------ yatay çubuk

    /// <summary>
    /// Yatay çubuk grafiği (kalite dağılımı). Her çubuğun adı solda, değeri ucundadır; açıklama gerekmez.
    /// Renk, diğer grafiklerdeki aynı kalemin rengidir (renk kalemi izler).
    /// </summary>
    public static IHtmlContent Cubuk(string baslik, IReadOnlyList<(GrafikSerisi Kalem, decimal Deger)> kalemler,
        Func<decimal, string> bicim, int genislik = 460)
    {
        if (kalemler.Count == 0)
            return HtmlString.Empty;

        const int sol = 72, sag = 96, satir = 34, kalinlik = 20;
        var yukseklik = Ust + kalemler.Count * satir + 6;
        var cizimG = genislik - sol - sag;
        var tepe = Math.Max(1, kalemler.Max(k => k.Deger));

        var sb = Bas(baslik, genislik, yukseklik);
        sb.Append($"<line class=\"grafik-izgara\" x1=\"{sol}\" x2=\"{sol}\" y1=\"{Ust - 4}\" y2=\"{yukseklik - 4}\" />");
        var ipuclari = new List<object>();
        for (var i = 0; i < kalemler.Count; i++)
        {
            var (kalem, deger) = kalemler[i];
            var y = Ust + i * satir;
            var uzunluk = (double)(deger / tepe) * cizimG;
            sb.Append($"<text class=\"grafik-eksen grafik-ad\" x=\"{sol - 8}\" y=\"{S(y + kalinlik / 2.0 + 4)}\" text-anchor=\"end\">{E(kalem.Ad)}</text>");
            if (uzunluk >= 0.5)
                sb.Append($"<path class=\"grafik-dolgu\" data-i=\"{i}\" style=\"fill:var({kalem.Renk})\" d=\"{YatayDikdortgen(sol, y, uzunluk, kalinlik)}\" />");
            sb.Append($"<text class=\"grafik-etiket\" x=\"{S(sol + uzunluk + 6)}\" y=\"{S(y + kalinlik / 2.0 + 4)}\">{E(bicim(deger))}</text>");
            ipuclari.Add(new { baslik = "", satirlar = new[] { new { ad = kalem.Ad, renk = kalem.Renk, deger = bicim(deger) } } });
            sb.Append($"<rect class=\"grafik-hedef\" data-i=\"{i}\" x=\"0\" y=\"{y - 6}\" width=\"{genislik}\" height=\"{satir}\" tabindex=\"0\" aria-label=\"{E(kalem.Ad + ": " + bicim(deger))}\" />");
        }
        return Bitir(sb, ipuclari, aciklama: null);
    }

    // ------------------------------------------------------------------ ortak parçalar

    private static StringBuilder Bas(string baslik, int genislik, int yukseklik)
    {
        var sb = new StringBuilder();
        sb.Append($"<figure class=\"grafik\" style=\"max-width:{genislik}px\">");
        sb.Append("{{ACIKLAMA}}");
        sb.Append($"<div class=\"grafik-kaydir\"><svg viewBox=\"0 0 {genislik} {yukseklik}\" style=\"min-width:{Math.Min(genislik, 520)}px\" role=\"group\" aria-label=\"{E(baslik)}\" font-size=\"{YaziBoyu}\">");
        return sb;
    }

    private static IHtmlContent Bitir(StringBuilder sb, List<object> ipuclari, string? aciklama)
    {
        sb.Append("</svg></div>");
        // Veri JSON olarak gömülür; grafik.js ipucunu textContent ile yazar. "<" kaçırılır, betik kapanamaz.
        var json = JsonSerializer.Serialize(ipuclari).Replace("<", "\\u003c");
        sb.Append($"<script type=\"application/json\" class=\"grafik-veri\">{json}</script>");
        sb.Append("</figure>");
        return new HtmlString(sb.ToString().Replace("{{ACIKLAMA}}", aciklama ?? ""));
    }

    private static string Aciklama(IEnumerable<GrafikSerisi> seriler, bool cizgi) =>
        "<ul class=\"grafik-aciklama\">" + string.Concat(seriler.Select(s =>
            $"<li><span class=\"{(cizgi ? "grafik-anahtar-cizgi" : "grafik-anahtar-kutu")}\" style=\"background:var({s.Renk})\" aria-hidden=\"true\"></span>{E(s.Ad)}</li>")) + "</ul>";

    private static void Izgara(StringBuilder sb, decimal adim, decimal tepe, Func<decimal, double> y, int x1, int x2, Func<decimal, string> bicim)
    {
        for (var v = 0m; v <= tepe; v += adim)
        {
            sb.Append($"<line class=\"grafik-izgara{(v == 0 ? " grafik-taban" : "")}\" x1=\"{x1}\" x2=\"{x2}\" y1=\"{S(y(v))}\" y2=\"{S(y(v))}\" />");
            sb.Append($"<text class=\"grafik-eksen\" x=\"{x1 - 8}\" y=\"{S(y(v) + 4)}\" text-anchor=\"end\">{E(bicim(v))}</text>");
        }
    }

    /// <summary>Etiket yazılacak sıralar: ilk ve son her zaman, aradakiler eşit aralıkla, en çok <paramref name="enCok"/> tane.</summary>
    private static IEnumerable<int> EtiketSirasi(int n, int enCok)
    {
        if (n <= enCok)
            return Enumerable.Range(0, n);
        var adim = (int)Math.Ceiling((n - 1) / (double)(enCok - 1));
        var sira = Enumerable.Range(0, n).Where(i => i % adim == 0).ToList();
        if (sira.Count > 1 && n - 1 - sira[^1] < adim)
            sira.RemoveAt(sira.Count - 1); // sona çok yakınsa çakışmasın
        sira.Add(n - 1);
        return sira;
    }

    /// <summary>Dikey dikdörtgen: tabanı düz, üstü (yuvarlakUst ise) 4px yuvarlak.</summary>
    private static string Dikdortgen(double x, double y, double g, double h, bool yuvarlakUst)
    {
        var r = yuvarlakUst ? Math.Min(4, Math.Min(g / 2, h)) : 0;
        return $"M{S(x)},{S(y + h)}V{S(y + r)}Q{S(x)},{S(y)} {S(x + r)},{S(y)}H{S(x + g - r)}Q{S(x + g)},{S(y)} {S(x + g)},{S(y + r)}V{S(y + h)}Z";
    }

    /// <summary>Yatay dikdörtgen: soldaki taban düz, sağ uç 4px yuvarlak.</summary>
    private static string YatayDikdortgen(double x, double y, double u, double k)
    {
        var r = Math.Min(4, Math.Min(k / 2, u));
        return $"M{S(x)},{S(y)}H{S(x + u - r)}Q{S(x + u)},{S(y)} {S(x + u)},{S(y + r)}V{S(y + k - r)}Q{S(x + u)},{S(y + k)} {S(x + u - r)},{S(y + k)}H{S(x)}Z";
    }
}
