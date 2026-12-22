namespace SiirtFistik.Cekirdek.Ortak;

/// <summary>Bir iş kuralının ihlali. Alan, hatanın hangi girdiye ait olduğunu söyler (boşsa genel hata).</summary>
public sealed record Hata(string Alan, string Mesaj);

/// <summary>Ya geçerli bir değer ya da kural ihlalleri listesi taşır. İkisi birden olmaz.</summary>
public sealed class Sonuc<T> where T : class
{
    private Sonuc(T? deger, IReadOnlyList<Hata> hatalar)
    {
        Deger = deger;
        Hatalar = hatalar;
    }

    public T? Deger { get; }
    public IReadOnlyList<Hata> Hatalar { get; }
    public bool BasariliMi => Hatalar.Count == 0;

    public static Sonuc<T> Basarili(T deger) => new(deger, []);
    public static Sonuc<T> Basarisiz(IReadOnlyList<Hata> hatalar) =>
        hatalar.Count == 0
            ? throw new ArgumentException("Başarısız sonuç en az bir hata içermelidir.", nameof(hatalar))
            : new(null, hatalar);
}
