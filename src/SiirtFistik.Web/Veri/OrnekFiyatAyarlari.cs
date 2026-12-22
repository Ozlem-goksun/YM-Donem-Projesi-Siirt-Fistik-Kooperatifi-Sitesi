namespace SiirtFistik.Web.Veri;

/// <summary>
/// Ana sitede gösterilen örnek alış fiyatları (KK-030). Değerler appsettings.json'daki
/// "OrnekFiyatlar" bölümünden gelir; sayfalarda elle yazılmaz.
/// Yalnızca hiç günlük fiyat girilmemişken kullanılır; girildiyse en son fiyat gösterilir (KB-F-06).
/// Gösterildiğinde sitede bu fiyatların örnek olduğu belirtilir.
/// </summary>
public sealed class OrnekFiyatAyarlari
{
    public const string Bolum = "OrnekFiyatlar";

    /// <summary>Ham (yaş) fıstık, ₺/kg.</summary>
    public decimal HamTlKg { get; init; }

    /// <summary>Kuru fıstık, ₺/kg. Sınıflı fiyatta A sınıfının fiyatı.</summary>
    public decimal KuruTlKg { get; init; }

    /// <summary>Örnek veride kuru B ve C sınıfı fiyatı, ₺/kg.</summary>
    public decimal KuruBTlKg { get; init; }
    public decimal KuruCTlKg { get; init; }
}
