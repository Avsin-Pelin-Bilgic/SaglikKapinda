using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Services;

namespace SaglikKapinda.UI.Forms;

/// <summary>
/// Kayıt formu. Önce hesap türü seçilir; seçime göre sorular alt alta gelir.
/// Her soru kendi etiketi ve kutusuyla bir blokta durur, böylece soru ve cevap birbirine karışmaz.
/// </summary>
public class KayitForm : XtraForm
{
    private const int SoruGenislik = 600;

    private readonly SimpleButton _btnVatandas;
    private readonly SimpleButton _btnEczaci;
    private readonly SimpleButton _btnKurye;
    private readonly FlowLayoutPanel _sorular = new();
    private readonly LabelControl _lblHata;
    private readonly SimpleButton _btnKayit;

    private readonly TextEdit _txtAd = new();
    private readonly TextEdit _txtSoyad = new();
    private readonly TextEdit _txtEposta = new();
    private readonly TextEdit _txtTelefon = new();
    private readonly TextEdit _txtSifre = new();
    private readonly TextEdit _txtSifreTekrar = new();
    private readonly TextEdit _txtDavet = new();
    private readonly TextEdit _txtAcikAdres = new();
    private readonly ComboBoxEdit _cmbMahalle = new();
    private readonly RadioGroup _rgSgk = new();

    private string _secili = "";

    public string KayitliEposta { get; private set; } = "";

    public KayitForm()
    {
        Text = "SağlıkKapında - Kayıt Ol";
        ClientSize = new Size(700, 690);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;

        var govde = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        govde.Controls.Add(Arayuz.Etiket("Hesap Oluştur", 20, true, Renkler.Lacivert, new Point(40, 20)));
        govde.Controls.Add(Arayuz.Etiket("Önce hesap türünüzü seçin.", 10, false, Renkler.Gri, new Point(42, 56)));

        _btnVatandas = Arayuz.AnaButon("Vatandaşım", new Point(40, 90), new Size(200, 44), Renkler.Gri);
        _btnEczaci = Arayuz.AnaButon("Eczacıyım", new Point(250, 90), new Size(200, 44), Renkler.Gri);
        _btnKurye = Arayuz.AnaButon("Kuryeyim", new Point(460, 90), new Size(200, 44), Renkler.Gri);
        _btnVatandas.Click += (_, _) => SorulariGoster(KayitServisi.VatandasRol);
        _btnEczaci.Click += (_, _) => SorulariGoster(KayitServisi.EczaciRol);
        _btnKurye.Click += (_, _) => SorulariGoster(KayitServisi.KuryeRol);
        govde.Controls.AddRange(new Control[] { _btnVatandas, _btnEczaci, _btnKurye });

        // Soru alanı: dikey akış, her soru bloğu kendi yüksekliğinde
        _sorular.Location = new Point(40, 150);
        _sorular.Size = new Size(620, 380);
        _sorular.FlowDirection = FlowDirection.TopDown;
        _sorular.WrapContents = false;
        _sorular.AutoScroll = true;
        govde.Controls.Add(_sorular);

        _lblHata = Arayuz.Etiket("", 10, false, Renkler.Kirmizi, new Point(40, 540));
        _lblHata.AutoSizeMode = LabelAutoSizeMode.None;
        _lblHata.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        _lblHata.Size = new Size(620, 36);
        govde.Controls.Add(_lblHata);

        _btnKayit = Arayuz.AnaButon("Kayıt Ol", new Point(40, 584), new Size(620, 40));
        _btnKayit.Click += async (_, _) => await KayitOlAsync();
        govde.Controls.Add(_btnKayit);

        var geri = Arayuz.AnaButon("Giriş ekranına dön", new Point(40, 636), new Size(620, 36), Renkler.Gri);
        geri.Click += (_, _) => DialogResult = DialogResult.Cancel;
        govde.Controls.Add(geri);

        Controls.Add(govde);
        AcceptButton = _btnKayit;
        CancelButton = geri;

        KutulariHazirla();
        SorulariGoster(KayitServisi.VatandasRol);
    }

    private void KutulariHazirla()
    {
        foreach (var t in new[] { _txtAd, _txtSoyad, _txtEposta, _txtTelefon, _txtSifre, _txtSifreTekrar, _txtDavet, _txtAcikAdres })
        {
            t.Properties.Appearance.Font = new Font("Segoe UI", 11);
            t.Properties.Appearance.Options.UseFont = true;
        }
        _txtSifre.Properties.UseSystemPasswordChar = true;
        _txtSifreTekrar.Properties.UseSystemPasswordChar = true;
        _txtEposta.Properties.NullValuePrompt = "ornek@eposta.com";
        _txtEposta.Properties.NullValuePromptShowForEmptyValue = true;
        _txtTelefon.Properties.NullValuePrompt = "05xx xxx xx xx";
        _txtTelefon.Properties.NullValuePromptShowForEmptyValue = true;

        _cmbMahalle.Properties.Items.AddRange(new object[] { "Cumhuriyet", "Çaydaçıra", "Ataşehir", "Nailbey", "Üniversite", "Diğer" });
        _cmbMahalle.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

        _rgSgk.Properties.Items.AddRange(new[]
        {
            new RadioGroupItem(0, "Evet, SGK kapsamındayım"),
            new RadioGroupItem(1, "Hayır")
        });
        _rgSgk.Properties.Columns = 2;
    }

    /// <summary>Seçilen hesap türüne göre soruları alt alta yerleştirir.</summary>
    private void SorulariGoster(string rol)
    {
        _secili = rol;
        _lblHata.Text = "";
        _sorular.SuspendLayout();
        _sorular.Controls.Clear();

        if (rol == KayitServisi.VatandasRol)
        {
            _sorular.Controls.Add(Soru("Ad", _txtAd));
            _sorular.Controls.Add(Soru("Soyad", _txtSoyad));
            _sorular.Controls.Add(Soru("E-posta", _txtEposta));
            _sorular.Controls.Add(Soru("Telefon (isteğe bağlı)", _txtTelefon));
            _sorular.Controls.Add(Soru("Şifre (en az 6 karakter)", _txtSifre));
            _sorular.Controls.Add(Soru("Şifre tekrar", _txtSifreTekrar));
            _sorular.Controls.Add(Soru("SGK kapsamında mısınız?", _rgSgk, 30));
            _sorular.Controls.Add(Soru("Mahalle", _cmbMahalle));
            _sorular.Controls.Add(Soru("Açık adres (sokak, bina, kapı no)", _txtAcikAdres));
        }
        else
        {
            var kodOnEki = rol == KayitServisi.EczaciRol ? "ECZ-XXXXXX" : "KUR-XXXXXX";
            _txtDavet.Properties.NullValuePrompt = kodOnEki;
            _txtDavet.Properties.NullValuePromptShowForEmptyValue = true;

            _sorular.Controls.Add(Soru("Yöneticinizin verdiği davet kodu", _txtDavet));
            _sorular.Controls.Add(Soru("Ad", _txtAd));
            _sorular.Controls.Add(Soru("Soyad", _txtSoyad));
            _sorular.Controls.Add(Soru("E-posta", _txtEposta));
            _sorular.Controls.Add(Soru("Telefon (isteğe bağlı)", _txtTelefon));
            _sorular.Controls.Add(Soru("Şifre (en az 6 karakter)", _txtSifre));
            _sorular.Controls.Add(Soru("Şifre tekrar", _txtSifreTekrar));
        }

        _sorular.ResumeLayout();
        RolDugmeleriniGuncelle();
    }

    /// <summary>Bir soru bloğu: üstte etiket, altta cevap kutusu. Yükseklik sabit, üst üste binme yok.</summary>
    private static Panel Soru(string etiket, Control kutu, int kutuYuksekligi = 30)
    {
        var blok = new Panel { Size = new Size(SoruGenislik, 26 + kutuYuksekligi + 10), Margin = new Padding(0, 0, 0, 8) };
        blok.Controls.Add(Arayuz.Etiket(etiket, 10, true, Renkler.Lacivert, new Point(0, 0)));
        kutu.Location = new Point(0, 26);
        kutu.Size = new Size(SoruGenislik - 4, kutuYuksekligi);
        blok.Controls.Add(kutu);
        return blok;
    }

    private void RolDugmeleriniGuncelle()
    {
        _btnVatandas.Appearance.BackColor = _secili == KayitServisi.VatandasRol ? Renkler.Lacivert : Renkler.Gri;
        _btnEczaci.Appearance.BackColor = _secili == KayitServisi.EczaciRol ? Renkler.Lacivert : Renkler.Gri;
        _btnKurye.Appearance.BackColor = _secili == KayitServisi.KuryeRol ? Renkler.Lacivert : Renkler.Gri;
    }

    private async Task KayitOlAsync()
    {
        _lblHata.Text = "";
        if (string.IsNullOrEmpty(_secili))
        {
            _lblHata.Text = "Önce hesap türünü seçin.";
            return;
        }
        if (_txtSifre.Text != _txtSifreTekrar.Text)
        {
            _lblHata.Text = "Şifreler birbiriyle eşleşmiyor.";
            return;
        }

        bool vatandasMi = _secili == KayitServisi.VatandasRol;
        if (vatandasMi && _rgSgk.SelectedIndex < 0)
        {
            _lblHata.Text = "Lütfen SGK durumunuzu seçin.";
            return;
        }

        var bilgi = new KayitBilgileri(
            _secili,
            _txtAd.Text,
            _txtSoyad.Text,
            _txtEposta.Text,
            _txtSifre.Text,
            _txtTelefon.Text,
            vatandasMi ? null : _txtDavet.Text,
            vatandasMi && _rgSgk.SelectedIndex == 0,
            vatandasMi ? _cmbMahalle.Text : null,
            vatandasMi ? _txtAcikAdres.Text : null);

        _btnKayit.Enabled = false;
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var hesap = await new KayitServisi(db).KaydetAsync(bilgi);
            KayitliEposta = hesap.Eposta;
            DialogResult = DialogResult.OK;
        }
        catch (IsKuraliException ex)
        {
            _lblHata.Text = ex.Message;
        }
        catch (Exception)
        {
            _lblHata.Text = "Kayıt yapılamadı. Veritabanı çalışıyor mu?";
        }
        finally
        {
            _btnKayit.Enabled = true;
        }
    }
}