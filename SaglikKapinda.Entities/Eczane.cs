namespace SaglikKapinda.Entities;

public class Eczane
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Adres { get; set; } = "";
    public string? Telefon { get; set; }
    public double Enlem { get; set; }
    public double Boylam { get; set; }
    /// <summary>Eczane şu an sipariş kabul ediyor mu (nöbet/çalışma saati)?</summary>
    public bool Aktif { get; set; } = true;

    public List<Eczaci> Eczacilar { get; set; } = new();
    public List<EczaneStok> Stoklar { get; set; } = new();
    public List<Siparis> Siparisler { get; set; } = new();
}

public class Ilac
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string? Barkod { get; set; }
    public decimal ListeFiyati { get; set; }
    /// <summary>0.00 – 1.00 arası. 0.80 = fiyatın %80'ini SGK karşılar.</summary>
    public decimal SgkKarsilamaOrani { get; set; }
    public bool ReceteGerektirir { get; set; } = true;

    public List<EczaneStok> Stoklar { get; set; } = new();
}

/// <summary>Hangi eczanede hangi ilaçtan kaç adet var (eczane–ilaç ilişki tablosu).</summary>
public class EczaneStok
{
    public int EczaneId { get; set; }
    public Eczane Eczane { get; set; } = null!;
    public int IlacId { get; set; }
    public Ilac Ilac { get; set; } = null!;
    public int Adet { get; set; }
    public int KritikSeviye { get; set; } = 10;

    public bool KritikMi => Adet <= KritikSeviye;
}
