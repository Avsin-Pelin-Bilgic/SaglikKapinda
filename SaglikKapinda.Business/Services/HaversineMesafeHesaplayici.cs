namespace SaglikKapinda.Business.Services;

/// <summary>Haversine formülü: dünyanın eğriliğini hesaba katarak iki nokta arası mesafe.</summary>
public class HaversineMesafeHesaplayici : IMesafeHesaplayici
{
    private const double DunyaYaricapiKm = 6371.0;

    public double Km(double enlem1, double boylam1, double enlem2, double boylam2)
    {
        double dEnlem = Rad(enlem2 - enlem1);
        double dBoylam = Rad(boylam2 - boylam1);
        double a = Math.Sin(dEnlem / 2) * Math.Sin(dEnlem / 2) +
                   Math.Cos(Rad(enlem1)) * Math.Cos(Rad(enlem2)) *
                   Math.Sin(dBoylam / 2) * Math.Sin(dBoylam / 2);
        return DunyaYaricapiKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    private static double Rad(double derece) => derece * Math.PI / 180.0;
}
