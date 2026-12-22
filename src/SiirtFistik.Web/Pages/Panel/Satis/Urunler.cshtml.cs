using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Satis;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Satis;

/// <summary>
/// Satış ürünleri ve fiyatları (KB-SA-01). Her stok kalemi için bir ürün; perakende ve toptan kilo fiyatını yönetici girer.
/// Fiyat değişikliği verilmiş siparişleri etkilemez.
/// </summary>
public class UrunlerModel(VeriTabani db, TimeProvider saat, SatisAyarlari ayarlar) : PageModel
{
    public List<(StokKalemi Kalem, SatisUrunu? Urun, decimal Satilabilir)> Satirlar { get; private set; } = [];
    public SatisAyarlari Ayarlar => ayarlar;

    /// <summary>Düzenlenen kalemin StokKalemi.Hepsi içindeki sırası.</summary>
    [BindProperty] public int Kalem { get; set; }
    [BindProperty] public UrunGirdisi Girdi { get; set; } = new();
    public int? HataliKalem { get; private set; }

    public async Task OnGetAsync() => await HazirlaAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!User.YoneticiMi())
            return Forbid();
        if (Kalem < 0 || Kalem >= StokKalemi.Hepsi.Count)
            return BadRequest();
        ModelState.Clear();
        var kalem = StokKalemi.Hepsi[Kalem];
        var simdi = saat.GetLocalNow().DateTime;
        var urun = (await db.SatisUrunleri.ToListAsync()).SingleOrDefault(u => u.Kalem == kalem);

        IReadOnlyList<SiirtFistik.Cekirdek.Ortak.Hata> hatalar;
        if (urun is null)
        {
            var s = SatisUrunu.Olustur(kalem, Girdi.PerakendeTlKg, Girdi.ToptanTlKg, Girdi.SatistaMi, Girdi.Aciklama, simdi, User.KullaniciAdi());
            hatalar = s.Hatalar;
            if (s.BasariliMi)
                db.SatisUrunleri.Add(s.Deger!);
        }
        else
            hatalar = urun.Guncelle(Girdi.PerakendeTlKg, Girdi.ToptanTlKg, Girdi.SatistaMi, Girdi.Aciklama, simdi, User.KullaniciAdi());

        if (hatalar.Count > 0)
        {
            ModelState.HatalariEkle(hatalar, nameof(Girdi));
            HataliKalem = Kalem;
            await HazirlaAsync();
            return Page();
        }
        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"{kalem.Ad}: satış bilgisi kaydedildi.";
        return RedirectToPage();
    }

    private async Task HazirlaAsync()
    {
        var urunler = await db.SatisUrunleri.AsNoTracking().ToListAsync();
        var stok = await db.SatisStokuAsync();
        Satirlar = StokKalemi.Hepsi.Select(k => (k, urunler.SingleOrDefault(u => u.Kalem == k), stok.Satilabilir(k))).ToList();
    }

    public class UrunGirdisi
    {
        [Display(Name = "Perakende ₺/kg")] public decimal? PerakendeTlKg { get; set; }
        [Display(Name = "Toptan ₺/kg")] public decimal? ToptanTlKg { get; set; }
        [Display(Name = "Sitede satışta")] public bool SatistaMi { get; set; }
        [Display(Name = "Açıklama")] public string? Aciklama { get; set; }
    }
}
