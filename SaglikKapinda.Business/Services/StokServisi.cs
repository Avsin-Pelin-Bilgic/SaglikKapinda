using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Services;

/// <summary>Bir eczanenin stok işlemleri: ekle / listele / güncelle / sil (CRUD).</summary>
public class StokServisi
{
    private readonly SaglikKapindaDbContext _db;

    public StokServisi(SaglikKapindaDbContext db) => _db = db;

    public async Task<List<StokSatiri>> ListeleAsync(int eczaneId)
    {
        return await _db.EczaneStoklari
            .AsNoTracking()
            .Where(s => s.EczaneId == eczaneId)
            .OrderBy(s => s.Ilac.Ad)
            .Select(s => new StokSatiri
            {
                IlacId = s.IlacId,
                IlacAdi = s.Ilac.Ad,
                Barkod = s.Ilac.Barkod,
                ListeFiyati = s.Ilac.ListeFiyati,
                SgkOrani = s.Ilac.SgkKarsilamaOrani,
                Adet = s.Adet,
                KritikSeviye = s.KritikSeviye
            })
            .ToListAsync();
    }

    /// <summary>İlaç kataloğunda olup bu eczanenin stoğunda henüz bulunmayan ilaçlar.</summary>
    public async Task<List<Ilac>> StogaEklenebilirIlaclarAsync(int eczaneId)
    {
        return await _db.Ilaclar
            .AsNoTracking()
            .Where(i => !_db.EczaneStoklari.Any(s => s.EczaneId == eczaneId && s.IlacId == i.Id))
            .OrderBy(i => i.Ad)
            .ToListAsync();
    }

    public async Task StogaEkleAsync(int eczaneId, int ilacId, int adet, int kritikSeviye)
    {
        Dogrula(adet, kritikSeviye);

        if (await _db.EczaneStoklari.AnyAsync(s => s.EczaneId == eczaneId && s.IlacId == ilacId))
            throw new IsKuraliException("Bu ilaç zaten stokta kayıtlı.");
        if (!await _db.Ilaclar.AnyAsync(i => i.Id == ilacId))
            throw new IsKuraliException("Seçilen ilaç sistemde bulunamadı.");

        _db.EczaneStoklari.Add(new EczaneStok
        {
            EczaneId = eczaneId,
            IlacId = ilacId,
            Adet = adet,
            KritikSeviye = kritikSeviye
        });
        await _db.SaveChangesAsync();
    }

    public async Task StokGuncelleAsync(int eczaneId, int ilacId, int adet, int kritikSeviye)
    {
        Dogrula(adet, kritikSeviye);

        var stok = await _db.EczaneStoklari.FindAsync(eczaneId, ilacId)
            ?? throw new IsKuraliException("Stok kaydı bulunamadı.");
        stok.Adet = adet;
        stok.KritikSeviye = kritikSeviye;
        await _db.SaveChangesAsync();
    }

    public async Task StokSilAsync(int eczaneId, int ilacId)
    {
        var stok = await _db.EczaneStoklari.FindAsync(eczaneId, ilacId)
            ?? throw new IsKuraliException("Stok kaydı bulunamadı.");
        _db.EczaneStoklari.Remove(stok);
        await _db.SaveChangesAsync();
    }

    private static void Dogrula(int adet, int kritikSeviye)
    {
        if (adet < 0) throw new IsKuraliException("Stok adedi negatif olamaz.");
        if (kritikSeviye < 0) throw new IsKuraliException("Kritik seviye negatif olamaz.");
    }
}
