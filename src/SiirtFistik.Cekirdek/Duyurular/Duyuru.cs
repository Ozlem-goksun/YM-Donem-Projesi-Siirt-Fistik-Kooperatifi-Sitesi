using SiirtFistik.Cekirdek.Ortak;

namespace SiirtFistik.Cekirdek.Duyurular;

public sealed record DuyuruBilgisi(string? Baslik, string? Metin);

/// <summary>
/// Personelin panelden yazdığı, ana sitede herkese gösterilen duyuru (KK-015).
/// Yayından kaldırılabilir, arşivlenebilir ya da kalıcı olarak silinebilir (KK-033).
/// </summary>
public class Duyuru
{
    public const int BaslikAzamiUzunluk = 150;
    public const int MetinAzamiUzunluk = 4000;
    public const int AnaSayfadakiSayi = 3;

    private Duyuru() { } // EF Core için

    public int Id { get; private set; }
    public string Baslik { get; private set; } = "";
    public string Metin { get; private set; } = "";
    public DateTime YayinZamani { get; private set; }
    public bool YayindaMi { get; private set; }
    /// <summary>Arşivdeki duyuru panelin ana listesinde ve sitede görünmez; arşivden çıkarılabilir (KB-D-08).</summary>
    public bool ArsivdeMi { get; private set; }
    public string Yazan { get; private set; } = "";

    public static Sonuc<Duyuru> Olustur(DuyuruBilgisi bilgi, DateTime simdi, string yazan)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(yazan);
        var d = new Duyuru { YayinZamani = simdi, YayindaMi = true, Yazan = yazan };
        var hatalar = d.Uygula(bilgi);
        return hatalar.Count == 0 ? Sonuc<Duyuru>.Basarili(d) : Sonuc<Duyuru>.Basarisiz(hatalar);
    }

    /// <summary>Başlık ve metni değiştirir; yayın zamanı değişmez. Hata varsa hiçbir şey değişmez.</summary>
    public IReadOnlyList<Hata> Guncelle(DuyuruBilgisi bilgi) => Uygula(bilgi);

    public void YayindanKaldir() => YayindaMi = false;

    /// <summary>Arşivdeki duyuru doğrudan yayımlanamaz; önce arşivden çıkarılır.</summary>
    public void Yayinla()
    {
        if (ArsivdeMi)
            throw new InvalidOperationException("Arşivdeki duyuru yayımlanamaz; önce arşivden çıkarılmalıdır.");
        YayindaMi = true;
    }

    /// <summary>Duyuruyu arşive kaldırır. Arşivlenen duyuru yayından da kalkar.</summary>
    public void Arsivle()
    {
        ArsivdeMi = true;
        YayindaMi = false;
    }

    /// <summary>Duyuruyu arşivden çıkarır. Kendiliğinden yayımlanmaz; yayında değil olarak listeye döner.</summary>
    public void ArsivdenCikar() => ArsivdeMi = false;

    /// <summary>Metni paragraflara böler (boş satırlar paragraf ayırır). Sitede düz metin olarak gösterilir.</summary>
    public IEnumerable<string> Paragraflar() =>
        Metin.Replace("\r\n", "\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private List<Hata> Uygula(DuyuruBilgisi b)
    {
        var hatalar = new List<Hata>();
        var baslik = b.Baslik?.Trim() ?? "";
        var metin = b.Metin?.Trim() ?? "";

        if (baslik.Length == 0)
            hatalar.Add(new(nameof(b.Baslik), "Başlık girilmelidir."));
        else if (baslik.Length > BaslikAzamiUzunluk)
            hatalar.Add(new(nameof(b.Baslik), $"Başlık en fazla {BaslikAzamiUzunluk} karakter olabilir."));

        if (metin.Length == 0)
            hatalar.Add(new(nameof(b.Metin), "Duyuru metni girilmelidir."));
        else if (metin.Length > MetinAzamiUzunluk)
            hatalar.Add(new(nameof(b.Metin), $"Duyuru metni en fazla {MetinAzamiUzunluk} karakter olabilir."));

        if (hatalar.Count > 0)
            return hatalar;

        Baslik = baslik;
        Metin = metin;
        return hatalar;
    }
}

public static class DuyuruSorgulari
{
    /// <summary>
    /// Ana sitede gösterilecekler: yalnızca yayındakiler, en yeni üstte (KB-D-03, KB-D-04).
    /// IQueryable olduğu için hem veritabanı sorgusunda hem bellekteki listede aynı kural çalışır.
    /// </summary>
    public static IQueryable<Duyuru> SitedeGorunenler(this IQueryable<Duyuru> duyurular) =>
        duyurular.Where(d => d.YayindaMi && !d.ArsivdeMi).OrderByDescending(d => d.YayinZamani).ThenByDescending(d => d.Id);
}
