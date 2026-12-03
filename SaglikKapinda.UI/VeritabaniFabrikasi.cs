using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Data;

namespace SaglikKapinda.UI;

/// <summary>Bağlantı dizesini ortam değişkeninden okur (şifre kodda/repoda durmaz).</summary>
public static class VeritabaniFabrikasi
{
    public static SaglikKapindaDbContext Olustur()
    {
        var cs = Environment.GetEnvironmentVariable("SAGLIKKAPINDA_DB")
            ?? throw new InvalidOperationException("SAGLIKKAPINDA_DB ortam değişkeni tanımlı değil.");
        var secenekler = new DbContextOptionsBuilder<SaglikKapindaDbContext>().UseNpgsql(cs).Options;
        return new SaglikKapindaDbContext(secenekler);
    }
}
