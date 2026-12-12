namespace SaglikKapinda.Entities;

/// <summary>Yönetici tarafından üretilen tek kullanımlık davet kodu. Eczacı ve kurye hesapları bununla açılır.</summary>
public class DavetKodu
{
    public int Id { get; set; }
    public string Kod { get; set; } = "";
    public Rol Rol { get; set; }
    /// <summary>Eczacı kodu için hangi eczaneye bağlanacağı. Kurye kodunda boş kalır.</summary>
    public int? EczaneId { get; set; }
    public Eczane? Eczane { get; set; }
    public int OlusturanYoneticiId { get; set; }
    public DateTime OlusturmaZamani { get; set; } = DateTime.UtcNow;
    public bool Kullanildi { get; set; }
}
