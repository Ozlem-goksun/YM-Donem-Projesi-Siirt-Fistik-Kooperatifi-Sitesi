using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Teslimatlar;
using SiirtFistik.Cekirdek.Ureticiler;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Ureticiler;

/// <summary>
/// Üretici dökümü ve bakiyesi (KB-B-01…03). Yönetici buradan avans verir (KB-A-02, KB-A-03) ve
/// üreticiyi ortaklığa kabul eder ya da ortaklıktan çıkarır (KB-U-04, KB-U-12); her personel üreticiye giriş kodu verebilir (KB-UG-03).
/// </summary>
public class DetayModel(VeriTabani db, TimeProvider saat, KesintiAyarlari kesinti, IPasswordHasher<Uretici> ozetleyici) : PageModel
{
    public UreticiDokumu Dokum { get; private set; } = null!;
    public Uretici Uretici => Dokum.Uretici;
    public List<Teslimat> Teslimatlar => Dokum.Teslimatlar;
    public GunOzeti Ozet => Dokum.Ozet;
    public UreticiBakiyesi Bakiye => Dokum.Bakiye;
    public List<Avans> Avanslar => Dokum.Avanslar;
    public List<(OdemeSatiri Satir, OdemeListesi Liste)> Odemeler => Dokum.Odemeler;
    public Dictionary<int, decimal> Hakedisler => Dokum.Hakedisler;
    public decimal VerilebilecekAvans { get; private set; }
    public KesintiAyarlari Kesinti => kesinti;
    public DateTime Simdi => saat.GetLocalNow().DateTime;

    /// <summary>Ortaklığa kabulde sistemin önerdiği numara (KB-U-04).</summary>
    public string SiradakiOrtakNo { get; private set; } = "";

    /// <summary>Az önce verilen giriş kodu. Yalnızca bu yanıtta gösterilir, hiçbir yerde saklanmaz (KB-UG-03).</summary>
    public string? YeniGirisKodu { get; private set; }

    [BindProperty, Display(Name = "Avans tutarı (₺)")] public decimal? AvansTutari { get; set; }
    [BindProperty, Display(Name = "Açıklama")] public string? AvansAciklamasi { get; set; }
    [BindProperty, Display(Name = "Yönetim kurulu kabul tarihi")] public DateOnly? KabulTarihi { get; set; }
    [BindProperty, Display(Name = "Ortak no")] public string? KabulOrtakNo { get; set; }
    [BindProperty, Display(Name = "Ortaklığın bittiği tarih")] public DateOnly? BitisTarihi { get; set; }
    [BindProperty, Display(Name = "Neden")] public OrtaklikBitisNedeni? BitisNedeni { get; set; }
    [BindProperty, Display(Name = "Açıklama (yönetim kurulu kararı vb.)")] public string? BitisAciklamasi { get; set; }

    /// <summary>Çıkış formunda hata varsa form açık gelir.</summary>
    public bool CikisFormuAcik { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await HazirlaAsync(id))
            return NotFound();
        KabulTarihi = DateOnly.FromDateTime(Simdi);
        BitisTarihi = DateOnly.FromDateTime(Simdi);
        return Page();
    }

    public async Task<IActionResult> OnPostAvansAsync(int id)
    {
        if (!User.YoneticiMi())
            return Forbid();
        if (!await HazirlaAsync(id))
            return NotFound();

        var s = Avans.Ver(id, AvansTutari, AvansAciklamasi, VerilebilecekAvans, Simdi, User.KullaniciAdi());
        if (!s.BasariliMi)
        {
            foreach (var h in s.Hatalar)
                ModelState.AddModelError(h.Alan switch { "Tutar" => nameof(AvansTutari), "Aciklama" => nameof(AvansAciklamasi), _ => "" }, h.Mesaj);
            return Page();
        }
        db.Avanslar.Add(s.Deger!);
        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"{Bicim.Tl(s.Deger!.Tutar)} avans verildi. Sonraki ödeme listesinde netten düşülecek.";
        return RedirectToPage(new { id });
    }

    /// <summary>
    /// Ortaklığa kabul: yalnızca yönetici. Numarayı sistem önerir; yönetici kâğıttaki eski numarayı girebilir
    /// (KB-U-04, KB-U-12). Kullanılmış numara (ortaklıktan çıkmışlarınki dahil) başkasına verilmez.
    /// </summary>
    public async Task<IActionResult> OnPostOrtaklikAsync(int id)
    {
        if (!User.YoneticiMi())
            return Forbid();
        var u = await db.Ureticiler.FindAsync(id);
        if (u is null)
            return NotFound();

        var kullanilmis = await KullanilmisNumaralarAsync(haric: id);
        var no = string.IsNullOrWhiteSpace(KabulOrtakNo) ? u.EskiOrtakNo ?? OrtakNumarasi.Sonraki(kullanilmis) : KabulOrtakNo;
        var hatalar = u.OrtakligaKabulEt(no, KabulTarihi, Simdi, User.KullaniciAdi(), kullanilmis);
        if (hatalar.Count > 0)
        {
            foreach (var h in hatalar)
                ModelState.AddModelError(h.Alan switch
                {
                    nameof(Uretici.OrtaklikTarihi) => nameof(KabulTarihi),
                    nameof(Uretici.OrtakNo) => nameof(KabulOrtakNo),
                    _ => "",
                }, h.Mesaj);
            await HazirlaAsync(id);
            return Page();
        }
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Aynı anda iki kabul aynı numarayı almaya çalıştıysa tekil dizin engeller (KB-U-05).
            TempData["Hata"] = "Ortak numarası o sırada başka bir üreticiye verildi. Lütfen tekrar deneyin.";
            return RedirectToPage(new { id });
        }
        TempData["Bilgi"] = $"{u.AdSoyad} ortaklığa kabul edildi. Ortak no: {u.OrtakNo}. Üretici girişte bu numarayı kullanır.";
        return RedirectToPage(new { id });
    }

    /// <summary>Ortaklıktan çıkış: yalnızca yönetici (KB-U-12). Üretici kaydı kalır, "ortak değil" olur.</summary>
    public async Task<IActionResult> OnPostCikisAsync(int id)
    {
        if (!User.YoneticiMi())
            return Forbid();
        var u = await db.Ureticiler.FindAsync(id);
        if (u is null)
            return NotFound();

        var eskiNo = u.OrtakNo;
        var hatalar = u.OrtakliktanCikar(BitisTarihi, BitisNedeni, BitisAciklamasi, Simdi, User.KullaniciAdi());
        if (hatalar.Count > 0)
        {
            foreach (var h in hatalar)
                ModelState.AddModelError(h.Alan switch
                {
                    nameof(Uretici.OrtaklikBitisTarihi) => nameof(BitisTarihi),
                    nameof(Uretici.OrtaklikBitisNedeni) => nameof(BitisNedeni),
                    nameof(Uretici.OrtaklikBitisAciklamasi) => nameof(BitisAciklamasi),
                    _ => "",
                }, h.Mesaj);
            CikisFormuAcik = true;
            await HazirlaAsync(id);
            return Page();
        }
        await db.SaveChangesAsync();
        TempData["Bilgi"] = $"{u.AdSoyad} ortaklıktan çıkarıldı ({Bicim.OrtaklikBitisNedeni(BitisNedeni!.Value).ToLowerInvariant()}). {eskiNo} numarası başkasına verilmez.";
        return RedirectToPage(new { id });
    }

    /// <summary>
    /// Bir kerelik giriş kodu verir (KB-UG-03). Varsa üreticinin parolası geçersiz olur ve açık oturumu kapanır.
    /// Kod yalnızca bu yanıtta gösterilir; yenilenen sayfada görünmez.
    /// </summary>
    public async Task<IActionResult> OnPostGirisKoduAsync(int id)
    {
        var u = await db.Ureticiler.FindAsync(id);
        if (u is null)
            return NotFound();

        var kod = UreticiGirisKurallari.KodUret(RandomNumberGenerator.GetInt32);
        u.GirisKoduVer(ozetleyici.HashPassword(u, kod), Simdi, User.KullaniciAdi());
        await db.SaveChangesAsync();

        await HazirlaAsync(id);
        YeniGirisKodu = UreticiGirisKurallari.KoduBicimle(kod);
        Response.Headers.CacheControl = "no-store";
        return Page();
    }

    private async Task<bool> HazirlaAsync(int id)
    {
        var d = await UreticiDokumu.YukleAsync(db, id, kesinti);
        if (d is null)
            return false;
        Dokum = d;
        VerilebilecekAvans = Avans.VerilebilecekAzami(Bakiye.OdenmemisNetDeger, Bakiye.AcikAvans, kesinti.AvansAzamiYuzde);
        if (!Uretici.OrtakMi)
            // Ortaklıktan çıkıp yeniden kabul edilen üreticiye eski numarası önerilir.
            SiradakiOrtakNo = Uretici.EskiOrtakNo ?? OrtakNumarasi.Sonraki(await KullanilmisNumaralarAsync(haric: id));
        return true;
    }

    /// <summary>Verilmiş bütün ortak numaraları: güncel ortaklarınki ve ortaklıktan çıkmışlarınki (KB-U-12).</summary>
    private async Task<List<string?>> KullanilmisNumaralarAsync(int haric)
    {
        var liste = await db.Ureticiler.AsNoTracking()
            .Where(x => x.Id != haric && (x.OrtakNo != null || x.EskiOrtakNo != null))
            .Select(x => new { x.OrtakNo, x.EskiOrtakNo }).ToListAsync();
        return liste.SelectMany(x => new[] { x.OrtakNo, x.EskiOrtakNo }).Where(x => x is not null).ToList();
    }
}
