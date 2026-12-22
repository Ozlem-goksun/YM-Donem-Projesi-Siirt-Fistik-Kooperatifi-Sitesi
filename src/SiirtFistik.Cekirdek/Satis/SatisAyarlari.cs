using System.Globalization;

namespace SiirtFistik.Cekirdek.Satis;

/// <summary>
/// Tüketiciye ve firmalara satışın ayarları (KK-040, KK-041). Değerler örnektir; yalnızca appsettings.json → Satis bölümünde durur.
/// </summary>
public sealed class SatisAyarlari
{
    public const string Bolum = "Satis";
    private static readonly decimal[] VarsayilanPaketler = [0.25m, 0.5m, 1m];
    private static readonly decimal[] VarsayilanKoliler = [10m, 25m];

    /// <summary>
    /// Perakende paket büyüklükleri, kg. Herkes alır; perakende fiyat uygulanır.
    /// Ayar yoksa 250 g, 500 g, 1 kg. (Dizi ayarı varsayılanın üstüne eklenmesin diye boş başlar.)
    /// </summary>
    public decimal[]? PerakendePaketleriKg { get; set; }

    /// <summary>Toptan koli büyüklükleri, kg. Yalnızca onaylı firma alır; toptan fiyat uygulanır. Ayar yoksa 10 kg, 25 kg.</summary>
    public decimal[]? ToptanKolileriKg { get; set; }

    /// <summary>Kargoyla gönderimde siparişe eklenen sabit ücret. Alım noktasından teslimde ücret yoktur.</summary>
    public decimal KargoUcretiTl { get; set; } = 150m;

    /// <summary>Havale/EFT için hesap sahibi ve IBAN. Örnektir; sitede örnek olduğu yazılır.</summary>
    public string HavaleAlicisi { get; set; } = "Siirt Fıstığı Kooperatifi (örnek)";
    public string HavaleIban { get; set; } = "TR00 0000 0000 0000 0000 0000 00";

    public IReadOnlyList<decimal> Paketler => PerakendePaketleriKg is { Length: > 0 } p ? p.Order().ToArray() : VarsayilanPaketler;
    public IReadOnlyList<decimal> Koliler => ToptanKolileriKg is { Length: > 0 } k ? k.Order().ToArray() : VarsayilanKoliler;

    public bool KoliMi(decimal kg) => Koliler.Contains(kg);
    public bool GecerliPaketMi(decimal kg) => Paketler.Contains(kg) || Koliler.Contains(kg);

    /// <summary>Sitede görünen ad: "250 g", "1 kg", "10 kg koli".</summary>
    public string PaketAdi(decimal kg) => PaketAdiYaz(kg, KoliMi(kg));

    public static string PaketAdiYaz(decimal kg, bool koli) =>
        (kg < 1 ? $"{kg * 1000:0} g" : $"{kg.ToString("0.##", CultureInfo.GetCultureInfo("tr-TR"))} kg") + (koli ? " koli" : "");

    /// <summary>Uygulama başlarken ayarları denetler; hatalı ayarla uygulama başlamaz.</summary>
    public void Denetle()
    {
        if (Paketler.Any(p => p <= 0) || Koliler.Any(k => k <= 0))
            throw new InvalidOperationException("Satis: paket ve koli büyüklükleri sıfırdan büyük olmalıdır.");
        if (Paketler.Concat(Koliler).Any(x => decimal.Round(x, 3) != x))
            throw new InvalidOperationException("Satis: paket ve koli büyüklükleri en fazla 3 ondalık (gram) olabilir.");
        if (Koliler.Min() <= Paketler.Max())
            throw new InvalidOperationException("Satis: en küçük koli en büyük perakende paketten büyük olmalıdır.");
        if (KargoUcretiTl < 0)
            throw new InvalidOperationException("Satis:KargoUcretiTl eksi olamaz.");
    }
}
