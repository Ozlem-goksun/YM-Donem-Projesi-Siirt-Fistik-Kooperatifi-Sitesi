namespace SiirtFistik.Cekirdek.Ureticiler;

/// <summary>T.C. kimlik numarası biçim ve kontrol basamağı denetimi.</summary>
public static class TcKimlikNo
{
    /// <remarks>
    /// Kurallar: 11 rakam, ilk rakam 0 olamaz,
    /// 10. rakam = ((1+3+5+7+9. rakamlar) * 7 - (2+4+6+8. rakamlar)) mod 10,
    /// 11. rakam = (ilk 10 rakamın toplamı) mod 10.
    /// </remarks>
    public static bool GecerliMi(string? no)
    {
        if (no is null || no.Length != 11 || !no.All(char.IsAsciiDigit) || no[0] == '0')
            return false;

        var d = no.Select(c => c - '0').ToArray();
        var tekler = d[0] + d[2] + d[4] + d[6] + d[8];
        var ciftler = d[1] + d[3] + d[5] + d[7];
        var onuncu = ((tekler * 7 - ciftler) % 10 + 10) % 10;
        if (d[9] != onuncu)
            return false;

        return d.Take(10).Sum() % 10 == d[10];
    }

    /// <summary>İlk 9 haneye iki kontrol basamağını ekler. Örnek veri ve testler için.</summary>
    public static string KontrolBasamaklariniEkle(string dokuzHane)
    {
        if (dokuzHane.Length != 9 || !dokuzHane.All(char.IsAsciiDigit) || dokuzHane[0] == '0')
            throw new ArgumentException("9 rakam olmalı ve 0 ile başlamamalı.", nameof(dokuzHane));

        var d = dokuzHane.Select(c => c - '0').ToArray();
        var onuncu = (((d[0] + d[2] + d[4] + d[6] + d[8]) * 7 - (d[1] + d[3] + d[5] + d[7])) % 10 + 10) % 10;
        var onbirinci = (d.Sum() + onuncu) % 10;
        return $"{dokuzHane}{onuncu}{onbirinci}";
    }
}
