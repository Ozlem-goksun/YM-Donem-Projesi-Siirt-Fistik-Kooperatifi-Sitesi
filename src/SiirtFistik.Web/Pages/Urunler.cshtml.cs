using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages;

/// <summary>
/// Herkese açık ürün sayfası (KB-SA-01, KK-040, KK-041): satıştaki ürünler gruplara ayrılır (çiğ kabuklu, kavrulmuş, iç, taze).
/// Her üründe perakende paketlerin ve toptan kolilerin fiyatı, satılabilir miktar ve şu an satılan partinin numarası
/// ile hasat yılı gösterilir. Üretici adı gösterilmez.
/// </summary>
public class UrunlerModel(VeriTabani db, SatisAyarlari ayarlar) : PageModel
{
    public sealed record UrunKarti(SatisUrunu Urun, decimal Satilabilir, Parti? SiradakiParti);
    public sealed record UrunGrubu(string Ad, string Kimlik, string Aciklama, string? Gorsel, int GorselBoyu, string? GorselAlt, List<UrunKarti> Urunler);

    public List<UrunGrubu> Gruplar { get; private set; } = [];
    public SatisAyarlari Ayarlar => ayarlar;
    public bool OrnekMi { get; private set; }

    /// <summary>
    /// Grup açıklaması ve görseli. Paketli ürünlerde kartta paket çizimi (_FistikPaketi, KK-042) durur;
    /// paketlenmeyen taze fıstıkta proje sahibinin verdiği fotoğraf kullanılır.
    /// </summary>
    private static (string Kimlik, string Aciklama, string? Gorsel, int Boy, string? Alt) GrupBilgisi(SatisUrunu u) => u.GrupSirasi switch
    {
        0 => ("cig", "Dış kabuğu soyulmuş, kurutulmuş, kavrulmamış. Dilediğiniz gibi kavurabilir ya da çiğ yiyebilirsiniz.",
              null, 0, null),
        1 => ("kavrulmus", "Kendi tesisimizde kavrulur; kabuklu, yemeye hazır.",
              null, 0, null),
        2 => ("ic", "Sert kabuğu kırılıp ayıklanmış iç. Tatlıda, yemekte ve kahvaltıda kullanılır.", null, 0, null),
        _ => ("taze", "Hasat döneminde, dış kabuğuyla dalından yeni toplanmış. Bulunduğu sürece satılır.",
              "~/img/fistik-ham.webp", 900, "Dış kabuklu taze Siirt fıstıkları"),
    };

    /// <summary>Sınıfın kısa anlamı: sınıf, teslimatta ölçülen çıtlak oranına göre belirlenir (KK-036).</summary>
    public static string? SinifAciklamasi(SatisUrunu u) => u.Sinif switch
    {
        Cekirdek.Kalite.KaliteSinifi.A => "En yüksek çıtlak oranı; kabuğu kolay açılır.",
        Cekirdek.Kalite.KaliteSinifi.B => "Çıtlak oranı orta; günlük tüketim için.",
        Cekirdek.Kalite.KaliteSinifi.C => "Çıtlamamış tanesi daha çok; en uygun fiyat.",
        _ => null,
    };

    public async Task OnGetAsync()
    {
        var stok = await db.SatisStokuAsync();
        var urunler = (await db.SatisUrunleri.AsNoTracking().Where(u => u.SatistaMi).ToListAsync())
            .OrderBy(u => u.GrupSirasi).ThenBy(u => u.Sinif).ToList();
        OrnekMi = urunler.Any(u => u.Guncelleyen == OrnekVeri.Kaydeden);
        Gruplar = urunler.GroupBy(u => u.Grup).Select(g =>
        {
            var b = GrupBilgisi(g.First());
            // Sipariş en eski partiden karşılanır; müşteriye o parti gösterilir.
            var kartlar = g.Select(u => new UrunKarti(u, stok.Satilabilir(u.Kalem), stok.AcikPartiler(u.Kalem).FirstOrDefault())).ToList();
            return new UrunGrubu(g.Key, b.Kimlik, b.Aciklama, b.Gorsel, b.Boy, b.Alt, kartlar);
        }).ToList();
    }
}
