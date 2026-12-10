using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Data;

namespace SaglikKapinda.Business.Services;

/// <summary>Gemini API ayarları. Anahtar koda yazılmaz; ortam değişkeninden ya da .env dosyasından okunur.</summary>
public static class GeminiAyarlari
{
    public const string Model = "gemini-2.5-flash";
    private const string AnahtarAdi = "GEMINI_API_KEY";

    public static string ApiAnahtari()
    {
        var ortam = Environment.GetEnvironmentVariable(AnahtarAdi);
        if (!string.IsNullOrWhiteSpace(ortam)) return ortam.Trim();

        foreach (var baslangic in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var dizin = new DirectoryInfo(baslangic);
            while (dizin != null)
            {
                var dosya = Path.Combine(dizin.FullName, ".env");
                if (File.Exists(dosya))
                {
                    foreach (var satir in File.ReadAllLines(dosya))
                    {
                        var temiz = satir.Trim();
                        if (temiz.StartsWith(AnahtarAdi + "=", StringComparison.Ordinal))
                            return temiz[(AnahtarAdi.Length + 1)..].Trim().Trim('"');
                    }
                }
                dizin = dizin.Parent;
            }
        }

        throw new IsKuraliException("Gemini anahtarı bulunamadı. .env dosyasına GEMINI_API_KEY satırını ekleyin.");
    }
}

/// <summary>Yapay zekanın okuduğu bir ilaç satırı ve katalogdaki eşleşmesi (varsa).</summary>
public record OkunanIlacSatiri(string OkunanAd, int Adet, KatalogSatiri? Eslesen);

/// <summary>Reçete fotoğrafını Gemini'ye gönderir, ilaç adı ve adetlerini okur, kataloğla eşleştirir.</summary>
public class FotografOkumaServisi
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(90) };
    private readonly SaglikKapindaDbContext _db;

    public FotografOkumaServisi(SaglikKapindaDbContext db) => _db = db;

    public async Task<List<OkunanIlacSatiri>> OkuAsync(byte[] foto, string mimeType)
    {
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{GeminiAyarlari.Model}:generateContent";
        const string prompt =
            "Bu bir reçete görüntüsü. İçindeki ilaç adlarını ve adetlerini oku. " +
            "Sadece şu JSON biçiminde yanıt ver, başka hiçbir metin yazma: " +
            "[{\"ad\":\"ilaç adı\",\"adet\":2}]. Okunamayan satırları atla.";

        var govde = new
        {
            contents = new[]
            {
                new
                {
                    parts = new object[]
                    {
                        new { text = prompt },
                        new { inline_data = new { mime_type = mimeType, data = Convert.ToBase64String(foto) } }
                    }
                }
            }
        };

        using var istek = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(govde), Encoding.UTF8, "application/json")
        };
        istek.Headers.Add("x-goog-api-key", GeminiAyarlari.ApiAnahtari());

        using var yanit = await Http.SendAsync(istek);
        var icerik = await yanit.Content.ReadAsStringAsync();
        if (!yanit.IsSuccessStatusCode)
            throw new IsKuraliException($"Yapay zeka servisi yanıt vermedi (HTTP {(int)yanit.StatusCode}).");

        string metin;
        try
        {
            using var belge = JsonDocument.Parse(icerik);
            metin = belge.RootElement.GetProperty("candidates")[0]
                .GetProperty("content").GetProperty("parts")[0]
                .GetProperty("text").GetString() ?? "";
        }
        catch (Exception)
        {
            throw new IsKuraliException("Yapay zeka yanıtı çözümlenemedi.");
        }

        metin = metin.Replace("```json", "").Replace("```", "").Trim();

        List<HamIlac>? ham;
        try
        {
            ham = JsonSerializer.Deserialize<List<HamIlac>>(metin,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException)
        {
            throw new IsKuraliException("Reçete okunamadı. Daha net bir fotoğraf deneyin.");
        }

        var katalog = await _db.Ilaclar.AsNoTracking()
            .Select(i => new KatalogSatiri
            {
                IlacId = i.Id,
                Ad = i.Ad,
                Fiyat = i.ListeFiyati,
                SgkOrani = i.SgkKarsilamaOrani,
                ReceteGerekir = i.ReceteGerektirir
            })
            .ToListAsync();

        var sonuc = new List<OkunanIlacSatiri>();
        foreach (var h in ham ?? new List<HamIlac>())
        {
            if (string.IsNullOrWhiteSpace(h.Ad)) continue;
            var adet = h.Adet > 0 ? h.Adet : 1;
            var eslesen = katalog.FirstOrDefault(k =>
                k.Ad.Contains(h.Ad, StringComparison.OrdinalIgnoreCase) ||
                h.Ad.Contains(k.Ad.Split(' ')[0], StringComparison.OrdinalIgnoreCase));
            sonuc.Add(new OkunanIlacSatiri(h.Ad, adet, eslesen));
        }
        return sonuc;
    }

    private class HamIlac
    {
        public string Ad { get; set; } = "";
        public int Adet { get; set; } = 1;
    }
}
