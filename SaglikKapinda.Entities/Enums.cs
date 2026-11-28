namespace SaglikKapinda.Entities;

public enum Rol { Vatandas = 1, Eczaci = 2, Kurye = 3, Yonetici = 4 }

public enum SiparisDurumu
{
    Alindi = 1,        // Sipariş Alındı
    Hazirlaniyor = 2,  // Eczane paketliyor
    Yolda = 3,         // Kurye yolda
    TeslimEdildi = 4,
    Iptal = 5
}

public enum KuryeDurumu { Musait = 1, Mesgul = 2, Cevrimdisi = 3 }
