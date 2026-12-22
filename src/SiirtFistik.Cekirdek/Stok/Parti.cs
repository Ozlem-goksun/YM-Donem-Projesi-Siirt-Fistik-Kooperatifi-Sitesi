using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Ortak;
using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Cekirdek.Stok;

/// <summary>
/// Satışa ayrılan parti (KK-040). Kooperatif aynı sınıftaki fıstığı birleştirir; parti, hangi stok girişlerinden
/// (teslimat fişleri ve işleme kayıtları) oluştuğunu saklar. Müşteri parti numarasını görür, üretici adını görmez (KB-PT-03).
/// Parti silinmez ve kaynakları değişmez.
/// </summary>
public class Parti
{
    private readonly List<StokHareketi> _girisler = [];

    private Parti() { } // EF Core için

    public int Id { get; private set; }
    public UrunTuru UrunTuru { get; private set; }
    public KaliteSinifi? Sinif { get; private set; }
    public UrunHali Hal { get; private set; }
    /// <summary>Partiye giren toplam ağırlık (ödemeye esas ağırlıklar ve işlemeden çıkan kuru).</summary>
    public decimal Kg { get; private set; }
    /// <summary>En eski kaynağın yılı.</summary>
    public int HasatYili { get; private set; }
    public DateTime OlusturmaZamani { get; private set; }
    public string Olusturan { get; private set; } = "";

    public IReadOnlyList<StokHareketi> Girisler => _girisler;
    public StokKalemi Kalem => new(UrunTuru, Sinif, Hal);
    public string No => $"P{HasatYili}-{Id:D4}";

    /// <summary>
    /// Partiye alınabilecek stok girişleri (KB-PT-01): kalemi aynı, bir partide olmayan teslimat girişleri ve işleme girişleri.
    /// Girişi geri alınmış (iptal edilmiş) teslimat alınmaz. En eskisi başta.
    /// </summary>
    public static IReadOnlyList<StokHareketi> Adaylar(StokKalemi kalem, IEnumerable<StokHareketi> hareketler)
    {
        var liste = hareketler.ToList();
        var geriAlinan = liste.Where(h => h.Tur == StokHareketTuru.TeslimatIptali && h.TeslimatId is not null)
            .Select(h => h.TeslimatId!.Value).ToHashSet();
        return liste
            .Where(h => h.Kalem == kalem && h.PartiId is null && h.Parti is null && h.Kg > 0
                        && (h.Tur == StokHareketTuru.IslemeGirisi
                            || (h.Tur == StokHareketTuru.TeslimatGirisi && h.TeslimatId is int t && !geriAlinan.Contains(t))))
            .OrderBy(h => h.Zaman).ThenBy(h => h.Id)
            .ToList();
    }

    /// <summary>
    /// Seçilen girişlerden parti oluşturur (KB-PT-01). Seçilenlerin hepsi aday olmalıdır. Partinin miktarı, kalemin
    /// partiye alınmamış depo stoğunu (<paramref name="kullanilabilir"/>) aşamaz (KB-PT-02): elle satılmış ya da işlenmiş fıstık
    /// partiye alınıp sitede ikinci kez satılamaz.
    /// </summary>
    public static Sonuc<Parti> Olustur(StokKalemi? kalem, IReadOnlyCollection<int> secilenHareketIdleri, IEnumerable<StokHareketi> hareketler,
        decimal kullanilabilir, DateTime simdi, string olusturan)
    {
        if (kalem is null || !StokKalemi.Hepsi.Contains(kalem.Value))
            return Sonuc<Parti>.Basarisiz([new("Kalem", "Ürün seçilmelidir.")]);
        if (secilenHareketIdleri.Count == 0)
            return Sonuc<Parti>.Basarisiz([new("Secilenler", "Partiye en az bir giriş seçilmelidir.")]);

        var adaylar = Adaylar(kalem.Value, hareketler).ToDictionary(h => h.Id);
        if (secilenHareketIdleri.Any(id => !adaylar.ContainsKey(id)))
            return Sonuc<Parti>.Basarisiz([new("Secilenler", "Seçilen girişlerden biri bu ürüne ait değil ya da başka bir partide; sayfayı yenileyip yeniden seçin.")]);

        var secilen = secilenHareketIdleri.Distinct().Select(id => adaylar[id]).ToList();
        if (secilen.Sum(h => h.Kg) > kullanilabilir)
            return Sonuc<Parti>.Basarisiz([new("Secilenler",
                $"Seçilen girişler {secilen.Sum(h => h.Kg):#,##0.##} kg; depoda partiye alınabilecek {Math.Max(0, kullanilabilir):#,##0.##} kg var. Daha az giriş seçin.")]);
        var p = new Parti
        {
            UrunTuru = kalem.Value.Tur,
            Sinif = kalem.Value.Sinif,
            Hal = kalem.Value.Hal,
            Kg = secilen.Sum(h => h.Kg),
            HasatYili = secilen.Min(h => h.Zaman).Year,
            OlusturmaZamani = simdi,
            Olusturan = olusturan,
        };
        foreach (var h in secilen)
        {
            h.PartiyeAl(p);
            p._girisler.Add(h);
        }
        return Sonuc<Parti>.Basarili(p);
    }
}
