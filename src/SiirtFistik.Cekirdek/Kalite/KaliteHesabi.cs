using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Cekirdek.Kalite;

/// <summary>Eksperin ölçümünden çıkan sonuç. Red ise sınıf ve ödemeye esas ağırlık yoktur.</summary>
public sealed record KaliteSonucu(bool ReddedildiMi, KaliteSinifi? Sinif, decimal OdemeyeEsasKg, decimal NemDusumuKg);

/// <summary>
/// Kalite kuralı (KK-036). Eksper ölçer, sınıfı sistem verir; aynı ölçüm her zaman aynı sonucu verir.
/// <list type="bullet">
/// <item>Kuru: sınıf çıtlak oranından gelir (A ≥ %80, B ≥ %60, altı C; sınırlar ayarda).</item>
/// <item>Kuru: standart nemin üstündeki her puan net ağırlıktan yüzde olarak düşülür (nem %9, standart %7 → %2 düşüm).</item>
/// <item>Kuru: nem red sınırının üstündeyse (tam sınır kabul edilir) alım reddedilir.</item>
/// <item>Ham: yaş üründür; nem yalnızca kaydedilir, sınıf ve düşüm yoktur.</item>
/// </list>
/// </summary>
public static class KaliteHesabi
{
    public static KaliteSonucu Hesapla(UrunTuru tur, decimal nemYuzde, decimal? citlakYuzde, decimal netKg, KaliteAyarlari a)
    {
        if (tur == UrunTuru.Ham)
            return new(false, null, netKg, 0m);

        if (citlakYuzde is null)
            throw new ArgumentNullException(nameof(citlakYuzde), "Kuru fıstıkta çıtlak oranı gerekir.");

        if (nemYuzde > a.RedNemYuzde)
            return new(true, null, 0m, 0m);

        var fazlaNem = Math.Max(0m, nemYuzde - a.StandartNemYuzde);
        var dusum = Para.Yuvarla(netKg * fazlaNem / 100m);
        var sinif = citlakYuzde >= a.ACitlakEnAzYuzde ? KaliteSinifi.A
                  : citlakYuzde >= a.BCitlakEnAzYuzde ? KaliteSinifi.B
                  : KaliteSinifi.C;
        return new(false, sinif, netKg - dusum, dusum);
    }
}
