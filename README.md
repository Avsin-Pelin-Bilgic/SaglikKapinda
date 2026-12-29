# SağlıkKapında

Mahalle eczanelerini birbirine bağlayan, reçeteli ve reçetesiz ilaçları en yakın müsait eczaneden kapıya getiren masaüstü sistem.

**Paneller:** Vatandaş · Eczane · Kurye · Yönetici

## Özellikler

- Dört rol ve her rol için ayrı panel (kalıtımla oluşturulmuş ortak kabuk)
- En yakın, siparişteki tüm ilaçları stokta bulunduran açık eczanenin otomatik seçimi
- Fiyat hesabı: ilaç tutarı − SGK indirimi + mesafeye göre teslimat ücreti
- Sipariş yaşam döngüsü: alındı → hazırlanıyor → yolda → teslim edildi (veya iptal)
- Eczane stok yönetimi, kritik stok uyarısı
- Davet kodu ile eczacı ve kurye hesabı açma; yönetici tarafından yeni eczane ekleme
- Reçete fotoğrafından ilaç okuma ve sohbet asistanı (Google Gemini API)
- Tabloları PDF olarak dışa aktarma

## Teknolojiler

C# / .NET 10 · Windows Forms · DevExpress 26.1 · Entity Framework Core 10 · PostgreSQL 17 (Docker) · Google Gemini API · GitHub

## Kurulum ve çalıştırma

**Gereksinimler:** Windows 10/11, .NET 10 SDK, Docker Desktop, DevExpress WinForms 26.1 (deneme sürümü de çalışır).

1. `.env.example` dosyasını `.env` olarak kopyalayın ve `POSTGRES_PASSWORD` değerini kendinize göre yazın. `.env` repoya yüklenmez.
2. Veritabanını başlatın:
   ```
   docker compose up -d
   ```
3. Bağlantı bilgisini ortam değişkenine yazın (PowerShell):
   ```
   $env:SAGLIKKAPINDA_DB="Host=localhost;Port=5432;Database=saglikkapinda;Username=saglikkapinda_user;Password=SIFRENIZ"
   ```
4. Tabloları oluşturun (migration repoda hazır, yeni migration oluşturmayın):
   ```
   dotnet ef database update --project SaglikKapinda.Data
   ```
5. Uygulamayı çalıştırın:
   ```
   dotnet run --project SaglikKapinda.UI
   ```

İlk açılışta test verisi (iki eczane, ilaçlar, stoklar ve demo hesaplar) otomatik yüklenir.

### Gemini anahtarı (isteğe bağlı)

Fotoğraftan okuma ve sohbet asistanı için `.env` dosyasına şunu ekleyin:
```
GEMINI_API_KEY=ANAHTARINIZ
```
Anahtar yoksa bu iki özellik çalışmaz, uygulamanın geri kalanı çalışır.

## Demo hesaplar

Yalnızca test içindir. Şifre: `demo123`

| Rol | E-posta |
|---|---|
| Vatandaş | vatandas@saglikkapinda.local |
| Eczacı (Papatya) | papatya@saglikkapinda.local |
| Kurye | kurye@saglikkapinda.local |
| Yönetici | yonetici@saglikkapinda.local |

## Sunum modu

`SAGLIKKAPINDA_DEMO=1` ortam değişkeni tanımlıysa giriş ekranında demo hesap düğmeleri ve e-posta tamamlandığında otomatik şifre dolumu açılır. Normal kullanımda bu özellik görünmez.

## Testler

`SaglikKapinda.Deneme` projesi sipariş akışının ana senaryolarını (eczane seçimi, SGK hesabı, reçete kontrolü, stok yetersizliği) çalıştırır:
```
dotnet run --project SaglikKapinda.Deneme
```

## Proje yapısı

- `SaglikKapinda.Entities`: sınıflar (Kullanici → Vatandas, Eczaci, Kurye, Yonetici; Eczane, Ilac, Siparis, ...)
- `SaglikKapinda.Data`: EF Core DbContext ve migration'lar
- `SaglikKapinda.Business`: iş kuralları (eczane seçimi, fiyat, sipariş, kayıt, davet ve eczane servisleri)
- `SaglikKapinda.UI`: DevExpress arayüzü ve rol panelleri
- `SaglikKapinda.Deneme`: iş katmanını deneyen küçük test programı
- `docs/Rapor.pdf`: yazılı proje raporu

## Güvenlik

- Şifreler düz metin olarak saklanmaz (PBKDF2, SHA-256, tuzlu hash).
- Veritabanı bağlantısı ve API anahtarları kodda değil, ortam değişkeninde ve `.env` dosyasındadır.
- Gerçek kişisel veri kullanılmamıştır; reçete örnekleri uydurmadır.

## Yapay zeka kullanımı

Projede iki yapay zeka özelliği vardır: Gemini ile reçete fotoğrafından ilaç okuma ve sohbet asistanı. Geliştirme sürecinde kod yazımı ve hata ayıklama için de yapay zeka araçlarından yararlanılmıştır; bu durum yazılı raporda belirtilmiştir.

## Lisans

Akademik dönem projesi. DevExpress bileşenleri ticari lisansa tabidir.
