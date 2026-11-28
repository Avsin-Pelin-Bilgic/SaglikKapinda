namespace SaglikKapinda.Business.Services;

public interface IMesafeHesaplayici
{
    /// <summary>İki koordinat arasındaki kuş uçuşu mesafe (km).</summary>
    double Km(double enlem1, double boylam1, double enlem2, double boylam2);
}
