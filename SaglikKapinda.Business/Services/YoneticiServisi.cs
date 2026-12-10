using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Services;

/// <summary>Yönetici paneli: sistem geneli özet, eczane listesi, kullanıcı yönetimi.</summary>
public class YoneticiServisi
{
    private readonly SaglikKapindaDbContext _db;

    public YoneticiServisi(SaglikKapindaDbContext db) => _db = db;

    public async Task<YoneticiOzeti> OzetAsync()
    {
        var gunBaslangic = DateTime.Today.ToUniversalTime();

        var bugun = await _db.Siparisler.AsNoTracking()
            .Where(s => s.OlusturmaZamani >= gunBaslangic)
            .Select(s => new { s.Durum, s.IlacTutari, s.SgkIndirimi, s.TeslimatUcreti })
            .ToListAsync();

        var durumSayilari = await _db.Siparisler.AsNoTracking()
            .GroupBy(s => s.Durum)
            .Select(g => new { Durum = g.Key, Sayi = g.Count() })
            .ToListAsync();

        int Say(SiparisDurumu d) => durumSayilari.FirstOrDefault(x => x.Durum == d)?.Sayi ?? 0;

        var iptalOlmayan = bugun.Where(s => s.Durum != SiparisDurumu.Iptal).ToList();

        return new YoneticiOzeti
        {
            VatandasSayisi = await _db.Vatandaslar.CountAsync(),
            KuryeSayisi = await _db.Kuryeler.CountAsync(),
            EczaneSayisi = await _db.Eczaneler.CountAsync(),
            AktifEczaneSayisi = await _db.Eczaneler.CountAsync(e => e.Aktif),
            BugunSiparis = iptalOlmayan.Count,
            BugunCiro = iptalOlmayan.Sum(s => s.IlacTutari - s.SgkIndirimi + s.TeslimatUcreti),
            BekleyenSiparis = Say(SiparisDurumu.Alindi) + Say(SiparisDurumu.Hazirlaniyor) + Say(SiparisDurumu.Yolda),
            TeslimEdilen = Say(SiparisDurumu.TeslimEdildi),
            Iptal = Say(SiparisDurumu.Iptal)
        };
    }

    public async Task<List<EczaneOzetSatiri>> EczanelerAsync()
    {
        return await _db.Eczaneler.AsNoTracking()
            .OrderBy(e => e.Ad)
            .Select(e => new EczaneOzetSatiri
            {
                Id = e.Id,
                Ad = e.Ad,
                Adres = e.Adres,
                Aktif = e.Aktif,
                SiparisSayisi = e.Siparisler.Count(),
                StokCesidi = e.Stoklar.Count(),
                KritikStok = e.Stoklar.Count(s => s.Adet <= s.KritikSeviye)
            })
            .ToListAsync();
    }

    public async Task<List<KullaniciSatiri>> KullanicilarAsync()
    {
        var ham = await _db.Kullanicilar.AsNoTracking()
            .OrderBy(k => k.Eposta)
            .Select(k => new
            {
                k.Id,
                k.Ad,
                k.Soyad,
                k.Eposta,
                k.Aktif,
                Tur = EF.Property<string>(k, "kullanici_turu")
            })
            .ToListAsync();

        return ham.Select(k => new KullaniciSatiri
        {
            Id = k.Id,
            TamAd = $"{k.Ad} {k.Soyad}",
            Eposta = k.Eposta,
            Rol = RolMetni(k.Tur),
            Aktif = k.Aktif
        }).ToList();
    }

    public async Task AktifDegistirAsync(int kullaniciId, int islemYapanId)
    {
        if (kullaniciId == islemYapanId)
            throw new IsKuraliException("Kendi hesabınızı pasife alamazsınız.");

        var kullanici = await _db.Kullanicilar.FindAsync(kullaniciId)
            ?? throw new IsKuraliException("Kullanıcı bulunamadı.");

        kullanici.Aktif = !kullanici.Aktif;
        await _db.SaveChangesAsync();
    }

    private static string RolMetni(string tur) => tur switch
    {
        "Vatandas" => "Vatandaş",
        "Eczaci" => "Eczacı",
        "Kurye" => "Kurye",
        "Yonetici" => "Yönetici",
        _ => tur
    };
}
