using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Siparislerim;

/// <summary>
/// Sipariş verme (KB-SA-02…05). Sepet yerine tek sayfalık form: her ürünün her paketi için adet yazılır.
/// Koli satırları yalnızca onaylı firmaya açılır. Hesap ve stok denetimi çekirdekte yapılır; sayfadaki toplam yalnızca ön bilgidir.
/// </summary>
public class VerModel(VeriTabani db, TimeProvider saat, SatisAyarlari ayarlar) : PageModel
{
    public Musteri Musteri { get; private set; } = null!;
    public List<(SatisUrunu Urun, decimal Satilabilir)> Urunler { get; private set; } = [];
    public SatisAyarlari Ayarlar => ayarlar;
    /// <summary>Ürünler sayfasından "Sipariş ver" ile gelinen ürün; formda öne çıkarılır.</summary>
    public int? SeciliUrun { get; private set; }

    /// <summary>Anahtar "ürünId-gram" (ör. "3-250"), değer adet.</summary>
    [BindProperty] public Dictionary<string, int?> Adet { get; set; } = [];
    [BindProperty] public TeslimSekli? Teslim { get; set; }
    [BindProperty, Display(Name = "Teslim alacak kişi")] public string? AliciAdi { get; set; }
    [BindProperty, Display(Name = "Telefon")] public string? Telefon { get; set; }
    [BindProperty, Display(Name = "Teslimat adresi")] public string? Adres { get; set; }
    [BindProperty, Display(Name = "Not")] public string? Not { get; set; }

    public static string Anahtar(int urunId, decimal paketKg) => $"{urunId}-{paketKg * 1000:0}";

    public int? GirilenAdet(int urunId, decimal paketKg) => Adet.GetValueOrDefault(Anahtar(urunId, paketKg));

    public async Task<IActionResult> OnGetAsync(int? urun)
    {
        if (!await YukleAsync())
            return NotFound();
        AliciAdi = Musteri.AdSoyad;
        Telefon = Musteri.Telefon;
        SeciliUrun = urun;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await YukleAsync(izle: true))
            return NotFound();
        // Bağlayıcının İngilizce iletileri yerine kendi iletimiz: tam sayı olarak okunamayan adet boş sayılmaz.
        var okunamayan = ModelState.Where(kv => kv.Key.StartsWith("Adet[") && kv.Value!.Errors.Count > 0).Select(kv => kv.Key).ToList();
        ModelState.Clear();
        if (okunamayan.Count > 0)
        {
            foreach (var k in okunamayan)
                ModelState.AddModelError(k, "Adedi tam sayı olarak yazın (ör. 2).");
            return Page();
        }

        var satirlar = new List<(int, decimal, int?)>();
        foreach (var (anahtar, adet) in Adet)
        {
            var p = anahtar.Split('-');
            if (p.Length == 2 && int.TryParse(p[0], out var urunId) && int.TryParse(p[1], NumberStyles.None, CultureInfo.InvariantCulture, out var gram))
                satirlar.Add((urunId, gram / 1000m, adet));
        }

        var stok = await db.SatisStokuAsync();
        var istek = new SiparisIstegi(satirlar, Teslim, AliciAdi, Telefon, Adres, Not);
        var urunler = await db.SatisUrunleri.AsNoTracking().ToListAsync();
        var s = Siparis.Olustur(Musteri, istek, urunler, stok, ayarlar, saat.GetLocalNow().DateTime);
        if (!s.BasariliMi)
        {
            foreach (var h in s.Hatalar)
                ModelState.AddModelError(h.Alan == nameof(SiparisIstegi.Teslim) ? nameof(Teslim) : h.Alan, h.Mesaj);
            return Page();
        }
        db.Siparisler.Add(s.Deger!);
        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"Siparişiniz alındı: {s.Deger!.No}. Ödemeyi aşağıdaki hesaba havale/EFT ile yapın; açıklamaya sipariş numarasını yazın.";
        return RedirectToPage("/Siparislerim/Detay", new { id = s.Deger.Id });
    }

    private async Task<bool> YukleAsync(bool izle = false)
    {
        var id = User.MusteriId();
        var m = izle ? await db.Musteriler.SingleOrDefaultAsync(x => x.Id == id)
                     : await db.Musteriler.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        if (m is null)
            return false;
        Musteri = m;
        var stok = await db.SatisStokuAsync();
        Urunler = (await db.SatisUrunleri.AsNoTracking().Where(u => u.SatistaMi).ToListAsync())
            .OrderBy(u => u.GrupSirasi).ThenBy(u => u.Sinif)
            .Select(u => (u, stok.Satilabilir(u.Kalem)))
            .ToList();
        return true;
    }
}
