using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Services;

/// <summary>Geliştirme/demo için her role bir test hesabı oluşturur (yoksa). Tüm hesapların şifresi: Demo123!</summary>
public class DemoVeriYukleyici
{
    public const string DemoSifre = "Demo123!";
    private readonly SaglikKapindaDbContext _db;

    public DemoVeriYukleyici(SaglikKapindaDbContext db) => _db = db;

    public async Task YukleAsync()
    {
        var eklenecek = new List<Kullanici>();

        async Task Ekle(Kullanici k)
        {
            if (!await _db.Kullanicilar.AnyAsync(x => x.Eposta == k.Eposta))
            {
                k.SifreHash = SifreHasher.Hashle(DemoSifre);
                eklenecek.Add(k);
            }
        }

        await Ekle(new Yonetici { Ad = "Sistem", Soyad = "Yönetici", Eposta = "yonetici@saglikkapinda.local" });
        await Ekle(new Eczaci { Ad = "Ayşe", Soyad = "Demir", Eposta = "papatya@saglikkapinda.local", EczaneId = 1 });
        await Ekle(new Eczaci { Ad = "Mehmet", Soyad = "Yıldız", Eposta = "gul@saglikkapinda.local", EczaneId = 2 });
        await Ekle(new Kurye
        {
            Ad = "Ali", Soyad = "Kaya", Eposta = "kurye@saglikkapinda.local",
            Durum = KuryeDurumu.Musait, SonEnlem = 38.6755, SonBoylam = 39.2230
        });

        var vatandas = new Vatandas { Ad = "Pelin", Soyad = "Demo", Eposta = "vatandas@saglikkapinda.local" };
        vatandas.Adresler.Add(new Adres { Baslik = "Ev", AcikAdres = "Cumhuriyet Mah. 123. Sk. No:5", Enlem = 38.6760, Boylam = 39.2240 });
        await Ekle(vatandas);

        if (eklenecek.Count > 0)
        {
            _db.Kullanicilar.AddRange(eklenecek);
            await _db.SaveChangesAsync();
        }
    }
}
