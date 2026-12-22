using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Ureticiler;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Ureticiler;

public class IndexModel(VeriTabani db, TimeProvider saat) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Ara { get; set; }

    /// <summary>"ortak", "ortakdisi", "eskiortak" veya boş (hepsi).</summary>
    [BindProperty(SupportsGet = true)] public string? Tur { get; set; }

    /// <summary>Üretici hesabı (KB-UG): "yok", "kod", "acik", "kilitli" veya boş (hepsi).</summary>
    [BindProperty(SupportsGet = true)] public string? Hesap { get; set; }

    public List<Uretici> Liste { get; private set; } = [];
    public DateTime Simdi { get; private set; }

    public async Task OnGetAsync()
    {
        Simdi = saat.GetLocalNow().DateTime;
        var sorgu = db.Ureticiler.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Ara))
        {
            var a = Ara.Trim();
            // Ortak no sistemce dört haneli verilir (0001); "1" yazılınca da bulunur. Eski ortak numarası da aranır (KB-U-12).
            var no = OrtakNumarasi.Duzenle(a);
            sorgu = sorgu.Where(u => u.AdSoyad.Contains(a) || u.TcKimlikNo.StartsWith(a)
                                     || u.OrtakNo == a || u.OrtakNo == no || u.EskiOrtakNo == a || u.EskiOrtakNo == no);
        }
        sorgu = Tur switch
        {
            "ortak" => sorgu.Where(u => u.OrtakMi),
            "ortakdisi" => sorgu.Where(u => !u.OrtakMi),
            "eskiortak" => sorgu.Where(u => !u.OrtakMi && u.EskiOrtakNo != null),
            _ => sorgu,
        };
        var liste = await sorgu.OrderBy(u => u.AdSoyad).Take(500).ToListAsync();

        // Hesap durumu zamana bağlı (kodun süresi, kilit); çekirdekteki kuralla bellekte süzülür.
        var simdi = Simdi;
        Liste = Hesap switch
        {
            "yok" => liste.Where(u => u.HesapDurumu(simdi) == UreticiHesapDurumu.Yok).ToList(),
            "kod" => liste.Where(u => u.HesapDurumu(simdi) is UreticiHesapDurumu.KodVerildi or UreticiHesapDurumu.KodSuresiDoldu).ToList(),
            "acik" => liste.Where(u => u.HesapDurumu(simdi) == UreticiHesapDurumu.Etkin).ToList(),
            "kilitli" => liste.Where(u => u.KilitliMi(simdi)).ToList(),
            _ => liste,
        };
    }
}
