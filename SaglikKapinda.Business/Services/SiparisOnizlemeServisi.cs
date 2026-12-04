using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Data;

namespace SaglikKapinda.Business.Services;

/// <summary>Sepet değiştikçe en yakın eczane ve tutarı hesaplar; veritabanına YAZMAZ.</summary>
public class SiparisOnizlemeServisi
{
    private readonly SaglikKapindaDbContext _db;
    private readonly EczaneSecimServisi _eczaneSecim;
    private readonly IMesafeHesaplayici _mesafe;
    private readonly IFiyatHesaplayici _fiyat;

    public SiparisOnizlemeServisi(SaglikKapindaDbContext db, EczaneSecimServisi eczaneSecim,
        IMesafeHesaplayici mesafe, IFiyatHesaplayici fiyat)
    {
        _db = db;
        _eczaneSecim = eczaneSecim;
        _mesafe = mesafe;
        _fiyat = fiyat;
    }

    public async Task<SiparisOnizleme> HesaplaAsync(
        int adresId, IReadOnlyCollection<SiparisKalemiIstegi> istekler, bool receteli)
    {
        var sonuc = new SiparisOnizleme();

        Dictionary<int, int> toplamlar;
        try
        {
            toplamlar = EczaneSecimServisi.ToplamAdetler(istekler);
        }
        catch (IsKuraliException ex)
        {
            sonuc.Mesaj = ex.Message;
            return sonuc;
        }

        var adres = await _db.Adresler.AsNoTracking().FirstOrDefaultAsync(a => a.Id == adresId);
        if (adres == null)
        {
            sonuc.Mesaj = "Teslimat adresi bulunamadı.";
            return sonuc;
        }

        var ilaclar = await _db.Ilaclar
            .AsNoTracking()
            .Where(i => toplamlar.Keys.Contains(i.Id))
            .ToDictionaryAsync(i => i.Id);

        var recetesizYasak = ilaclar.Values.FirstOrDefault(i => i.ReceteGerektirir && !receteli);
        if (recetesizYasak != null)
        {
            sonuc.Mesaj = $"{recetesizYasak.Ad} için reçete gereklidir. Önce reçetenizi yükleyin.";
            return sonuc;
        }

        var secim = await _eczaneSecim.EnYakinUygunEczaneBulAsync(adres.Enlem, adres.Boylam, istekler);
        if (secim == null)
        {
            sonuc.Mesaj = "Yakınınızda tüm ilaçları stokta bulunduran açık bir eczane bulunamadı.";
            return sonuc;
        }

        foreach (var (ilacId, adet) in toplamlar)
        {
            var ilac = ilaclar[ilacId];
            decimal sgkOrani = receteli ? ilac.SgkKarsilamaOrani : 0m;
            sonuc.IlacTutari += ilac.ListeFiyati * adet;
            sonuc.SgkIndirimi += _fiyat.SgkIndirimi(ilac.ListeFiyati, adet, sgkOrani);
        }

        sonuc.EczaneBulundu = true;
        sonuc.EczaneAdi = secim.Eczane.Ad;
        sonuc.MesafeKm = secim.MesafeKm;
        sonuc.TeslimatUcreti = _fiyat.TeslimatUcreti(secim.MesafeKm);
        return sonuc;
    }
}
