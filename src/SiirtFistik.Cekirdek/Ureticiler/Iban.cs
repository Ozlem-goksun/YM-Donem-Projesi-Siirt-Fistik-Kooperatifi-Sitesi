using System.Numerics;

namespace SiirtFistik.Cekirdek.Ureticiler;

/// <summary>
/// Türkiye IBAN'ı: "TR" + 2 kontrol basamağı + 22 rakam, toplam 26 karakter.
/// Doğrulama ISO 13616 mod-97 kuralıyla yapılır. Toplu ödeme listesi bankaya bununla gider (KK-036).
/// </summary>
public static class Iban
{
    public const int Uzunluk = 26;

    /// <summary>Boşlukları atar ve büyük harfe çevirir: "tr12 0001 ..." → "TR120001...".</summary>
    public static string Duzenle(string metin) =>
        new string(metin.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant();

    public static bool GecerliMi(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return false;
        var s = Duzenle(metin);
        if (s.Length != Uzunluk || !s.StartsWith("TR") || !s[2..].All(char.IsAsciiDigit))
            return false;
        return Mod97(s[4..] + "TR" + s[2..4]) == 1;
    }

    /// <summary>24 haneli banka/hesap kısmına kontrol basamaklarını ekler. Örnek veri üretmek içindir.</summary>
    public static string KontrolBasamaklariniEkle(string yirmiIkiRakam)
    {
        if (yirmiIkiRakam.Length != 22 || !yirmiIkiRakam.All(char.IsAsciiDigit))
            throw new ArgumentException("22 rakam olmalıdır.", nameof(yirmiIkiRakam));
        var kontrol = 98 - Mod97(yirmiIkiRakam + "TR00");
        return $"TR{kontrol:D2}{yirmiIkiRakam}";
    }

    /// <summary>Okunur biçim: TR12 0001 2345 ...</summary>
    public static string Bicimle(string iban) =>
        string.Join(' ', Enumerable.Range(0, (iban.Length + 3) / 4).Select(i => iban.Substring(i * 4, Math.Min(4, iban.Length - i * 4))));

    private static int Mod97(string s)
    {
        // Harfler sayıya çevrilir: A=10 ... Z=35 (T=29, R=27).
        var sayisal = string.Concat(s.Select(c => char.IsAsciiLetter(c) ? (c - 'A' + 10).ToString() : c.ToString()));
        return (int)(BigInteger.Parse(sayisal) % 97);
    }
}
