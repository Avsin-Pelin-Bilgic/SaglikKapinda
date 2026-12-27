using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Services;

/// <summary>Giriş doğrulama. Hangi alanın yanlış olduğunu bilerek söylemez (güvenlik).</summary>
public class AuthServisi
{
    private const string GenelHata = "E-posta veya şifre hatalı.";
    // Kurye konumu henüz bilinmiyorsa kullanılacak merkez koordinatı (demo için).
    private const double VarsayilanEnlem = 38.6755;
    private const double VarsayilanBoylam = 39.2230;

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

        if (kullanici is Eczaci eczaci)
            await _db.Entry(eczaci).Reference(e => e.Eczane).LoadAsync();

        // Kurye giriş yaptığında çevrimdışıysa müsait olur ve konumu yoksa varsayılan konum atanır.
        // Meşgul kurye (aktif teslimatı olan) durumu korunur.
        if (kullanici is Kurye kurye)
        {
            var degisti = false;
            if (kurye.Durum == KuryeDurumu.Cevrimdisi)
            {
                kurye.Durum = KuryeDurumu.Musait;
                degisti = true;
            }
            if (kurye.SonEnlem == null || kurye.SonBoylam == null)
            {
                kurye.SonEnlem = VarsayilanEnlem;
                kurye.SonBoylam = VarsayilanBoylam;
                degisti = true;
            }
            if (degisti) await _db.SaveChangesAsync();
        }

        return kullanici;
    }
}
