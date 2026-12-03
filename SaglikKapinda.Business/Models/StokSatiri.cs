namespace SaglikKapinda.Business.Models;

/// <summary>Eczane stok ekranında (grid) gösterilen tek satır.</summary>
public class StokSatiri
{
    public int IlacId { get; set; }
    public string IlacAdi { get; set; } = "";
    public string? Barkod { get; set; }
    public decimal ListeFiyati { get; set; }
    public decimal SgkOrani { get; set; }
    public int Adet { get; set; }
    public int KritikSeviye { get; set; }

    public bool KritikMi => Adet <= KritikSeviye;
    public string Durum => KritikMi ? "Kritik" : "Yeterli";
}
