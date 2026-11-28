namespace SaglikKapinda.Business;

/// <summary>Kullanıcıya gösterilebilecek anlamlı iş kuralı hataları (stok yok, eczane bulunamadı vb.).</summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj) : base(mesaj) { }
}
