namespace SaglikKapinda.Business.Services;

/// <summary>İlk 2 km için sabit ücret, sonrası km başına ek ücret.</summary>
public class StandartFiyatHesaplayici : IFiyatHesaplayici
{
    private const decimal TabanUcret = 25m;
    private const double TabanKm = 2.0;
    private const decimal KmBasinaUcret = 5m;

    public decimal TeslimatUcreti(double mesafeKm)
    {
        if (mesafeKm <= TabanKm) return TabanUcret;
        int ekKm = (int)Math.Ceiling(mesafeKm - TabanKm);
        return TabanUcret + ekKm * KmBasinaUcret;
    }

    public decimal SgkIndirimi(decimal birimFiyat, int adet, decimal sgkOrani)
        => Math.Round(birimFiyat * adet * sgkOrani, 2);
}
