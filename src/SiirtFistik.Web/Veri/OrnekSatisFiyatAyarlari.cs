namespace SiirtFistik.Web.Veri;

/// <summary>
/// Örnek verideki satış ürünleri ve kilo fiyatları (KK-040, KK-041). Değerler yalnızca appsettings.Development.json'daki
/// "OrnekSatisFiyatlari" bölümünde durur (KK-030). Sitede örnek oldukları yazılır.
/// </summary>
public sealed class OrnekSatisFiyatAyarlari
{
    public const string Bolum = "OrnekSatisFiyatlari";

    /// <summary>Anahtar: Ham, KuruA/B/C, KavrulmusA/B/C, Ic.</summary>
    public Dictionary<string, OrnekSatisFiyati> Urunler { get; set; } = [];
}

public sealed class OrnekSatisFiyati
{
    public decimal PerakendeTlKg { get; set; }
    public decimal ToptanTlKg { get; set; }
}
