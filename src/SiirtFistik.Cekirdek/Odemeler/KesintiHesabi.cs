using SiirtFistik.Cekirdek.Ortak;

namespace SiirtFistik.Cekirdek.Odemeler;

/// <summary>Bir hakedişin kesintileri. Net değer = hakediş − kesintiler (avans hariç).</summary>
public sealed record KesintiDokumu(decimal Hakedis, decimal Stopaj, decimal BorsaTescil, decimal BagKur)
{
    public decimal ToplamKesinti => Stopaj + BorsaTescil + BagKur;
    public decimal NetDeger => Hakedis - ToplamKesinti;

    public static readonly KesintiDokumu Sifir = new(0m, 0m, 0m, 0m);

    public static KesintiDokumu Topla(IEnumerable<KesintiDokumu> dokumler) => dokumler.Aggregate(Sifir, (a, b) =>
        new(a.Hakedis + b.Hakedis, a.Stopaj + b.Stopaj, a.BorsaTescil + b.BorsaTescil, a.BagKur + b.BagKur));
}

/// <summary>
/// Kesinti hesabı (KB-O-03): her kesinti hakedişin yüzdesidir, ayrı ayrı kuruşa yuvarlanır.
/// Her teslimata ayrı uygulanır (müstahsil makbuzu gibi); ödeme satırı ve raporlar bu teslimat dökümlerinin toplamıdır,
/// böylece borsa tescil listesiyle ödeme listesi arasında kuruş farkı çıkmaz.
/// </summary>
public static class KesintiHesabi
{
    public static KesintiDokumu Hesapla(decimal hakedis, KesintiAyarlari k) => new(
        hakedis,
        Para.Oran(hakedis, k.StopajYuzde),
        Para.Oran(hakedis, k.BorsaTescilYuzde),
        Para.Oran(hakedis, k.BagKurYuzde));
}
