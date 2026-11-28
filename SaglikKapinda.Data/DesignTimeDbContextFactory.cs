using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SaglikKapinda.Data;

/// <summary>'dotnet ef' komutları için. Bağlantı dizesi ortam değişkeninden okunur, repoya yazılmaz.</summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<SaglikKapindaDbContext>
{
    public SaglikKapindaDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("SAGLIKKAPINDA_DB")
            ?? throw new InvalidOperationException("SAGLIKKAPINDA_DB ortam değişkeni tanımlı değil.");
        var options = new DbContextOptionsBuilder<SaglikKapindaDbContext>().UseNpgsql(cs).Options;
        return new SaglikKapindaDbContext(options);
    }
}
