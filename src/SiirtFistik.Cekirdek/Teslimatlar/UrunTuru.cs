namespace SiirtFistik.Cekirdek.Teslimatlar;

/// <summary>
/// Kooperatifin satın aldığı fıstığın hâli (KK-029). Ham ve kuru için ayrı günlük kilo fiyatı olur.
/// </summary>
public enum UrunTuru
{
    /// <summary>Yaş; dış kabuğu üstünde, dalından yeni toplanmış. Kooperatif kendi tesisinde işler.</summary>
    Ham = 1,

    /// <summary>Dış kabuğu ayrılmış, kurutulmuş.</summary>
    Kuru = 2,
}
