using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Services;

/// <summary>Kayıt formundan gelen bilgiler. RolAdi: "Vatandaş", "Eczacı" ya da "Kurye".</summary>
public record KayitBilgileri(
    string RolAdi, string Ad, string Soyad, string Eposta, string Sifre, string? Telefon,
    string? DavetKodu, bool SgkVar, string? Mahalle, string? AcikAdres);

/// <summary>Yeni hesap oluşturur. Vatandaş doğrudan açılır; eczacı ve kurye yalnızca geçerli davet kodu ile açılır.</summary>
public class KayitServisi
{
    public const string VatandasRol = "Vatandaş";
    public const string EczaciRol = "Eczacı";
    public const string KuryeRol = "Kurye";

    private const int MinSifreUzunlugu = 6;
    // Yaklaşık Elazığ merkez koordinatı. Gerçek adres konumu için adres doğrulama/geocoding gerekir.
    private const double VarsayilanEnlem = 38.6748;
    private const double VarsayilanBoylam = 39.2226;

    private readonly SaglikKapindaDbContext _db;

    public KayitServisi(SaglikKapindaDbContext db) => _db = db;

    public async Task<Kullanici> KaydetAsync(KayitBilgileri b)
    {
        if (b.RolAdi != VatandasRol && b.RolAdi != EczaciRol && b.RolAdi != KuryeRol)
            throw new IsKuraliException("Lütfen hesap türünü seçin.");
        if (string.IsNullOrWhiteSpace(b.Ad) || string.IsNullOrWhiteSpace(b.Soyad))
            throw new IsKuraliException("Ad ve soyad alanları zorunludur.");
        if (string.IsNullOrWhiteSpace(b.Eposta) || !b.Eposta.Contains('@'))
            throw new IsKuraliException("Geçerli bir e-posta adresi giriniz.");
        if (string.IsNullOrEmpty(b.Sifre) || b.Sifre.Length < MinSifreUzunlugu)
            throw new IsKuraliException($"Şifre en az {MinSifreUzunlugu} karakter olmalıdır.");

        var temiz = b.Eposta.Trim().ToLowerInvariant();
        if (await _db.Kullanicilar.AnyAsync(k => k.Eposta == temiz))
            throw new IsKuraliException("Bu e-posta adresiyle zaten bir hesap var.");

        try
        {
            Kullanici hesap;
            if (b.RolAdi == VatandasRol)
            {
                hesap = VatandasOlustur(b, temiz);
            }
            else
            {
                var beklenen = b.RolAdi == EczaciRol ? Rol.Eczaci : Rol.Kurye;

                var davet = await new DavetServisi(_db).DogrulaAsync(b.DavetKodu);
                if (davet == null)
                    throw new IsKuraliException($"{b.RolAdi} hesabı için davet kodu zorunludur.");
                if (davet.Rol != beklenen)
                    throw new IsKuraliException($"Bu davet kodu {b.RolAdi} hesabı için geçerli değil.");

                if (beklenen == Rol.Eczaci)
                {
                    if (davet.EczaneId == null)
                        throw new IsKuraliException("Davet kodunun eczanesi tanımlı değil.");
                    hesap = new Eczaci { EczaneId = davet.EczaneId.Value };
                }
                else
                {
                    hesap = new Kurye();
                }

                Doldur(hesap, b, temiz);
                davet.Kullanildi = true;
            }

            _db.Kullanicilar.Add(hesap);
            await _db.SaveChangesAsync();
            return hesap;
        }
        catch (ArgumentException ex)
        {
            throw new IsKuraliException(ex.Message);
        }
    }

    private static Vatandas VatandasOlustur(KayitBilgileri b, string temiz)
    {
        if (string.IsNullOrWhiteSpace(b.Mahalle) || string.IsNullOrWhiteSpace(b.AcikAdres))
            throw new IsKuraliException("Vatandaş hesabı için mahalle ve açık adres zorunludur.");

        var vatandas = new Vatandas { SgkVar = b.SgkVar };
        Doldur(vatandas, b, temiz);

        vatandas.Adresler.Add(new Adres
        {
            Baslik = "Ev",
            AcikAdres = $"{b.Mahalle} Mah. {b.AcikAdres.Trim()}",
            Enlem = VarsayilanEnlem,
            Boylam = VarsayilanBoylam
        });
        return vatandas;
    }

    private static void Doldur(Kullanici k, KayitBilgileri b, string temizEposta)
    {
        k.Ad = b.Ad;
        k.Soyad = b.Soyad;
        k.Eposta = temizEposta;
        k.Telefon = string.IsNullOrWhiteSpace(b.Telefon) ? null : b.Telefon.Trim();
        k.SifreHash = SifreHasher.Hashle(b.Sifre);
    }
}