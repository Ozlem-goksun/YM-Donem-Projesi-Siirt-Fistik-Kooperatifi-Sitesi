namespace SiirtFistik.Cekirdek.Kalite;

/// <summary>
/// Kalite kurallarının sınırları. Değerler appsettings.json → "Kalite" bölümünden gelir ve örnektir (KK-036).
/// Gerçek sınırlar kooperatifin ana sözleşmesi ve yönetim kurulu kararıyla belirlenir (B-009).
/// </summary>
public sealed class KaliteAyarlari
{
    public const string Bolum = "Kalite";

    /// <summary>Kuru fıstıkta kabul edilen nem. Bunun üstündeki her puan net ağırlıktan düşülür.</summary>
    public decimal StandartNemYuzde { get; set; } = 7m;

    /// <summary>Kuru fıstıkta bu nemin üstü alınmaz; teslimat reddedilir.</summary>
    public decimal RedNemYuzde { get; set; } = 12m;

    /// <summary>A sınıfı için en az çıtlak oranı.</summary>
    public decimal ACitlakEnAzYuzde { get; set; } = 80m;

    /// <summary>B sınıfı için en az çıtlak oranı. Altı C sınıfıdır.</summary>
    public decimal BCitlakEnAzYuzde { get; set; } = 60m;

    /// <summary>Ayarlar kendi içinde tutarlı mı? Değilse uygulama açılmaz.</summary>
    public void Denetle()
    {
        if (StandartNemYuzde is < 0 or >= 100 || RedNemYuzde <= StandartNemYuzde || RedNemYuzde >= 100)
            throw new InvalidOperationException("Kalite ayarı hatalı: 0 ≤ standart nem < red nemi < 100 olmalı.");
        if (BCitlakEnAzYuzde is < 0 or > 100 || ACitlakEnAzYuzde <= BCitlakEnAzYuzde || ACitlakEnAzYuzde > 100)
            throw new InvalidOperationException("Kalite ayarı hatalı: 0 ≤ B çıtlak sınırı < A çıtlak sınırı ≤ 100 olmalı.");
    }
}
