using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Services;

/// <summary>
/// Sipariş yaşam döngüsü: Sipariş Alındı → Hazırlanıyor → Yolda → Teslim Edildi (ya da İptal).
/// Eczane ve kurye panelleri bu servisi kullanır.
/// </summary>
public class SiparisYonetimServisi
{
    private readonly SaglikKapindaDbContext _db;
    private readonly IMesafeHesaplayici _mesafe;

    public SiparisYonetimServisi(SaglikKapindaDbContext db, IMesafeHesaplayici mesafe)
    {
        _db = db;
        _mesafe = mesafe;
    }

    // ------------------------------------------------------------ ECZANE
    public async Task<List<EczaneSiparisSatiri>> EczaneSiparisleriAsync(int eczaneId)
    {
        var ham = await _db.Siparisler
            .AsNoTracking()
            .Where(s => s.EczaneId == eczaneId)
            .OrderByDescending(s => s.OlusturmaZamani)
            .Take(200)
            .Select(s => new
            {
                s.Id,
                s.SiparisNo,
                s.OlusturmaZamani,
                s.Durum,
                Hasta = s.Vatandas.Ad + " " + s.Vatandas.Soyad,
                Kalemler = s.Kalemler.Select(k => new { k.Ilac.Ad, k.Adet }).ToList(),
                s.IlacTutari,
                s.SgkIndirimi,
                s.TeslimatUcreti,
                KuryeAdi = s.Kurye == null ? null : s.Kurye.Ad + " " + s.Kurye.Soyad
            })
            .ToListAsync();

        return ham
            .Select(s => new EczaneSiparisSatiri
            {
                SiparisId = s.Id,
                SiparisNo = s.SiparisNo,
                Zaman = s.OlusturmaZamani.ToLocalTime(),
                Hasta = s.Hasta,
                Ilaclar = string.Join(", ", s.Kalemler.Select(k => $"{k.Ad} x{k.Adet}")),
                Tutar = s.IlacTutari - s.SgkIndirimi + s.TeslimatUcreti,
                Kurye = s.KuryeAdi ?? "—",
                Durum = VatandasServisi.DurumMetni(s.Durum),
                DurumKodu = s.Durum
            })
            .OrderBy(s => s.DurumKodu is SiparisDurumu.TeslimEdildi or SiparisDurumu.Iptal ? 1 : 0)
            .ThenByDescending(s => s.Zaman)
            .ToList();
    }

    public async Task HazirlamayaBaslaAsync(int eczaneId, int siparisId)
    {
        var siparis = await EczaneSiparisiGetirAsync(eczaneId, siparisId);
        if (siparis.Durum != SiparisDurumu.Alindi)
            throw new IsKuraliException("Bu sipariş zaten işleme alınmış.");

        siparis.Durum = SiparisDurumu.Hazirlaniyor;
        await _db.SaveChangesAsync();
    }

    public async Task KuryeyeVerAsync(int eczaneId, int siparisId)
    {
        var siparis = await EczaneSiparisiGetirAsync(eczaneId, siparisId);
        if (siparis.Durum != SiparisDurumu.Hazirlaniyor)
            throw new IsKuraliException("Önce siparişi hazırlamaya başlamalısınız.");

        // Sipariş verilirken müsait kurye yoksa, şimdi eczaneye en yakın müsait kuryeyi ata
        if (siparis.KuryeId == null)
        {
            var eczane = await _db.Eczaneler.FindAsync(eczaneId)
                ?? throw new IsKuraliException("Eczane bulunamadı.");
            var kuryeler = await _db.Kuryeler
                .Where(k => k.Aktif && k.Durum == KuryeDurumu.Musait && k.SonEnlem != null && k.SonBoylam != null)
                .ToListAsync();
            var kurye = kuryeler
                .OrderBy(k => _mesafe.Km(eczane.Enlem, eczane.Boylam, k.SonEnlem!.Value, k.SonBoylam!.Value))
                .FirstOrDefault()
                ?? throw new IsKuraliException("Şu an müsait kurye yok. Biraz sonra tekrar deneyin.");

            siparis.KuryeId = kurye.Id;
            kurye.Durum = KuryeDurumu.Mesgul;
        }

        siparis.Durum = SiparisDurumu.Yolda;
        await _db.SaveChangesAsync();
    }

    public async Task IptalEtAsync(int eczaneId, int siparisId)
    {
        var siparis = await _db.Siparisler
            .Include(s => s.Kalemler)
            .FirstOrDefaultAsync(s => s.Id == siparisId && s.EczaneId == eczaneId)
            ?? throw new IsKuraliException("Sipariş bulunamadı.");

        if (siparis.Durum is not (SiparisDurumu.Alindi or SiparisDurumu.Hazirlaniyor))
            throw new IsKuraliException("Yola çıkmış ya da tamamlanmış sipariş iptal edilemez.");

        // İlaçları stoğa geri ekle
        var ilacIdleri = siparis.Kalemler.Select(k => k.IlacId).ToList();
        var stoklar = await _db.EczaneStoklari
            .Where(s => s.EczaneId == eczaneId && ilacIdleri.Contains(s.IlacId))
            .ToListAsync();
        foreach (var kalem in siparis.Kalemler)
        {
            var stok = stoklar.FirstOrDefault(s => s.IlacId == kalem.IlacId);
            if (stok != null)
                stok.Adet += kalem.Adet;
            else
                _db.EczaneStoklari.Add(new EczaneStok { EczaneId = eczaneId, IlacId = kalem.IlacId, Adet = kalem.Adet });
        }

        // Atanmış kurye varsa serbest bırak
        if (siparis.KuryeId.HasValue)
        {
            var kurye = await _db.Kuryeler.FindAsync(siparis.KuryeId.Value);
            if (kurye is { Durum: KuryeDurumu.Mesgul })
                kurye.Durum = KuryeDurumu.Musait;
        }

        siparis.Durum = SiparisDurumu.Iptal;
        await _db.SaveChangesAsync();
    }

    private async Task<Siparis> EczaneSiparisiGetirAsync(int eczaneId, int siparisId)
    {
        return await _db.Siparisler.FirstOrDefaultAsync(s => s.Id == siparisId && s.EczaneId == eczaneId)
            ?? throw new IsKuraliException("Sipariş bulunamadı.");
    }

    // ------------------------------------------------------------ KURYE
    public async Task<List<KuryeTeslimatSatiri>> KuryeTeslimatlariAsync(int kuryeId)
    {
        var ham = await _db.Siparisler
            .AsNoTracking()
            .Where(s => s.KuryeId == kuryeId)
            .OrderByDescending(s => s.OlusturmaZamani)
            .Take(100)
            .Select(s => new
            {
                s.Id,
                s.SiparisNo,
                s.OlusturmaZamani,
                s.Durum,
                EczaneAdi = s.Eczane.Ad,
                Hasta = s.Vatandas.Ad + " " + s.Vatandas.Soyad,
                Adres = s.Adres.AcikAdres
            })
            .ToListAsync();

        return ham
            .Select(s => new KuryeTeslimatSatiri
            {
                SiparisId = s.Id,
                SiparisNo = s.SiparisNo,
                Zaman = s.OlusturmaZamani.ToLocalTime(),
                Eczane = s.EczaneAdi,
                Hasta = s.Hasta,
                Adres = s.Adres,
                Durum = VatandasServisi.DurumMetni(s.Durum),
                DurumKodu = s.Durum
            })
            .OrderBy(s => s.DurumKodu is SiparisDurumu.TeslimEdildi or SiparisDurumu.Iptal ? 1 : 0)
            .ThenByDescending(s => s.Zaman)
            .ToList();
    }

    public async Task TeslimEtAsync(int kuryeId, int siparisId)
    {
        var siparis = await _db.Siparisler.FirstOrDefaultAsync(s => s.Id == siparisId && s.KuryeId == kuryeId)
            ?? throw new IsKuraliException("Teslimat bulunamadı.");

        if (siparis.Durum != SiparisDurumu.Yolda)
            throw new IsKuraliException("Bu sipariş henüz eczaneden yola çıkmadı.");

        siparis.Durum = SiparisDurumu.TeslimEdildi;
        siparis.TeslimZamani = DateTime.UtcNow;

        var kurye = await _db.Kuryeler.FindAsync(kuryeId);
        if (kurye != null) kurye.Durum = KuryeDurumu.Musait;

        await _db.SaveChangesAsync();
    }
}
