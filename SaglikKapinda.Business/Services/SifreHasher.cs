using System.Security.Cryptography;

namespace SaglikKapinda.Business.Services;

/// <summary>PBKDF2 + rastgele tuz (salt) ile şifre hash'leme. Şifre ASLA düz metin saklanmaz.</summary>
public static class SifreHasher
{
    private const int Iterasyon = 100_000;
    private const int TuzBoyutu = 16;
    private const int HashBoyutu = 32;

    public static string Hashle(string sifre)
    {
        var tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
        var hash = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Iterasyon, HashAlgorithmName.SHA256, HashBoyutu);
        return $"{Iterasyon}.{Convert.ToBase64String(tuz)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Dogrula(string sifre, string kayitli)
    {
        try
        {
            var parcalar = kayitli.Split('.');
            if (parcalar.Length != 3 || !int.TryParse(parcalar[0], out var iterasyon)) return false;

            var tuz = Convert.FromBase64String(parcalar[1]);
            var beklenen = Convert.FromBase64String(parcalar[2]);
            var hash = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, iterasyon, HashAlgorithmName.SHA256, beklenen.Length);
            return CryptographicOperations.FixedTimeEquals(hash, beklenen);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
