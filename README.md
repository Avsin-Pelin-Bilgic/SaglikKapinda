# SağlıkKapında

Mahalle eczanelerini birbirine bağlayan, reçeteli/reçetesiz ilaçları en yakın müsait eczaneden kapıya getiren masaüstü sistem.
Paneller: Vatandaş · Eczane · Kurye · Yönetici

## Teknolojiler
C# / .NET 10 · Windows Forms · DevExpress · Entity Framework Core · PostgreSQL (Docker) · GitHub

## Çalıştırma
1. `.env.example` dosyasını `.env` olarak kopyala, şifreni yaz (`.env` repoya yüklenmez).
2. `docker compose up -d`
3. Bağlantı dizesini ortam değişkenine yaz (PowerShell):
   `$env:SAGLIKKAPINDA_DB="Host=localhost;Port=5432;Database=saglikkapinda;Username=saglikkapinda_user;Password=SIFREN"`
4. `dotnet ef migrations add Ilk --project SaglikKapinda.Data`
5. `dotnet ef database update --project SaglikKapinda.Data`
