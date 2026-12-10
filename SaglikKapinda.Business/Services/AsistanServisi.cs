using System.Text;
using System.Text.Json;

namespace SaglikKapinda.Business.Services;

/// <summary>Sohbet geçmişindeki tek mesaj. Rol: "user" (kullanıcı) ya da "model" (asistan).</summary>
public record AsistanMesaji(string Rol, string Metin);

/// <summary>
/// Sohbet asistanı: kullanıcının sorularını Gemini'ye gönderir.
/// Aynı Gemini bağlantısını (anahtar, model) fotoğraftan okuma servisiyle paylaşır.
/// </summary>
public class AsistanServisi
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(60) };

    // Geçmişin tamamını göndermek hem yavaşlatır hem kotayı yer; son mesajlar yeterli.
    private const int EnFazlaMesaj = 20;

    private const string SistemTalimati = """
Sen "SağlıkKapında" uygulamasının sohbet asistanısın. SağlıkKapında, mahalledeki eczanelerin ilaç stoklarını birleştirir; sipariş verildiğinde adrese en yakın, siparişteki tüm ilaçları stokta bulunduran açık eczane seçilir ve ilaçlar kurye ile kapıya getirilir.
Kullanıcı şu an şu panelde: {panel}.

Nasıl cevap verirsin:
- Türkçe, sade ve kısa cevap ver (genelde 2-5 cümle). Gerekirse kısa maddeler kullan.
- Uygulama hakkında şunları bilirsin: Vatandaş "Sipariş Ver" ekranında ilaç kataloğundan ilaç seçip sepete ekler, ya da reçete numarasını girip "Reçeteyi Yükle"ye basar, ya da "Fotoğraftan Oku" ile reçete fotoğrafı yükler. Sonra teslimat adresini seçer ve "Siparişi Ver"e basar. Sistem en yakın uygun eczaneyi otomatik seçer. Fiyat; ilaç tutarı, SGK indirimi ve mesafeye göre teslimat ücretinden oluşur. Reçeteli ilaçlar için reçete numarası gerekir. Siparişler "Siparişlerim" bölümünde izlenir. Eczane, siparişi hazırlayıp kuryeye verir; kurye teslim eder.
- İlaçlar hakkında genel bilgi verebilirsin: ne için kullanıldığı, genel kullanım şekli, bilinen yaygın yan etkiler, saklama koşulları.

Kesin kurallar:
- Teşhis koyma. "Bende şu hastalık var mı?" gibi sorulara cevap verme; doktora yönlendir.
- Kişiye özel doz, tedavi planı ya da ilaç önerisi verme. Reçeteli ilaçları reçetesiz alınabilirmiş gibi gösterme.
- Her sağlık cevabının sonunda gerekirse kısaca doktora ya da eczacıya danışmayı hatırlat.
- Göğüs ağrısı, nefes darlığı, bilinç kaybı, şiddetli alerji gibi acil durum belirtilerinde hemen 112'yi aramasını söyle.
- Kullanıcının siparişlerini, hesabını ya da stok bilgisini göremezsin; bilmediğin şeyi uydurma, "bu bilgiye erişemiyorum" de.
- Uygulama ve sağlık dışındaki konularda nazikçe yardımcı olamayacağını söyle.
- Kullanıcıdan TC kimlik numarası, şifre ya da kart bilgisi isteme.
""";

    public async Task<string> SorAsync(IReadOnlyList<AsistanMesaji> gecmis, string panelAdi)
    {
        var mesajlar = gecmis.Skip(Math.Max(0, gecmis.Count - EnFazlaMesaj)).ToList();
        // Gemini, konuşmanın kullanıcı mesajıyla başlamasını bekler.
        while (mesajlar.Count > 0 && mesajlar[0].Rol != "user") mesajlar.RemoveAt(0);
        if (mesajlar.Count == 0) throw new IsKuraliException("Soru bulunamadı.");

        var govde = new
        {
            system_instruction = new
            {
                parts = new[] { new { text = SistemTalimati.Replace("{panel}", panelAdi) } }
            },
            contents = mesajlar
                .Select(m => new { role = m.Rol, parts = new[] { new { text = m.Metin } } })
                .ToArray()
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{GeminiAyarlari.Model}:generateContent";
        using var istek = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(govde), Encoding.UTF8, "application/json")
        };
        istek.Headers.Add("x-goog-api-key", GeminiAyarlari.ApiAnahtari());

        using var yanit = await Http.SendAsync(istek);
        var icerik = await yanit.Content.ReadAsStringAsync();
        if (!yanit.IsSuccessStatusCode)
            throw new IsKuraliException($"Asistan şu an yanıt veremiyor (HTTP {(int)yanit.StatusCode}). {HataOzeti(icerik)}".Trim());

        string? metin = null;
        try
        {
            using var belge = JsonDocument.Parse(icerik);
            var kok = belge.RootElement;
            if (kok.TryGetProperty("candidates", out var adaylar) && adaylar.GetArrayLength() > 0 &&
                adaylar[0].TryGetProperty("content", out var icerikEl) &&
                icerikEl.TryGetProperty("parts", out var parcalar))
            {
                var sb = new StringBuilder();
                foreach (var parca in parcalar.EnumerateArray())
                {
                    // Modelin "düşünme" parçalarını kullanıcıya gösterme.
                    if (parca.TryGetProperty("thought", out var dusunce) && dusunce.ValueKind == JsonValueKind.True)
                        continue;
                    if (parca.TryGetProperty("text", out var t) && t.ValueKind == JsonValueKind.String)
                        sb.Append(t.GetString());
                }
                metin = sb.ToString().Trim();
            }
        }
        catch (JsonException)
        {
            throw new IsKuraliException("Asistan yanıtı çözümlenemedi.");
        }

        if (string.IsNullOrEmpty(metin))
            throw new IsKuraliException("Asistan bu soruya yanıt üretemedi. Sorunuzu başka şekilde yazmayı deneyin.");

        return metin;
    }

    private static string HataOzeti(string icerik)
    {
        try
        {
            using var belge = JsonDocument.Parse(icerik);
            if (belge.RootElement.TryGetProperty("error", out var hata) &&
                hata.TryGetProperty("message", out var mesaj))
            {
                var m = mesaj.GetString() ?? "";
                return m.Length > 160 ? m[..160] + "…" : m;
            }
        }
        catch (JsonException) { }
        return "";
    }
}
