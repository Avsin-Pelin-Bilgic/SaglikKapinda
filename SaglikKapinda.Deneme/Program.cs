using System.Text;
using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Business.Services;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

Console.OutputEncoding = Encoding.UTF8;

var cs = Environment.GetEnvironmentVariable("SAGLIKKAPINDA_DB")
    ?? throw new InvalidOperationException("SAGLIKKAPINDA_DB ortam değişkeni tanımlı değil.");
var options = new DbContextOptionsBuilder<SaglikKapindaDbContext>().UseNpgsql(cs).Options;
using var db = new SaglikKapindaDbContext(options);

// ---- Test verisi (yoksa oluştur) ----
var vatandas = await db.Vatandaslar.Include(v => v.Adresler)
    .FirstOrDefaultAsync(v => v.Eposta == "test@saglikkapinda.local");
if (vatandas == null)
{
    vatandas = new Vatandas { Ad = "Test", Soyad = "Vatandas", Eposta = "test@saglikkapinda.local", SifreHash = "test" };
    vatandas.Adresler.Add(new Adres { Baslik = "Ev", AcikAdres = "Test Mah. 1. Sk.", Enlem = 38.6760, Boylam = 39.2240 });
    db.Vatandaslar.Add(vatandas);
    await db.SaveChangesAsync();
}
var adres = vatandas.Adresler.First();

var kurye = await db.Kuryeler.FirstOrDefaultAsync(k => k.Eposta == "kurye.test@saglikkapinda.local");
if (kurye == null)
{
    kurye = new Kurye { Ad = "Test", Soyad = "Kurye", Eposta = "kurye.test@saglikkapinda.local", SifreHash = "test",
                        Durum = KuryeDurumu.Musait, SonEnlem = 38.6755, SonBoylam = 39.2230 };
    db.Kuryeler.Add(kurye);
    await db.SaveChangesAsync();
}

var recete = await db.Receteler.FirstOrDefaultAsync(r => r.ReceteNo == "TEST-0001");
if (recete == null)
{
    recete = new Recete { ReceteNo = "TEST-0001", VatandasId = vatandas.Id };
    recete.Ilaclar.Add(new ReceteIlac { IlacId = 2, Adet = 8 });
    db.Receteler.Add(recete);
    await db.SaveChangesAsync();
}

// Testten sonra stokları eski haline döndürmek için anlık görüntü
var stokOncesi = await db.EczaneStoklari.AsNoTracking().ToListAsync();

var mesafe = new HaversineMesafeHesaplayici();
var fiyat = new StandartFiyatHesaplayici();
var secim = new EczaneSecimServisi(db, mesafe);
var servis = new SiparisServisi(db, secim, mesafe, fiyat);

async Task Dene(string baslik, int? receteId, params SiparisKalemiIstegi[] kalemler)
{
    Console.WriteLine($"\n=== {baslik} ===");
    await db.Kuryeler.ExecuteUpdateAsync(s => s.SetProperty(k => k.Durum, KuryeDurumu.Musait));
    try
    {
        var s = await servis.SiparisOlusturAsync(vatandas.Id, adres.Id, kalemler, receteId);
        var eczane = await db.Eczaneler.AsNoTracking().FirstAsync(e => e.Id == s.EczaneId);
        Console.WriteLine($"Sipariş no      : {s.SiparisNo}");
        Console.WriteLine($"Seçilen eczane  : {eczane.Ad}");
        Console.WriteLine($"Kurye atandı mı : {(s.KuryeId.HasValue ? "Evet" : "Hayır")}");
        Console.WriteLine($"İlaç tutarı     : {s.IlacTutari:N2} TL");
        Console.WriteLine($"SGK indirimi    : {s.SgkIndirimi:N2} TL");
        Console.WriteLine($"Teslimat ücreti : {s.TeslimatUcreti:N2} TL");
        Console.WriteLine($"ÖDENECEK TUTAR  : {s.OdenecekTutar:N2} TL");
    }
    catch (IsKuraliException ex)
    {
        Console.WriteLine($"İş kuralı hatası: {ex.Message}");
    }
}

try
{
    await Dene("Test 1: 2 adet Paracetamol, reçetesiz (beklenen: Papatya, SGK yok)", null,
        new SiparisKalemiIstegi(1, 2));

    await Dene("Test 2: 8 adet Augmentin, reçeteli (beklenen: Papatya'da stok 6 olduğu için Gül, SGK %80)", recete.Id,
        new SiparisKalemiIstegi(2, 8));

    await Dene("Test 3: Augmentin, reçetesiz (beklenen: reçete gerekli hatası)", null,
        new SiparisKalemiIstegi(2, 1));

    await Dene("Test 4: 100 adet Augmentin (beklenen: uygun eczane bulunamadı)", recete.Id,
        new SiparisKalemiIstegi(2, 100));
}
finally
{
    // Temizlik: test siparişlerini sil, stokları ve kuryeyi eski haline getir
    await db.Siparisler.Where(s => s.VatandasId == vatandas.Id).ExecuteDeleteAsync();
    foreach (var s in stokOncesi)
    {
        var eczaneId = s.EczaneId; var ilacId = s.IlacId; var adet = s.Adet;
        await db.EczaneStoklari.Where(x => x.EczaneId == eczaneId && x.IlacId == ilacId)
            .ExecuteUpdateAsync(x => x.SetProperty(p => p.Adet, adet));
    }
    await db.Kuryeler.ExecuteUpdateAsync(k => k.SetProperty(p => p.Durum, KuryeDurumu.Musait));
    Console.WriteLine("\n(Test siparişleri silindi, stoklar eski haline döndürüldü.)");
}
