using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SiirtFistik.Cekirdek.Odemeler;
using SiirtFistik.Cekirdek.Raporlar;
using SiirtFistik.Web.Veri;

namespace SiirtFistik.Web.Pages.Panel.Raporlar;

/// <summary>Dönem raporu (KB-R-01, KB-R-02) ve borsa tescil listesi (KB-R-03).</summary>
public class IndexModel(VeriTabani db, TimeProvider saat, KesintiAyarlari kesinti) : PageModel
{
    [BindProperty(SupportsGet = true)] public DateOnly? Baslangic { get; set; }
    [BindProperty(SupportsGet = true)] public DateOnly? Bitis { get; set; }

    public DonemRaporu? Rapor { get; private set; }
    public IReadOnlyList<AlimDilimi> Alim { get; private set; } = [];
    public IReadOnlyList<BorsaTescilSatiri> Tescil { get; private set; } = [];
    public string? Hata { get; private set; }

    public async Task OnGetAsync()
    {
        await HazirlaAsync();
    }

    public async Task<IActionResult> OnGetBorsaCsvAsync()
    {
        await HazirlaAsync();
        if (Rapor is null)
            return BadRequest();
        var ic = CultureInfo.InvariantCulture;
        var sb = new StringBuilder("Tarih;FisNo;TCKimlikNo;AdSoyad;Urun;Sinif;Kg;BirimFiyat;Tutar;TescilUcreti\r\n");
        foreach (var s in Tescil)
            sb.Append(string.Join(';', s.TartimZamani.ToString("dd.MM.yyyy", ic), s.FisNo, s.TcKimlikNo, s.AdSoyad.Replace(';', ' '),
                Bicim.TurKisa(s.Tur), s.Sinif?.ToString() ?? "", s.Kg.ToString("0.00", ic), s.BirimFiyat.ToString("0.00", ic),
                s.Tutar.ToString("0.00", ic), s.TescilUcreti.ToString("0.00", ic))).Append("\r\n");
        var icerik = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(icerik, "text/csv; charset=utf-8", $"borsa-tescil-{Baslangic:yyyyMMdd}-{Bitis:yyyyMMdd}.csv");
    }

    private async Task HazirlaAsync()
    {
        var bugun = DateOnly.FromDateTime(saat.GetLocalNow().DateTime);
        Baslangic ??= new DateOnly(bugun.Year, bugun.Month, 1);
        Bitis ??= bugun;
        if (Bitis < Baslangic)
        {
            Hata = "Bitiş tarihi başlangıçtan önce olamaz.";
            return;
        }

        var bas = Baslangic.Value.ToDateTime(TimeOnly.MinValue);
        var son = Bitis.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var teslimatlar = await db.Teslimatlar.AsNoTracking().Include(t => t.Uretici)
            .Where(t => t.TartimZamani >= bas && t.TartimZamani < son).ToListAsync();
        var listeler = await db.OdemeListeleri.AsNoTracking().Include(l => l.Satirlar)
            .Where(l => l.KararZamani >= bas && l.KararZamani < son).ToListAsync();

        Rapor = DonemRaporu.Hesapla(Baslangic.Value, Bitis.Value, teslimatlar, listeler);
        Alim = AlimSerisi.Hesapla(Baslangic.Value, Bitis.Value, teslimatlar);
        Tescil = BorsaTescilListesi.Hazirla(Baslangic.Value, Bitis.Value, teslimatlar, await db.FiyatBulucuAsync(), kesinti);
    }
}
