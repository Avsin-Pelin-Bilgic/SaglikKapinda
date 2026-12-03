using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Services;

/// <summary>Giriş doğrulama. Hangi alanın yanlış olduğunu bilerek söylemez (güvenlik).</summary>
public class AuthServisi
{
    private const string GenelHata = "E-posta veya şifre hatalı.";
    private readonly SaglikKapindaDbContext _db;

    public AuthServisi(SaglikKapindaDbContext db) => _db = db;

    public async Task<Kullanici> GirisYapAsync(string eposta, string sifre)
    {
        if (string.IsNullOrWhiteSpace(eposta) || string.IsNullOrEmpty(sifre))
            throw new IsKuraliException("E-posta ve şifre giriniz.");

        var temiz = eposta.Trim().ToLowerInvariant();
        var kullanici = await _db.Kullanicilar.FirstOrDefaultAsync(k => k.Eposta == temiz);

        if (kullanici == null || !SifreHasher.Dogrula(sifre, kullanici.SifreHash))
            throw new IsKuraliException(GenelHata);

        if (!kullanici.Aktif)
            throw new IsKuraliException("Hesabınız pasif durumda. Lütfen yönetici ile iletişime geçin.");

        // Eczacının çalıştığı eczane bilgisini de yükle
        if (kullanici is Eczaci eczaci)
            await _db.Entry(eczaci).Reference(e => e.Eczane).LoadAsync();

        return kullanici;
    }
}
