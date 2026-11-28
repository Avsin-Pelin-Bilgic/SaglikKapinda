using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Data;

namespace SaglikKapinda.Business.Services;

/// <summary>Adrese en yakın, açık ve tüm ilaçları stokta olan eczaneyi bulur.</summary>
public class EczaneSecimServisi
{
    private readonly SaglikKapindaDbContext _db;
    private readonly IMesafeHesaplayici _mesafe;

    public EczaneSecimServisi(SaglikKapindaDbContext db, IMesafeHesaplayici mesafe)
    {
        _db = db;
        _mesafe = mesafe;
    }

    /// <summary>Uygun eczane yoksa null döner.</summary>
    public async Task<EczaneSecimSonucu?> EnYakinUygunEczaneBulAsync(
        double enlem, double boylam, IReadOnlyCollection<SiparisKalemiIstegi> istekler)
    {
        var toplamlar = ToplamAdetler(istekler);
        var ilacIdleri = toplamlar.Keys.ToList();

        var eczaneler = await _db.Eczaneler
            .Where(e => e.Aktif)
            .Include(e => e.Stoklar.Where(s => ilacIdleri.Contains(s.IlacId)))
            .ToListAsync();

        return eczaneler
            .Where(e => toplamlar.All(t => e.Stoklar.Any(s => s.IlacId == t.Key && s.Adet >= t.Value)))
            .Select(e => new EczaneSecimSonucu(e, _mesafe.Km(enlem, boylam, e.Enlem, e.Boylam)))
            .OrderBy(s => s.MesafeKm)
            .FirstOrDefault();
    }

    /// <summary>Aynı ilaç birden fazla satırda gelirse adetleri toplar ve girdiyi doğrular.</summary>
    public static Dictionary<int, int> ToplamAdetler(IReadOnlyCollection<SiparisKalemiIstegi> istekler)
    {
        if (istekler == null || istekler.Count == 0)
            throw new IsKuraliException("Sipariş en az bir ilaç içermelidir.");
        if (istekler.Any(i => i.Adet <= 0))
            throw new IsKuraliException("İlaç adedi en az 1 olmalıdır.");

        return istekler.GroupBy(i => i.IlacId).ToDictionary(g => g.Key, g => g.Sum(i => i.Adet));
    }
}
