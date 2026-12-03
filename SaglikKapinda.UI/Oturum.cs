using SaglikKapinda.Entities;

namespace SaglikKapinda.UI;

/// <summary>Uygulama açıkken giriş yapmış kullanıcıyı tutar.</summary>
public static class Oturum
{
    public static Kullanici? Aktif { get; set; }
    public static bool YenidenGiris { get; set; }
}
