namespace SiirtFistik.Cekirdek.Ortak;

/// <summary>
/// Tutar ve ağırlık yuvarlama kuralı tek yerde: kuruşa (2 basamak), yarım kuruş yukarı (KK-036).
/// Her kesinti ayrı yuvarlanır; toplamlar yuvarlanmış değerlerden alınır.
/// </summary>
public static class Para
{
    public static decimal Yuvarla(decimal tutar) => Math.Round(tutar, 2, MidpointRounding.AwayFromZero);

    /// <summary>Üst sınır hesaplarında aşağı yuvarlar; sınır hiçbir zaman gerçek değeri aşmasın.</summary>
    public static decimal AsagiYuvarla(decimal tutar) => Math.Floor(tutar * 100m) / 100m;

    /// <summary>Oran yüzde olarak verilir: Oran(1000, 2) = 20.</summary>
    public static decimal Oran(decimal tutar, decimal yuzde) => Yuvarla(tutar * yuzde / 100m);
}
