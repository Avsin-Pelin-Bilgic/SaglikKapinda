using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Services;

/// <summary>Vatandaş panelinin okuma işlemleri: ilaç kataloğu, adresler, reçete, geçmiş siparişler.</summary>
public class VatandasServisi
{
    private readonly SaglikKapindaDbContext _db;

    public VatandasServisi(SaglikKapindaDbContext db) => _db = db;

    public async Task<List<KatalogSatiri>> KatalogAsync()
    {
        return await _db.Ilaclar
            .AsNoTracking()
            .OrderBy(i => i.Ad)
            .Select(i => new KatalogSatiri
            {
                IlacId = i.Id,
                Ad = i.Ad,
                Fiyat = i.ListeFiyati,
                SgkOrani = i.SgkKarsilamaOrani,
                ReceteGerekir = i.ReceteGerektirir
            })
            .ToListAsync();
    }

    public async Task<List<Adres>> AdresleriAsync(int vatandasId)
    {
        return await _db.Adresler
            .AsNoTracking()
            .Where(a => a.VatandasId == vatandasId)
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<ReceteOzeti> ReceteGetirAsync(int vatandasId, string receteNo)
    {
        if (string.IsNullOrWhiteSpace(receteNo))
            throw new IsKuraliException("Reçete numarasını giriniz.");

        var no = receteNo.Trim();
        var recete = await _db.Receteler
            .AsNoTracking()
            .Where(r => r.ReceteNo == no && r.VatandasId == vatandasId)
            .Select(r => new ReceteOzeti
            {
                ReceteId = r.Id,
                ReceteNo = r.ReceteNo,
                Kalemler = r.Ilaclar.Select(k => new ReceteKalemi
                {
                    IlacId = k.IlacId,
                    IlacAdi = k.Ilac.Ad,
                    BirimFiyat = k.Ilac.ListeFiyati,
                    Adet = k.Adet
                }).ToList()
            })
            .FirstOrDefaultAsync();

        return recete ?? throw new IsKuraliException("Bu numaraya ait bir reçeteniz bulunamadı.");
    }

    public async Task<List<SiparisOzeti>> SiparislerimAsync(int vatandasId)
    {
        var ham = await _db.Siparisler
            .AsNoTracking()
            .Where(s => s.VatandasId == vatandasId)
            .OrderByDescending(s => s.OlusturmaZamani)
            .Select(s => new
            {
                s.SiparisNo,
                s.OlusturmaZamani,
                EczaneAdi = s.Eczane.Ad,
                s.Durum,
                s.IlacTutari,
                s.SgkIndirimi,
                s.TeslimatUcreti
            })
            .ToListAsync();

        return ham.Select(s => new SiparisOzeti
        {
            SiparisNo = s.SiparisNo,
            Tarih = s.OlusturmaZamani.ToLocalTime(),
            Eczane = s.EczaneAdi,
            Durum = DurumMetni(s.Durum),
            Tutar = s.IlacTutari - s.SgkIndirimi + s.TeslimatUcreti
        }).ToList();
    }

    public static string DurumMetni(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Alindi => "Sipariş Alındı",
        SiparisDurumu.Hazirlaniyor => "Hazırlanıyor",
        SiparisDurumu.Yolda => "Yolda",
        SiparisDurumu.TeslimEdildi => "Teslim Edildi",
        SiparisDurumu.Iptal => "İptal Edildi",
        _ => durum.ToString()
    };
}
