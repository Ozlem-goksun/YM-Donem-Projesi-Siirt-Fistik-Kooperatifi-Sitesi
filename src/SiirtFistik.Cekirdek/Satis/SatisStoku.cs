using SiirtFistik.Cekirdek.Stok;

namespace SiirtFistik.Cekirdek.Satis;

/// <summary>Bir sipariş satırının bir partiden aldığı pay. <paramref name="DepodanCiktiMi"/>: siparişin ödemesi alındı mı.</summary>
public sealed record TahsisBilgisi(Parti Parti, decimal Kg, bool DepodanCiktiMi);

/// <summary>
/// Satış stoğunun hesabı (KK-040, KB-PT-02). Siparişin miktarı verildiği anda partilerden ayrılır (tahsis);
/// ödemesi alınınca depodan çıkar. İptal edilen siparişin tahsisi sayılmaz.
/// <list type="bullet">
/// <item>Parti kalanı = parti ağırlığı − iptal edilmemiş siparişlerin tahsisleri. Sitede satılabilen miktar budur.</item>
/// <item>Kullanılabilir depo stoğu = depo stoğu − partilerde depoda duran miktar. Elle satış, işleme ve teslimat iptali yalnızca bundan yapılır.</item>
/// </list>
/// Böylece partiye ayrılmış fıstık başka işe gitmez ve ödemesi alınan sipariş her zaman depodan çıkabilir.
/// </summary>
public sealed class SatisStoku
{
    private readonly Dictionary<Parti, decimal> _kalan;

    public SatisStoku(IEnumerable<Parti> partiler, IEnumerable<TahsisBilgisi> aktifTahsisler, IReadOnlyDictionary<StokKalemi, decimal> depo)
    {
        Partiler = partiler.OrderBy(p => p.Id).ToList();
        var tahsisler = aktifTahsisler.ToList();
        _kalan = Partiler.ToDictionary(p => p, p => p.Kg - tahsisler.Where(t => ReferenceEquals(t.Parti, p)).Sum(t => t.Kg));

        var cikan = tahsisler.Where(t => t.DepodanCiktiMi).GroupBy(t => t.Parti).ToDictionary(g => g.Key, g => g.Sum(t => t.Kg));
        var kullanilabilir = new Dictionary<StokKalemi, decimal>();
        foreach (var k in StokKalemi.Hepsi)
        {
            var partideDuran = Partiler.Where(p => p.Kalem == k).Sum(p => p.Kg - cikan.GetValueOrDefault(p));
            kullanilabilir[k] = depo.GetValueOrDefault(k) - partideDuran;
        }
        KullanilabilirDepo = kullanilabilir;
    }

    public IReadOnlyList<Parti> Partiler { get; }

    /// <summary>Partiye ayrılmamış depo stoğu: elle satış, işleme ve teslimat iptali bundan yapılır.</summary>
    public IReadOnlyDictionary<StokKalemi, decimal> KullanilabilirDepo { get; }

    public decimal PartiKalani(Parti p) => _kalan.GetValueOrDefault(p);

    /// <summary>Sitede bu kalemden satılabilecek miktar: partilerin kalanlarının toplamı.</summary>
    public decimal Satilabilir(StokKalemi kalem) => Partiler.Where(p => p.Kalem == kalem).Sum(p => _kalan[p]);

    /// <summary>Kalanı olan partiler, en eskisi başta (önce giren önce çıkar).</summary>
    public IEnumerable<Parti> AcikPartiler(StokKalemi kalem) => Partiler.Where(p => p.Kalem == kalem && _kalan[p] > 0);

    /// <summary>Siparişin miktarını partilere dağıtır; kalanı azaltır. Satılabilir miktarı aşmadığı çağırandan önce denetlenir.</summary>
    internal List<(Parti Parti, decimal Kg)> Ayir(StokKalemi kalem, decimal kg)
    {
        var sonuc = new List<(Parti, decimal)>();
        foreach (var p in AcikPartiler(kalem).ToList())
        {
            if (kg <= 0) break;
            var al = Math.Min(kg, _kalan[p]);
            sonuc.Add((p, al));
            _kalan[p] -= al;
            kg -= al;
        }
        if (kg > 0)
            throw new InvalidOperationException("Satılabilir miktar yetmiyor.");
        return sonuc;
    }
}
