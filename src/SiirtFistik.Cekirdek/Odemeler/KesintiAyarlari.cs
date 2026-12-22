namespace SiirtFistik.Cekirdek.Odemeler;

/// <summary>
/// Kesinti ve avans oranları. Değerler appsettings.json → "Kesintiler" bölümünden gelir ve ÖRNEKTİR (KK-036, B-010).
/// Gerçek oranlar mevzuattan doğrulanmadı: gelir vergisi stopajı (GVK 94/11), borsa tescil ücreti, Bağ-Kur prim kesintisi.
/// Her üreticiye aynı oranlar uygulanır.
/// </summary>
public sealed class KesintiAyarlari
{
    public const string Bolum = "Kesintiler";

    public decimal StopajYuzde { get; set; } = 2m;
    public decimal BorsaTescilYuzde { get; set; } = 0.2m;
    public decimal BagKurYuzde { get; set; } = 1m;

    /// <summary>Avans, teslim edilmiş ve ödenmemiş ürünün net değerinin en çok bu yüzdesi kadar verilir.</summary>
    public decimal AvansAzamiYuzde { get; set; } = 50m;

    public void Denetle()
    {
        if (new[] { StopajYuzde, BorsaTescilYuzde, BagKurYuzde }.Any(o => o < 0) || StopajYuzde + BorsaTescilYuzde + BagKurYuzde >= 100)
            throw new InvalidOperationException("Kesinti ayarı hatalı: oranlar negatif olamaz, toplamı %100'den küçük olmalı.");
        if (AvansAzamiYuzde is <= 0 or > 100)
            throw new InvalidOperationException("Kesinti ayarı hatalı: avans oranı 0'dan büyük ve en çok 100 olmalı.");
    }
}
