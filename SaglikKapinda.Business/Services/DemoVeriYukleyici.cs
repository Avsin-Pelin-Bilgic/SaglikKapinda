using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Services;

/// <summary>Geliştirme/demo için test hesapları, örnek ilaç/stok ve reçete oluşturur (yoksa). Tüm hesapların şifresi: Demo123!</summary>
public class DemoVeriYukleyici
{
    public const string DemoSifre = "Demo123!";
    private readonly SaglikKapindaDbContext _db;

    public DemoVeriYukleyici(SaglikKapindaDbContext db) => _db = db;

    public async Task YukleAsync()
    {
        await KullanicilariYukleAsync();
        await IlacVeStokYukleAsync();
        await ReceteYukleAsync();
    }

    private async Task KullanicilariYukleAsync()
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

    private async Task IlacVeStokYukleAsync()
    {
        const string ornekBarkod = "8690000000100";
        if (await _db.Ilaclar.AnyAsync(i => i.Barkod == ornekBarkod))
            return;

        // Başlangıç verisiyle (HasData) eklenen kayıtlardan sonra kimlik sayacını (sequence) düzelt
        await _db.Database.ExecuteSqlRawAsync(
            "SELECT setval(pg_get_serial_sequence('ilaclar', 'Id'), COALESCE((SELECT MAX(\"Id\") FROM ilaclar), 1))");

        var ilaclar = new (string Ad, string Barkod, decimal Fiyat, decimal Sgk, bool Recete)[]
        {
            ("İbuprofen 400 mg",      "8690000000100",  38.50m, 0.80m, false),
            ("Amoksisilin 500 mg",    "8690000000117",  72.00m, 0.80m, true),
            ("Omeprazol 20 mg",       "8690000000124",  95.00m, 0.80m, true),
            ("Metformin 1000 mg",     "8690000000131",  64.00m, 0.80m, true),
            ("Atorvastatin 20 mg",    "8690000000148", 142.00m, 0.80m, true),
            ("Setirizin 10 mg",       "8690000000155",  54.00m, 0.00m, false),
            ("Aspirin 100 mg",        "8690000000162",  49.00m, 0.00m, false),
            ("Salbutamol inhaler",    "8690000000179", 110.00m, 0.80m, true),
            ("Levotiroksin 100 mcg",  "8690000000186",  58.00m, 0.80m, true),
            ("Pantoprazol 40 mg",     "8690000000193", 120.00m, 0.80m, true),
        };

        var yeni = ilaclar.Select(i => new Ilac
        {
            Ad = i.Ad, Barkod = i.Barkod, ListeFiyati = i.Fiyat,
            SgkKarsilamaOrani = i.Sgk, ReceteGerektirir = i.Recete
        }).ToList();
        _db.Ilaclar.AddRange(yeni);
        await _db.SaveChangesAsync();

        // Papatya (1): bazıları kritik seviyede  |  Gül (2): farklı bir stok dağılımı
        int[] papatya = { 50, 4, 22, 8, 30, 15 };
        for (int i = 0; i < papatya.Length; i++)
            _db.EczaneStoklari.Add(new EczaneStok { EczaneId = 1, IlacId = yeni[i].Id, Adet = papatya[i], KritikSeviye = 10 });

        int[] gul = { 40, 3, 18, 25 };
        for (int i = 0; i < gul.Length; i++)
            _db.EczaneStoklari.Add(new EczaneStok { EczaneId = 2, IlacId = yeni[i + 4].Id, Adet = gul[i], KritikSeviye = 10 });

        await _db.SaveChangesAsync();
    }

    /// <summary>Demo vatandaşa örnek bir reçete (RCT-1001) tanımlar: 2 Amoksisilin + 1 Omeprazol.</summary>
    private async Task ReceteYukleAsync()
    {
        const string receteNo = "RCT-1001";
        if (await _db.Receteler.AnyAsync(r => r.ReceteNo == receteNo))
            return;

        var vatandas = await _db.Vatandaslar.FirstOrDefaultAsync(v => v.Eposta == "vatandas@saglikkapinda.local");
        var amoksisilin = await _db.Ilaclar.FirstOrDefaultAsync(i => i.Barkod == "8690000000117");
        var omeprazol = await _db.Ilaclar.FirstOrDefaultAsync(i => i.Barkod == "8690000000124");
        if (vatandas == null || amoksisilin == null || omeprazol == null)
            return;

        var recete = new Recete { ReceteNo = receteNo, VatandasId = vatandas.Id };
        recete.Ilaclar.Add(new ReceteIlac { IlacId = amoksisilin.Id, Adet = 2 });
        recete.Ilaclar.Add(new ReceteIlac { IlacId = omeprazol.Id, Adet = 1 });
        _db.Receteler.Add(recete);
        await _db.SaveChangesAsync();
    }
}
