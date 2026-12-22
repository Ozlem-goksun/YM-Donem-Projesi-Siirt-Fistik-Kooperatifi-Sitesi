using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Fiyatlar;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Fiyatlar;

/// <summary>
/// Günlük fiyat (KB-F-01…06): her gün için ham, kuru A, B, C. Teslimata tartım gününün fiyatı uygulanır (B-003).
/// Fiyatı yalnızca yönetici girer ve düzeltir; o günün teslimatı ödeme listesine alındıysa fiyat kilitlenir.
/// </summary>
public class IndexModel(VeriTabani db, TimeProvider saat) : PageModel
{
    [BindProperty(SupportsGet = true)] public DateOnly? Tarih { get; set; }
    [BindProperty] public FiyatGirdisi Girdi { get; set; } = new();

    public DateOnly Bugun { get; private set; }
    public GunlukFiyat? Mevcut { get; private set; }
    public bool Kilitli { get; private set; }
    public List<GunlukFiyat> Gecmis { get; private set; } = [];
    public HashSet<DateOnly> KilitliGunler { get; private set; } = [];
    /// <summary>Teslimatı olup fiyatı girilmemiş günler (ödeme listesine alınamazlar).</summary>
    public List<DateOnly> FiyatsizGunler { get; private set; } = [];

    public async Task OnGetAsync()
    {
        await HazirlaAsync();
        if (Mevcut is { } f)
            Girdi = new() { HamTlKg = f.HamTlKg, KuruATlKg = f.KuruATlKg, KuruBTlKg = f.KuruBTlKg, KuruCTlKg = f.KuruCTlKg };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!User.YoneticiMi())
            return Forbid();
        await HazirlaAsync();

        var simdi = saat.GetLocalNow().DateTime;
        var bilgi = new FiyatBilgisi(Girdi.HamTlKg, Girdi.KuruATlKg, Girdi.KuruBTlKg, Girdi.KuruCTlKg);
        var gun = Tarih ?? Bugun;
        IReadOnlyList<SiirtFistik.Cekirdek.Ortak.Hata> hatalar;
        if (Mevcut is { } f)
        {
            db.Attach(f);
            hatalar = f.Guncelle(bilgi, Kilitli, simdi, User.KullaniciAdi());
        }
        else
        {
            var s = GunlukFiyat.Olustur(gun, bilgi, simdi, User.KullaniciAdi());
            hatalar = s.Hatalar;
            if (s.BasariliMi)
                db.GunlukFiyatlar.Add(s.Deger!);
        }

        if (hatalar.Count > 0)
        {
            ModelState.HatalariEkle(hatalar.Where(h => h.Alan != "Tarih"), nameof(Girdi));
            foreach (var h in hatalar.Where(h => h.Alan == "Tarih"))
                ModelState.AddModelError(nameof(Tarih), h.Mesaj);
            return Page();
        }

        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"{Bicim.Tarih(gun)} fiyatı kaydedildi.";
        return RedirectToPage(new { tarih = gun.ToString("yyyy-MM-dd") });
    }

    private async Task HazirlaAsync()
    {
        Bugun = DateOnly.FromDateTime(saat.GetLocalNow().DateTime);
        var gun = Tarih ??= Bugun;
        Mevcut = await db.GunlukFiyatlar.AsNoTracking().SingleOrDefaultAsync(f => f.Tarih == gun);
        Gecmis = await db.GunlukFiyatlar.AsNoTracking().OrderByDescending(f => f.Tarih).Take(60).ToListAsync();

        var son60 = Bugun.AddDays(-60).ToDateTime(TimeOnly.MinValue);
        var teslimatGunleri = await db.Teslimatlar.AsNoTracking()
            .Where(t => t.TartimZamani >= son60 && t.Durum != TeslimatDurumu.Iptal)
            .Select(t => new { t.TartimZamani, t.Durum }).ToListAsync();
        KilitliGunler = teslimatGunleri.Where(t => t.Durum is TeslimatDurumu.OdemeListesinde or TeslimatDurumu.Odendi)
            .Select(t => DateOnly.FromDateTime(t.TartimZamani)).ToHashSet();
        var fiyatli = (await db.GunlukFiyatlar.AsNoTracking().Select(f => f.Tarih).ToListAsync()).ToHashSet();
        FiyatsizGunler = teslimatGunleri.Select(t => DateOnly.FromDateTime(t.TartimZamani)).Distinct()
            .Where(g => !fiyatli.Contains(g)).OrderByDescending(g => g).ToList();
        Kilitli = KilitliGunler.Contains(gun);
    }

    public class FiyatGirdisi
    {
        [Display(Name = "Ham fıstık (₺/kg)")] public decimal? HamTlKg { get; set; }
        [Display(Name = "Kuru A (₺/kg)")] public decimal? KuruATlKg { get; set; }
        [Display(Name = "Kuru B (₺/kg)")] public decimal? KuruBTlKg { get; set; }
        [Display(Name = "Kuru C (₺/kg)")] public decimal? KuruCTlKg { get; set; }
    }
}
