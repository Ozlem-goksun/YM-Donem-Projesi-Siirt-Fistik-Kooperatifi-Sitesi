using System.Globalization;

namespace SiirtFistik.Cekirdek.Ortak;

/// <summary>
/// Personelin yazdığı ağırlık metnini sayıya çevirir.
/// Ondalık ayırıcı olarak virgül de nokta da kabul edilir; binlik ayırıcı kabul edilmez.
/// Böylece "1.234" yazıldığında 1234 değil 1,234 kg okunur ve ondalık basamak kuralına takılır (KB-T-07).
/// </summary>
public static class Kilogram
{
    /// <returns>Metin boşsa true ve null; geçerli sayıysa true ve değer; aksi halde false.</returns>
    public static bool Ayristir(string? metin, out decimal? deger)
    {
        deger = null;
        if (string.IsNullOrWhiteSpace(metin))
            return true;

        var s = metin.Trim().Replace(" ", "");
        if (s.Contains(',') && s.Contains('.'))
            return false;

        s = s.Replace(',', '.');
        if (!decimal.TryParse(s, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var sayi))
            return false;

        deger = sayi;
        return true;
    }

    public static int OndalikBasamakSayisi(decimal sayi) => (decimal.GetBits(sayi)[3] >> 16) & 0xFF;

    /// <summary>Sondaki gereksiz sıfırlar sayılmaz: 12,50 → 1 basamak.</summary>
    public static int AnlamliOndalikBasamak(decimal sayi) => OndalikBasamakSayisi(sayi / 1.000000000000000000000000000000000m);
}
