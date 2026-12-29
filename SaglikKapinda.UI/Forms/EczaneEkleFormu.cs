using System.Globalization;
using DevExpress.XtraEditors;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Services;
using SaglikKapinda.UI.Tasarim;

namespace SaglikKapinda.UI.Forms;

/// <summary>Yeni eczane ekleme penceresi. Başarılı kayıtta DialogResult.OK ve EklenenEczaneId dolar.</summary>
public class EczaneEkleFormu : XtraForm
{
    private readonly TextEdit _txtAd = new();
    private readonly TextEdit _txtAdres = new();
    private readonly TextEdit _txtTelefon = new();
    private readonly TextEdit _txtEnlem = new();
    private readonly TextEdit _txtBoylam = new();
    private readonly LabelControl _lblHata;

    public int? EklenenEczaneId { get; private set; }

    public EczaneEkleFormu()
    {
        Text = "SağlıkKapında - Yeni Eczane";
        ClientSize = new Size(480, 590);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;

        var govde = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        govde.Controls.Add(Arayuz.Etiket("Yeni Eczane", 18, true, Renkler.Lacivert, new Point(40, 20)));
        govde.Controls.Add(Arayuz.Etiket("Eklenen eczane için hemen davet kodu üretebilirsiniz.", 9.5f, false, Renkler.Gri, new Point(40, 56)));

        // Her alan 74 piksel aralıklı: etiket + kutu + boşluk, üst üste binme yok
        Kutu(govde, "Eczane adı *", _txtAd, 40, 96, 400);
        Kutu(govde, "Adres *", _txtAdres, 40, 170, 400);
        Kutu(govde, "Telefon (isteğe bağlı)", _txtTelefon, 40, 244, 400);
        Kutu(govde, "Enlem (boş bırakılabilir)", _txtEnlem, 40, 318, 190);
        Kutu(govde, "Boylam (boş bırakılabilir)", _txtBoylam, 250, 318, 190);

        _txtEnlem.Properties.NullValuePrompt = "38,6748";
        _txtEnlem.Properties.NullValuePromptShowForEmptyValue = true;
        _txtBoylam.Properties.NullValuePrompt = "39,2226";
        _txtBoylam.Properties.NullValuePromptShowForEmptyValue = true;

        govde.Controls.Add(Arayuz.Etiket("Konum girilmezse Elazığ merkez koordinatı kullanılır.", 9, false, Renkler.Gri, new Point(40, 394)));

        _lblHata = Arayuz.Etiket("", 10, false, Renkler.Kirmizi, new Point(40, 422));
        _lblHata.AutoSizeMode = LabelAutoSizeMode.None;
        _lblHata.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        _lblHata.Size = new Size(400, 40);
        govde.Controls.Add(_lblHata);

        var kaydet = Arayuz.AnaButon("Kaydet", new Point(40, 468), new Size(400, 44));
        kaydet.Click += async (_, _) => await KaydetAsync(kaydet);
        govde.Controls.Add(kaydet);

        var iptal = Arayuz.AnaButon("İptal", new Point(40, 522), new Size(400, 36), Renkler.Gri);
        iptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
        govde.Controls.Add(iptal);

        Controls.Add(govde);
        AcceptButton = kaydet;
        CancelButton = iptal;
    }

    private static void Kutu(Panel govde, string etiket, TextEdit kutu, int x, int y, int genislik)
    {
        govde.Controls.Add(Arayuz.Etiket(etiket, 10, true, Renkler.Lacivert, new Point(x, y)));
        kutu.Location = new Point(x, y + 24);
        kutu.Width = genislik;
        kutu.Properties.Appearance.Font = new Font("Segoe UI", 11);
        kutu.Properties.Appearance.Options.UseFont = true;
        govde.Controls.Add(kutu);
    }

    /// <summary>Koordinat metnini hem virgül hem nokta ile kabul eder (Türkçe klavye için).</summary>
    private static double? KoordinatCevir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return null;
        var temiz = metin.Trim().Replace(',', '.');
        if (double.TryParse(temiz, NumberStyles.Float, CultureInfo.InvariantCulture, out var sayi)) return sayi;
        throw new IsKuraliException("Koordinat sayı olmalıdır (örnek: 38,6748).");
    }

    private async Task KaydetAsync(SimpleButton kaydet)
    {
        _lblHata.Text = "";
        kaydet.Enabled = false;
        try
        {
            var enlem = KoordinatCevir(_txtEnlem.Text);
            var boylam = KoordinatCevir(_txtBoylam.Text);

            using var db = VeritabaniFabrikasi.Olustur();
            var eczane = await new EczaneServisi(db).EkleAsync(
                _txtAd.Text, _txtAdres.Text, _txtTelefon.Text, enlem, boylam);

            EklenenEczaneId = eczane.Id;
            DialogResult = DialogResult.OK;
        }
        catch (IsKuraliException ex)
        {
            _lblHata.Text = ex.Message;
        }
        catch (Exception)
        {
            _lblHata.Text = "Eczane kaydedilemedi. Veritabanı çalışıyor mu?";
        }
        finally
        {
            kaydet.Enabled = true;
        }
    }
}
