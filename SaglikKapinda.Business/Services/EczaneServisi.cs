using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Services;

/// <summary>Yeni eczane kaydı. Eklenen eczane için hemen davet kodu üretilebilir.</summary>
public class EczaneServisi
{
    // Konum girilmezse kullanılan yaklaşık Elazığ merkez koordinatı.
    public const double VarsayilanEnlem = 38.6748;
    public const double VarsayilanBoylam = 39.2226;
    private const int AdUzunlugu = 100;
    private const int AdresUzunlugu = 250;

    private readonly SaglikKapindaDbContext _db;

    public EczaneServisi(SaglikKapindaDbContext db) => _db = db;

    public async Task<Eczane> EkleAsync(string ad, string adres, string? telefon, double? enlem, double? boylam)
    {
        if (string.IsNullOrWhiteSpace(ad)) throw new IsKuraliException("Eczane adı zorunludur.");
        if (string.IsNullOrWhiteSpace(adres)) throw new IsKuraliException("Eczane adresi zorunludur.");

        var temizAd = ad.Trim();
        var temizAdres = adres.Trim();
        if (temizAd.Length > AdUzunlugu) throw new IsKuraliException($"Eczane adı en fazla {AdUzunlugu} karakter olabilir.");
        if (temizAdres.Length > AdresUzunlugu) throw new IsKuraliException($"Adres en fazla {AdresUzunlugu} karakter olabilir.");

        if (enlem.HasValue != boylam.HasValue)
            throw new IsKuraliException("Konum için enlem ve boylam birlikte girilmelidir ya da ikisi de boş bırakılmalıdır.");
        if (enlem.HasValue && (enlem.Value < -90 || enlem.Value > 90 || boylam!.Value < -180 || boylam.Value > 180))
            throw new IsKuraliException("Geçersiz konum koordinatı.");

        var kucukAd = temizAd.ToLower();
        if (await _db.Eczaneler.AnyAsync(e => e.Ad.ToLower() == kucukAd))
            throw new IsKuraliException("Bu adla zaten bir eczane kayıtlı.");

        var eczane = new Eczane
        {
            Ad = temizAd,
            Adres = temizAdres,
            Telefon = string.IsNullOrWhiteSpace(telefon) ? null : telefon.Trim(),
            Enlem = enlem ?? VarsayilanEnlem,
            Boylam = boylam ?? VarsayilanBoylam,
            Aktif = true
        };
        _db.Eczaneler.Add(eczane);
        await _db.SaveChangesAsync();
        return eczane;
    }
}
