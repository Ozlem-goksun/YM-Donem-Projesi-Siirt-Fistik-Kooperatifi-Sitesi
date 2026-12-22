using SiirtFistik.Cekirdek.Teslimatlar;

namespace SiirtFistik.Cekirdek.Raporlar;

/// <summary>Grafikte bir sütun: bir gün ya da bir ay içinde alınan net ağırlık, türe göre (KB-R-04).</summary>
public sealed record AlimDilimi(DateOnly Baslangic, DateOnly Bitis, decimal HamKg, decimal KuruKg)
{
    public decimal ToplamKg => HamKg + KuruKg;
}

/// <summary>
/// Dönem içindeki alımın zamana yayılışı (KB-R-04). Tartım tarihine göre, iptal edilenler hariç, net kg.
/// Dönem <see cref="GunlukAzamiGun"/> günü geçmiyorsa günlük, geçiyorsa aylık dilimlenir.
/// Alım olmayan dilimler de sıfır olarak yer alır: boş gün grafikte görünür.
/// </summary>
public static class AlimSerisi
{
    public const int GunlukAzamiGun = 62;

    public static bool GunlukMu(DateOnly bas, DateOnly bit) => bit.DayNumber - bas.DayNumber + 1 <= GunlukAzamiGun;

    public static IReadOnlyList<AlimDilimi> Hesapla(DateOnly bas, DateOnly bit, IEnumerable<Teslimat> teslimatlar)
    {
        if (bit < bas)
            throw new ArgumentException("Bitiş başlangıçtan önce olamaz.");

        var dilimler = new List<(DateOnly Bas, DateOnly Bit)>();
        if (GunlukMu(bas, bit))
        {
            for (var g = bas; g <= bit; g = g.AddDays(1))
                dilimler.Add((g, g));
        }
        else
        {
            // Aylık: ilk ve son ay dönemin sınırında kesilir.
            for (var ay = new DateOnly(bas.Year, bas.Month, 1); ay <= bit; ay = ay.AddMonths(1))
            {
                var ayBas = ay < bas ? bas : ay;
                var aySon = ay.AddMonths(1).AddDays(-1);
                dilimler.Add((ayBas, aySon > bit ? bit : aySon));
            }
        }

        var gecerli = teslimatlar.Where(t => t.Durum != TeslimatDurumu.Iptal)
            .Select(t => (Gun: DateOnly.FromDateTime(t.TartimZamani), t.UrunTuru, t.NetKg))
            .Where(t => t.Gun >= bas && t.Gun <= bit)
            .ToList();

        return dilimler.Select(d =>
        {
            var icinde = gecerli.Where(t => t.Gun >= d.Bas && t.Gun <= d.Bit).ToList();
            return new AlimDilimi(d.Bas, d.Bit,
                icinde.Where(t => t.UrunTuru == UrunTuru.Ham).Sum(t => t.NetKg),
                icinde.Where(t => t.UrunTuru == UrunTuru.Kuru).Sum(t => t.NetKg));
        }).ToList();
    }
}
