using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SiirtFistik.Cekirdek.Duyurular;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages;

/// <summary>Ana sitenin giriş sayfası (herkese açık, KK-018).</summary>
public class IndexModel(VeriTabani db, TimeProvider saat, IOptions<OrnekFiyatAyarlari> ornekFiyatlar, SatisAyarlari satisAyarlari) : PageModel
{
    public DateTime Bugun { get; private set; }
    public List<Duyuru> SonDuyurular { get; private set; } = [];

    /// <summary>Yöneticinin girdiği en son fiyat (KB-F-06). Hiç girilmediyse boş; o zaman örnek fiyat gösterilir.</summary>
    public SiirtFistik.Cekirdek.Fiyatlar.GunlukFiyat? SonFiyat { get; private set; }

    /// <summary>Fiyat kartı ve ham/kuru bölümü aynı değerleri kullanır (KK-030).</summary>
    public decimal HamTlKg => SonFiyat?.HamTlKg ?? ornekFiyatlar.Value.HamTlKg;
    public decimal KuruTlKg => SonFiyat?.KuruATlKg ?? ornekFiyatlar.Value.KuruTlKg;
    /// <summary>Ham/kuru bölümünde kuru için en düşük sınıf fiyatı "₺/kg'dan başlayan fiyatlarla" diye gösterilir.</summary>
    public decimal KuruEnDusukTlKg => SonFiyat is { } f
        ? Math.Min(f.KuruATlKg, Math.Min(f.KuruBTlKg, f.KuruCTlKg))
        : Math.Min(ornekFiyatlar.Value.KuruTlKg, Math.Min(ornekFiyatlar.Value.KuruBTlKg, ornekFiyatlar.Value.KuruCTlKg));
    /// <summary>Fiyat ayardaki örnek fiyatsa ya da örnek veriyle girilmişse sitede "örnek fiyat" yazılır (KK-030).</summary>
    public bool OrnekMi => SonFiyat is null || SonFiyat.Giren == OrnekVeri.Kaydeden;

    /// <summary>Ana sayfadaki satış özeti (KK-040): satıştaki ürünlerin perakende fiyatı.</summary>
    public List<SatisUrunu> SatistakiUrunler { get; private set; } = [];
    public SatisAyarlari Ayarlar => satisAyarlari;
    /// <summary>Satış fiyatı örnek veriyle girildiyse "örnek" yazılır (KK-030).</summary>
    public bool SatisOrnekMi => SatistakiUrunler.Any(u => u.Guncelleyen == OrnekVeri.Kaydeden);

    public async Task OnGetAsync()
    {
        Bugun = saat.GetLocalNow().DateTime.Date;
        var bugun = DateOnly.FromDateTime(Bugun);
        SonFiyat = await db.GunlukFiyatlar.AsNoTracking().Where(f => f.Tarih <= bugun)
            .OrderByDescending(f => f.Tarih).FirstOrDefaultAsync();
        SatistakiUrunler = (await db.SatisUrunleri.AsNoTracking().Where(u => u.SatistaMi).ToListAsync())
            .OrderBy(u => u.GrupSirasi).ThenBy(u => u.Sinif).ToList();
        SonDuyurular = await db.Duyurular.AsNoTracking()
            .SitedeGorunenler()
            .Take(Duyuru.AnaSayfadakiSayi)
            .ToListAsync();
    }
}
