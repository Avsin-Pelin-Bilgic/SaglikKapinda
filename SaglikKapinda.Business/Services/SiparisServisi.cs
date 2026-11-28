using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Services;

/// <summary>Sipariş oluşturma akışı: eczane seç → fiyat hesapla → stok düş → kurye ata → kaydet.</summary>
public class SiparisServisi
{
    private readonly SaglikKapindaDbContext _db;
    private readonly EczaneSecimServisi _eczaneSecim;
    private readonly IMesafeHesaplayici _mesafe;
    private readonly IFiyatHesaplayici _fiyat;

    public SiparisServisi(SaglikKapindaDbContext db, EczaneSecimServisi eczaneSecim,
        IMesafeHesaplayici mesafe, IFiyatHesaplayici fiyat)
    {
        _db = db;
        _eczaneSecim = eczaneSecim;
        _mesafe = mesafe;
        _fiyat = fiyat;
    }

    public async Task<Siparis> SiparisOlusturAsync(
        int vatandasId, int adresId, IReadOnlyCollection<SiparisKalemiIstegi> istekler, int? receteId = null)
    {
        var toplamlar = EczaneSecimServisi.ToplamAdetler(istekler);

        var adres = await _db.Adresler.FirstOrDefaultAsync(a => a.Id == adresId && a.VatandasId == vatandasId)
            ?? throw new IsKuraliException("Teslimat adresi bulunamadı.");

        if (receteId.HasValue &&
            !await _db.Receteler.AnyAsync(r => r.Id == receteId && r.VatandasId == vatandasId))
            throw new IsKuraliException("Reçete bulunamadı.");

        var ilaclar = await _db.Ilaclar
            .Where(i => toplamlar.Keys.Contains(i.Id))
            .ToDictionaryAsync(i => i.Id);
        if (ilaclar.Count != toplamlar.Count)
            throw new IsKuraliException("Sepetteki ilaçlardan biri sistemde bulunamadı.");

        // Reçeteli ilaç, reçete olmadan sipariş edilemez
        var recetesizYasak = ilaclar.Values.FirstOrDefault(i => i.ReceteGerektirir && !receteId.HasValue);
        if (recetesizYasak != null)
            throw new IsKuraliException($"{recetesizYasak.Ad} için reçete gereklidir.");

        var secim = await _eczaneSecim.EnYakinUygunEczaneBulAsync(adres.Enlem, adres.Boylam, istekler)
            ?? throw new IsKuraliException("Yakınınızda tüm ilaçları stokta bulunduran açık bir eczane bulunamadı.");

        await using var islem = await _db.Database.BeginTransactionAsync();

        // Stok düşümü (takipli kayıtlar üzerinden)
        var stoklar = await _db.EczaneStoklari
            .Where(s => s.EczaneId == secim.Eczane.Id && toplamlar.Keys.Contains(s.IlacId))
            .ToListAsync();

        var siparis = new Siparis
        {
            SiparisNo = $"TRK-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 10000)}",
            VatandasId = vatandasId,
            EczaneId = secim.Eczane.Id,
            AdresId = adres.Id,
            ReceteId = receteId,
            Durum = SiparisDurumu.Alindi
        };

        foreach (var (ilacId, adet) in toplamlar)
        {
            var stok = stoklar.FirstOrDefault(s => s.IlacId == ilacId);
            if (stok == null || stok.Adet < adet)
                throw new IsKuraliException($"{ilaclar[ilacId].Ad} stoğu yetersiz, lütfen tekrar deneyin.");

            stok.Adet -= adet;

            var ilac = ilaclar[ilacId];
            // SGK payı yalnızca reçeteli siparişte uygulanır
            decimal sgkOrani = receteId.HasValue ? ilac.SgkKarsilamaOrani : 0m;

            siparis.Kalemler.Add(new SiparisKalemi
            {
                IlacId = ilacId,
                Adet = adet,
                BirimFiyat = ilac.ListeFiyati,
                SgkOrani = sgkOrani
            });
            siparis.IlacTutari += ilac.ListeFiyati * adet;
            siparis.SgkIndirimi += _fiyat.SgkIndirimi(ilac.ListeFiyati, adet, sgkOrani);
        }

        siparis.TeslimatUcreti = _fiyat.TeslimatUcreti(secim.MesafeKm);

        // Eczaneye en yakın müsait kuryeyi ata (yoksa sipariş kuryesiz kalır, sonra atanır)
        var musaitKuryeler = await _db.Kuryeler
            .Where(k => k.Aktif && k.Durum == KuryeDurumu.Musait && k.SonEnlem != null && k.SonBoylam != null)
            .ToListAsync();
        var kurye = musaitKuryeler
            .OrderBy(k => _mesafe.Km(secim.Eczane.Enlem, secim.Eczane.Boylam, k.SonEnlem!.Value, k.SonBoylam!.Value))
            .FirstOrDefault();
        if (kurye != null)
        {
            siparis.KuryeId = kurye.Id;
            kurye.Durum = KuryeDurumu.Mesgul;
        }

        _db.Siparisler.Add(siparis);
        await _db.SaveChangesAsync();
        await islem.CommitAsync();
        return siparis;
    }
}
