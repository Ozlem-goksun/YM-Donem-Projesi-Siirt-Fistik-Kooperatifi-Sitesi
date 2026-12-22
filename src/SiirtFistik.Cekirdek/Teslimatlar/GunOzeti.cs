namespace SiirtFistik.Cekirdek.Teslimatlar;

/// <summary>Bir ürün türünün (ham ya da kuru) net miktarı, ortak ve ortak dışı ayrı (KK-009).</summary>
public sealed record TurOzeti(decimal OrtakNetKg, decimal OrtakDisiNetKg)
{
    public static readonly TurOzeti Bos = new(0m, 0m);
    public decimal ToplamNetKg => OrtakNetKg + OrtakDisiNetKg;
}

/// <summary>
/// Bir grup teslimatın özeti. İptaller toplamlara katılmaz (KB-T-12);
/// ortak ve ortak dışı miktarlar tartım anındaki ortaklık durumuna göre ayrılır (KK-009, KB-T-13).
/// Ham ve kuru ayrı toplanır; iki ürünün kilosu birbirine eklenmez (KK-029, KB-T-18).
/// </summary>
public sealed record GunOzeti(int TeslimatSayisi, int IptalSayisi, TurOzeti Ham, TurOzeti Kuru)
{
    public static GunOzeti Hesapla(IEnumerable<Teslimat> teslimatlar)
    {
        var liste = teslimatlar.ToList();
        var gecerli = liste.Where(t => t.Durum != TeslimatDurumu.Iptal).ToList();
        return new GunOzeti(
            gecerli.Count,
            liste.Count - gecerli.Count,
            TurIcin(gecerli, UrunTuru.Ham),
            TurIcin(gecerli, UrunTuru.Kuru));
    }

    private static TurOzeti TurIcin(List<Teslimat> gecerli, UrunTuru tur)
    {
        var bu = gecerli.Where(t => t.UrunTuru == tur).ToList();
        return new TurOzeti(
            bu.Where(t => t.UreticiOrtakMiydi).Sum(t => t.NetKg),
            bu.Where(t => !t.UreticiOrtakMiydi).Sum(t => t.NetKg));
    }
}
