using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;
using System.Security.Cryptography;
using System.Text;

namespace SaglikKapinda.Business.Services;

/// <summary>Yönetici ekranında listelenecek davet kodu satırı.</summary>
public class DavetSatiri
{
    public string Kod { get; set; } = "";
    public string Rol { get; set; } = "";
    public string Eczane { get; set; } = "";
    public string Durum { get; set; } = "";
    public DateTime OlusturmaZamani { get; set; }
}

/// <summary>Yönetici için tek kullanımlık davet kodu üretir, listeler ve kayıt sırasında doğrular.</summary>
public class DavetServisi
{
    // Karıştırılabilecek karakterler (0/O, 1/I) çıkarıldı: kodu okuyup yazan kişi yanlış yazmasın.
    private const string Karakterler = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private readonly SaglikKapindaDbContext _db;

    public DavetServisi(SaglikKapindaDbContext db) => _db = db;

    public async Task<DavetKodu> KodUretAsync(Rol rol, int? eczaneId, int yoneticiId)
    {
        if (rol != Rol.Eczaci && rol != Rol.Kurye)
            throw new IsKuraliException("Davet kodu yalnızca eczacı ve kurye için üretilebilir.");

        if (rol == Rol.Eczaci)
        {
            if (eczaneId == null || !await _db.Eczaneler.AnyAsync(e => e.Id == eczaneId.Value))
                throw new IsKuraliException("Eczacı kodu için geçerli bir eczane seçin.");
        }

        string kod;
        do
        {
            kod = (rol == Rol.Eczaci ? "ECZ" : "KUR") + "-" + RastgeleKod(6);
        }
        while (await _db.DavetKodlari.AnyAsync(d => d.Kod == kod));

        var davet = new DavetKodu
        {
            Kod = kod,
            Rol = rol,
            EczaneId = rol == Rol.Eczaci ? eczaneId : null,
            OlusturanYoneticiId = yoneticiId
        };
        _db.DavetKodlari.Add(davet);
        await _db.SaveChangesAsync();
        return davet;
    }

    /// <summary>Tüm davet kodlarını, en yenisi üstte olacak şekilde listeler.</summary>
    public async Task<List<DavetSatiri>> ListeleAsync()
    {
        var ham = await _db.DavetKodlari.AsNoTracking()
            .OrderByDescending(d => d.OlusturmaZamani)
            .Select(d => new
            {
                d.Kod,
                d.Rol,
                EczaneAdi = d.Eczane != null ? d.Eczane.Ad : null,
                d.Kullanildi,
                d.OlusturmaZamani
            })
            .ToListAsync();

        return ham.Select(d => new DavetSatiri
        {
            Kod = d.Kod,
            Rol = d.Rol == Rol.Eczaci ? "Eczacı" : "Kurye",
            Eczane = d.EczaneAdi ?? "-",
            Durum = d.Kullanildi ? "Kullanıldı" : "Bekliyor",
            OlusturmaZamani = d.OlusturmaZamani.ToLocalTime()
        }).ToList();
    }

    /// <summary>Kod boşsa null döner (vatandaş kaydı). Kod varsa geçerliliğini kontrol eder.</summary>
    public async Task<DavetKodu?> DogrulaAsync(string? kod)
    {
        if (string.IsNullOrWhiteSpace(kod)) return null;

        var temiz = kod.Trim().ToUpperInvariant();
        var davet = await _db.DavetKodlari.FirstOrDefaultAsync(d => d.Kod == temiz);
        if (davet == null || davet.Kullanildi)
            throw new IsKuraliException("Davet kodu geçersiz veya daha önce kullanılmış.");
        return davet;
    }

    private static string RastgeleKod(int uzunluk)
    {
        var sb = new StringBuilder(uzunluk);
        for (int i = 0; i < uzunluk; i++)
            sb.Append(Karakterler[RandomNumberGenerator.GetInt32(Karakterler.Length)]);
        return sb.ToString();
    }
}
