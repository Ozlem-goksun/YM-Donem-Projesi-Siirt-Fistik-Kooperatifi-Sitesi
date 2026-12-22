using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Kalite;
using SiirtFistik.Cekirdek.Stok;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Stok;

/// <summary>Depo stoku (KB-DP-01…05): ham, kuru A/B/C, kavrulmuş A/B/C ve iç; satış ve işleme (soyma, kavurma, kırma) kayıtları, hareket listesi.</summary>
public class IndexModel(VeriTabani db, TimeProvider saat) : PageModel
{
    public IReadOnlyDictionary<StokKalemi, decimal> Durum { get; private set; } = null!;
    /// <summary>Partiye ayrılmamış stok: elle satış ve işleme yalnızca bundan yapılır (KB-PT-02).</summary>
    public IReadOnlyDictionary<StokKalemi, decimal> Kullanilabilir { get; private set; } = null!;
    public List<StokHareketi> Hareketler { get; private set; } = [];

    [BindProperty] public SatisGirdisi Satis { get; set; } = new();
    [BindProperty] public IslemeGirdisi Isleme { get; set; } = new();

    public async Task OnGetAsync() => await HazirlaAsync();

    public async Task<IActionResult> OnPostSatisAsync()
    {
        ModelState.Clear(); // Yalnızca bu formun alanları denetlenir.
        await HazirlaAsync();
        StokKalemi? kalem = Satis.Kalem is int i && i >= 0 && i < StokKalemi.Hepsi.Count ? StokKalemi.Hepsi[i] : null;
        var s = Depo.Satis(Kullanilabilir, kalem, Satis.Kg, Satis.Alici, saat.GetLocalNow().DateTime, User.KullaniciAdi());
        if (!s.BasariliMi)
        {
            ModelState.HatalariEkle(s.Hatalar, nameof(Satis));
            return Page();
        }
        db.StokHareketleri.Add(s.Deger!);
        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"Satış kaydedildi: {Bicim.Kg(Satis.Kg!.Value)} {kalem!.Value.Ad}.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostIslemeAsync()
    {
        ModelState.Clear();
        await HazirlaAsync();
        var s = Depo.Isleme(Kullanilabilir, Isleme.Tur, Isleme.GirdiKg, Isleme.CiktiKg, Isleme.Sinif, saat.GetLocalNow().DateTime, User.KullaniciAdi());
        if (!s.BasariliMi)
        {
            ModelState.HatalariEkle(s.Hatalar, nameof(Isleme));
            return Page();
        }
        db.StokHareketleri.AddRange(s.Deger!.Cikis, s.Deger.Giris);
        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"{s.Deger.Giris.Aciklama} kaydedildi.";
        return RedirectToPage();
    }

    private async Task HazirlaAsync()
    {
        var hepsi = await db.StokHareketleri.AsNoTracking().ToListAsync();
        Durum = Depo.Durum(hepsi);
        Kullanilabilir = (await db.SatisStokuAsync()).KullanilabilirDepo;
        Hareketler = hepsi.OrderByDescending(h => h.Zaman).ThenByDescending(h => h.Id).Take(100).ToList();
    }

    public class SatisGirdisi
    {
        /// <summary>StokKalemi.Hepsi içindeki sıra.</summary>
        [Display(Name = "Ürün")] public int? Kalem { get; set; }
        [Display(Name = "Miktar (kg)")] public decimal? Kg { get; set; }
        [Display(Name = "Alıcı")] public string? Alici { get; set; }
    }

    public class IslemeGirdisi
    {
        [Display(Name = "İşlem")] public IslemTuru? Tur { get; set; }
        [Display(Name = "İşlenen miktar (kg)")] public decimal? GirdiKg { get; set; }
        [Display(Name = "Çıkan miktar (kg)")] public decimal? CiktiKg { get; set; }
        [Display(Name = "Sınıf")] public KaliteSinifi? Sinif { get; set; }
    }
}
