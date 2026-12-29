using DevExpress.XtraEditors;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Services;

namespace SaglikKapinda.UI.Forms;

public class GirisForm : XtraForm
{
    // Sunum modunda (SAGLIKKAPINDA_DEMO=1) e-posta tam eşleşince şifre otomatik dolar.
    private static readonly string[] DemoEpostalar =
    {
        "vatandas@saglikkapinda.local",
        "papatya@saglikkapinda.local",
        "kurye@saglikkapinda.local",
        "yonetici@saglikkapinda.local"
    };

    private readonly bool _demoModu;
    private readonly TextEdit _txtEposta = new();
    private readonly TextEdit _txtSifre = new();
    private readonly SimpleButton _btnGiris;
    private readonly LabelControl _lblHata;

    public GirisForm()
    {
        _demoModu = Environment.GetEnvironmentVariable("SAGLIKKAPINDA_DEMO") == "1";

        Text = "SağlıkKapında - Giriş";
        ClientSize = new Size(900, 580);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var sol = new Panel { Dock = DockStyle.Left, Width = 380, BackColor = Renkler.Lacivert };
        sol.Controls.Add(Arayuz.Etiket("SağlıkKapında", 26, true, Color.White, new Point(40, 170)));
        sol.Controls.Add(Arayuz.Etiket("Her zaman, her yerde sağlık", 12, false, Color.FromArgb(191, 210, 245), new Point(42, 220)));
        sol.Controls.Add(Arayuz.Etiket("•  Size en yakın eczaneden hızlı teslimat", 10.5f, false, Color.White, new Point(42, 300)));
        sol.Controls.Add(Arayuz.Etiket("•  Reçeteniz kapınıza gelsin", 10.5f, false, Color.White, new Point(42, 332)));
        sol.Controls.Add(Arayuz.Etiket("•  SGK desteği otomatik düşülür", 10.5f, false, Color.White, new Point(42, 364)));

        var sag = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        sag.Controls.Add(Arayuz.Etiket("Giriş Yap", 22, true, Renkler.Lacivert, new Point(70, 110)));
        sag.Controls.Add(Arayuz.Etiket("Hesabınızla devam edin", 11, false, Renkler.Gri, new Point(72, 158)));

        sag.Controls.Add(Arayuz.Etiket("E-posta", 10, true, Renkler.Lacivert, new Point(70, 210)));
        _txtEposta.Location = new Point(70, 236);
        _txtEposta.Width = 380;
        _txtEposta.Properties.NullValuePrompt = "ornek@eposta.com";
        _txtEposta.Properties.NullValuePromptShowForEmptyValue = true;
        _txtEposta.Properties.Appearance.Font = new Font("Segoe UI", 11);
        _txtEposta.Properties.Appearance.Options.UseFont = true;
        if (_demoModu) _txtEposta.EditValueChanged += (_, _) => DemoSifreDoldur();
        sag.Controls.Add(_txtEposta);

        sag.Controls.Add(Arayuz.Etiket("Şifre", 10, true, Renkler.Lacivert, new Point(70, 290)));
        _txtSifre.Location = new Point(70, 316);
        _txtSifre.Width = 380;
        _txtSifre.Properties.UseSystemPasswordChar = true;
        _txtSifre.Properties.Appearance.Font = new Font("Segoe UI", 11);
        _txtSifre.Properties.Appearance.Options.UseFont = true;
        sag.Controls.Add(_txtSifre);

        _lblHata = Arayuz.Etiket("", 10, false, Renkler.Kirmizi, new Point(70, 366));
        _lblHata.AutoSizeMode = LabelAutoSizeMode.None;
        _lblHata.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        _lblHata.Size = new Size(380, 40);
        sag.Controls.Add(_lblHata);

        _btnGiris = Arayuz.AnaButon("Giriş Yap", new Point(70, 410), new Size(380, 46));
        _btnGiris.Click += GirisYap;
        sag.Controls.Add(_btnGiris);

        var kayitDugme = Arayuz.AnaButon("Hesabınız yok mu? Kayıt Ol", new Point(70, 466), new Size(380, 36), Renkler.Mavi);
        kayitDugme.Click += KayitAc;
        sag.Controls.Add(kayitDugme);

        if (_demoModu)
        {
            sag.Controls.Add(Arayuz.Etiket("Sunum hesapları (tek tık):", 9, true, Renkler.Gri, new Point(70, 508)));
            DemoDugmesi(sag, "Vatandaş", DemoEpostalar[0], 70);
            DemoDugmesi(sag, "Eczacı", DemoEpostalar[1], 166);
            DemoDugmesi(sag, "Kurye", DemoEpostalar[2], 262);
            DemoDugmesi(sag, "Yönetici", DemoEpostalar[3], 358);
        }

#if DEBUG
        sag.Controls.Add(Arayuz.Etiket("Demo: vatandas@saglikkapinda.local  /  demo123", 9, false, Renkler.Gri, new Point(70, 548)));
#endif

        Controls.Add(sag);
        Controls.Add(sol);
        AcceptButton = _btnGiris;
    }

    /// <summary>Sunum modunda bir demo düğmesi: e-postayı ve şifreyi doldurur.</summary>
    private void DemoDugmesi(Panel sag, string metin, string eposta, int x)
    {
        var dugme = Arayuz.AnaButon(metin, new Point(x, 528), new Size(90, 36), Renkler.Gri);
        dugme.Click += (_, _) =>
        {
            _txtEposta.Text = eposta;
            _txtSifre.Text = "demo123";
            _lblHata.Text = "";
        };
        sag.Controls.Add(dugme);
    }

    /// <summary>E-posta tam bir demo adresiyle eşleşince şifreyi doldurur (yalnızca sunum modunda).</summary>
    private void DemoSifreDoldur()
    {
        var eposta = (_txtEposta.Text ?? "").Trim().ToLowerInvariant();
        if (Array.IndexOf(DemoEpostalar, eposta) < 0) return;
        if (_txtSifre.Text == "demo123") return;
        _txtSifre.Text = "demo123";
        _lblHata.Text = "";
    }

    private void KayitAc(object? sender, EventArgs e)
    {
        using var form = new KayitForm();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _txtEposta.Text = form.KayitliEposta;
            _txtSifre.Text = "";
            _lblHata.Appearance.ForeColor = Renkler.Yesil;
            _lblHata.Text = "Kaydınız oluşturuldu. Şifrenizle giriş yapabilirsiniz.";
            _txtSifre.Focus();
        }
    }

    private async void GirisYap(object? sender, EventArgs e)
    {
        _lblHata.Appearance.ForeColor = Renkler.Kirmizi;
        _lblHata.Text = "";
        _btnGiris.Enabled = false;
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var kullanici = await new AuthServisi(db).GirisYapAsync(_txtEposta.Text, _txtSifre.Text);
            Oturum.Aktif = kullanici;
            DialogResult = DialogResult.OK;
        }
        catch (IsKuraliException ex)
        {
            _lblHata.Text = ex.Message;
            _txtSifre.SelectAll();
            _txtSifre.Focus();
        }
        catch (Exception)
        {
            _lblHata.Text = "Sunucuya bağlanılamadı. Veritabanı çalışıyor mu?";
        }
        finally
        {
            _btnGiris.Enabled = true;
        }
    }
}
