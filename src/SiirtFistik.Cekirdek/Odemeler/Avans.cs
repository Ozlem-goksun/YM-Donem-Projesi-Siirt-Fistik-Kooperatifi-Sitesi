using SiirtFistik.Cekirdek.Ortak;

namespace SiirtFistik.Cekirdek.Odemeler;

public enum AvansDurumu
{
    /// <summary>Verildi, henüz hiçbir ödemeden düşülmedi.</summary>
    Acik = 1,
    /// <summary>Hazırlanmış (onay bekleyen) bir ödeme listesinde düşüldü.</summary>
    Mahsupta = 2,
    /// <summary>Düşüldüğü ödeme listesi onaylandı.</summary>
    Kapandi = 3,
}

/// <summary>
/// Üreticiye ödeme listesinden önce verilen avans (KK-036). Yalnızca yönetici verir.
/// Teslim edilmiş ve ödenmemiş ürünün net değerinin belli bir yüzdesini (ayarda %50) aşamaz;
/// böylece "üreticiye yapılan toplam ödeme, teslim ettiği ürünün değerini aşamaz" değişmezi bozulmaz.
/// </summary>
public class Avans
{
    public const int AciklamaAzamiUzunluk = 200;

    private Avans() { } // EF Core için

    public int Id { get; private set; }
    public int UreticiId { get; private set; }
    public decimal Tutar { get; private set; }
    public DateTime Zaman { get; private set; }
    public string Veren { get; private set; } = "";
    public string? Aciklama { get; private set; }
    public AvansDurumu Durum { get; private set; }

    public int? OdemeListesiId { get; private set; }
    public OdemeListesi? OdemeListesi { get; private set; }

    /// <summary>Verilebilecek en yüksek avans: net değerin oranı (aşağı yuvarlı) eksi açıktaki avanslar.</summary>
    public static decimal VerilebilecekAzami(decimal odenmemisNetDeger, decimal acikAvanslar, decimal oranYuzde) =>
        Math.Max(0m, Para.AsagiYuvarla(odenmemisNetDeger * oranYuzde / 100m) - acikAvanslar);

    /// <summary>
    /// Kalitesi belirlenmiş bir teslimat iptal edilirse üreticinin ödenmemiş net değeri düşer.
    /// Açık avans bu kalan değeri aşacaksa iptal yapılamaz; yoksa avans, teslim edilen ürünün değerini aşardı (KB-T-20).
    /// </summary>
    public static Hata? TeslimatIptaliEngeli(decimal iptalSonrasiOdenmemisNetDeger, decimal acikAvans) =>
        acikAvans > iptalSonrasiOdenmemisNetDeger
            ? new("", $"Üreticinin {acikAvans:N2} TL açık avansı var; bu teslimat iptal edilirse avans, kalan ürün değerini ({iptalSonrasiOdenmemisNetDeger:N2} TL) aşar. Önce avansın mahsup edilmesi gerekir.")
            : null;

    public static Sonuc<Avans> Ver(int ureticiId, decimal? tutar, string? aciklama, decimal verilebilecekAzami, DateTime simdi, string veren)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(veren);
        var hatalar = new List<Hata>();
        if (tutar is null)
            hatalar.Add(new("Tutar", "Avans tutarı girilmelidir."));
        else if (tutar <= 0)
            hatalar.Add(new("Tutar", "Avans tutarı sıfırdan büyük olmalıdır."));
        else if (Kilogram.AnlamliOndalikBasamak(tutar.Value) > 2)
            hatalar.Add(new("Tutar", "Avans tutarı en fazla 2 ondalık basamak (kuruş) içerebilir."));
        else if (tutar > verilebilecekAzami)
            hatalar.Add(new("Tutar", verilebilecekAzami == 0
                ? "Bu üreticiye şu an avans verilemez: ödenmemiş, fiyatı belli teslimatı yok ya da avans sınırı doldu."
                : $"Avans en çok {verilebilecekAzami:N2} TL olabilir (ödenmemiş ürün değerinin sınırı)."));

        var not = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim();
        if (not is { Length: > AciklamaAzamiUzunluk })
            hatalar.Add(new("Aciklama", $"Açıklama en fazla {AciklamaAzamiUzunluk} karakter olabilir."));

        if (hatalar.Count > 0)
            return Sonuc<Avans>.Basarisiz(hatalar);

        return Sonuc<Avans>.Basarili(new Avans
        {
            UreticiId = ureticiId, Tutar = tutar!.Value, Aciklama = not,
            Zaman = simdi, Veren = veren, Durum = AvansDurumu.Acik,
        });
    }

    internal void MahsupEt(OdemeListesi liste)
    {
        if (Durum != AvansDurumu.Acik)
            throw new InvalidOperationException("Yalnızca açık avans mahsup edilir.");
        OdemeListesi = liste;
        Durum = AvansDurumu.Mahsupta;
    }

    internal void MahsubuGeriAl()
    {
        if (Durum != AvansDurumu.Mahsupta)
            throw new InvalidOperationException("Avans mahsupta değil.");
        OdemeListesi = null;
        OdemeListesiId = null;
        Durum = AvansDurumu.Acik;
    }

    internal void Kapat()
    {
        if (Durum != AvansDurumu.Mahsupta)
            throw new InvalidOperationException("Avans mahsupta değil.");
        Durum = AvansDurumu.Kapandi;
    }
}
