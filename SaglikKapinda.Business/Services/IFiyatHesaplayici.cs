namespace SaglikKapinda.Business.Services;

public interface IFiyatHesaplayici
{
    decimal TeslimatUcreti(double mesafeKm);
    decimal SgkIndirimi(decimal birimFiyat, int adet, decimal sgkOrani);
}
