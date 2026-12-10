using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Data;

namespace SaglikKapinda.Business.Services;

/// <summary>Gemini API ayarlarÄ±. Anahtar koda yazÄ±lmaz; ortam deÄŸiÅŸkeninden ya da .env dosyasÄ±ndan okunur.</summary>
public static class GeminiAyarlari
{
    public const string Model = "gemini-3.6-flash";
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

        throw new IsKuraliException("Gemini anahtarÄ± bulunamadÄ±. .env dosyasÄ±na GEMINI_API_KEY satÄ±rÄ±nÄ± ekleyin.");
    }
}

/// <summary>Yapay zekanÄ±n okuduÄŸu bir ilaÃ§ satÄ±rÄ± ve katalogdaki eÅŸleÅŸmesi (varsa).</summary>
public record OkunanIlacSatiri(string OkunanAd, int Adet, KatalogSatiri? Eslesen);

/// <summary>ReÃ§ete fotoÄŸrafÄ±nÄ± Gemini'ye gÃ¶nderir, ilaÃ§ adÄ± ve adetlerini okur, kataloÄŸla eÅŸleÅŸtirir.</summary>
public class FotografOkumaServisi
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(90) };
    private readonly SaglikKapindaDbContext _db;

    public FotografOkumaServisi(SaglikKapindaDbContext db) => _db = db;

    public async Task<List<OkunanIlacSatiri>> OkuAsync(byte[] foto, string mimeType)
    {
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{GeminiAyarlari.Model}:generateContent";
        const string prompt =
            "Bu bir reÃ§ete gÃ¶rÃ¼ntÃ¼sÃ¼. Ä°Ã§indeki ilaÃ§ adlarÄ±nÄ± ve adetlerini oku. " +
            "Sadece ÅŸu JSON biÃ§iminde yanÄ±t ver, baÅŸka hiÃ§bir metin yazma: " +
            "[{\"ad\":\"ilaÃ§ adÄ±\",\"adet\":2}]. Okunamayan satÄ±rlarÄ± atla.";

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
            throw new IsKuraliException($"Yapay zeka servisi yanÄ±t vermedi (HTTP {(int)yanit.StatusCode}).");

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
            throw new IsKuraliException("Yapay zeka yanÄ±tÄ± Ã§Ã¶zÃ¼mlenemedi.");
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
            throw new IsKuraliException("ReÃ§ete okunamadÄ±. Daha net bir fotoÄŸraf deneyin.");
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
