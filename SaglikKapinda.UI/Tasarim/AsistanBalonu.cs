using System.Drawing.Drawing2D;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Services;

namespace SaglikKapinda.UI.Tasarim;

/// <summary>
/// Sağ altta duran yuvarlak sohbet düğmesi ve tıklayınca açılan sohbet penceresi.
/// Tüm rol panellerinin ortak kabuğuna (PanelFormuTabani) eklenir; sohbet mantığı AsistanServisi'ndedir.
/// </summary>
public sealed class AsistanBalonu
{
    private const int DugmeBoyutu = 46;
    private const int Kenar = 12;
    private const int PencereGenislik = 370;
    private const int PencereYukseklik = 500;
    private const int BalonEnFazla = 250;

    private static readonly Font YaziFontu = new("Segoe UI", 9.5f);
    private static readonly Font SolukFont = new("Segoe UI", 9.5f, FontStyle.Italic);

    private readonly Form _form;
    private readonly string _panelAdi;
    private readonly AsistanServisi _servis = new();
    private readonly List<AsistanMesaji> _gecmis = new();

    private readonly YuvarlakDugme _dugme = new();
    private readonly Panel _pencere = new();
    private readonly FlowLayoutPanel _akis = new();
    private readonly TextBox _giris = new();
    private readonly Button _gonder = new();

    private Panel? _yaziyorSatiri;
    private bool _bekliyor;
    private bool _karsilamaGosterildi;

    private AsistanBalonu(Form form, string panelAdi)
    {
        _form = form;
        _panelAdi = panelAdi;
    }

    /// <summary>Formun sağ altına sohbet düğmesini ve penceresini ekler.</summary>
    public static void Ekle(Form form, string panelAdi) => new AsistanBalonu(form, panelAdi).Kur();

    private void Kur()
    {
        var ic = _form.ClientSize;

        // ---------- Yuvarlak düğme ----------
        _dugme.Bounds = new Rectangle(ic.Width - DugmeBoyutu - Kenar, ic.Height - DugmeBoyutu - Kenar, DugmeBoyutu, DugmeBoyutu);
        _dugme.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _dugme.Click += (_, _) => PencereAcKapat();

        // ---------- Sohbet penceresi ----------
        _pencere.Bounds = new Rectangle(
            ic.Width - PencereGenislik - Kenar,
            _dugme.Top - 10 - PencereYukseklik,
            PencereGenislik, PencereYukseklik);
        _pencere.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _pencere.BackColor = Color.White;
        _pencere.Padding = new Padding(1);
        _pencere.Visible = false;
        _pencere.Paint += (_, e) =>
        {
            using var kalem = new Pen(Color.FromArgb(203, 213, 225));
            e.Graphics.DrawRectangle(kalem, 0, 0, _pencere.Width - 1, _pencere.Height - 1);
        };

        // Üst başlık
        var ust = new Panel { Dock = DockStyle.Top, Width = PencereGenislik - 2, Height = 58, BackColor = Renkler.Lacivert };
        ust.Controls.Add(new Label
        {
            Text = "SağlıkKapında Asistan",
            AutoSize = true,
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Location = new Point(14, 9)
        });
        ust.Controls.Add(new Label
        {
            Text = "Yapay zeka destekli · teşhis koymaz",
            AutoSize = true,
            ForeColor = Color.FromArgb(191, 210, 245),
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 8.5f),
            Location = new Point(15, 33)
        });
        var kapat = new Label
        {
            Text = "✕",
            AutoSize = false,
            Size = new Size(36, 36),
            Location = new Point(PencereGenislik - 2 - 42, 11),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 11),
            Cursor = Cursors.Hand
        };
        kapat.Click += (_, _) => PencereGizle();
        ust.Controls.Add(kapat);

        // Mesaj akışı
        _akis.Dock = DockStyle.Fill;
        _akis.FlowDirection = FlowDirection.TopDown;
        _akis.WrapContents = false;
        _akis.AutoScroll = true;
        _akis.BackColor = Renkler.AcikGri;
        _akis.Padding = new Padding(8, 8, 8, 4);
        _akis.HorizontalScroll.Enabled = false;
        _akis.HorizontalScroll.Visible = false;

        // Alt giriş çubuğu
        var alt = new Panel { Dock = DockStyle.Bottom, Width = PencereGenislik - 2, Height = 54, BackColor = Color.White };
        _giris.Font = new Font("Segoe UI", 10);
        _giris.PlaceholderText = "Sorunuzu yazın...";
        _giris.MaxLength = 500;
        _giris.Location = new Point(10, 13);
        _giris.Width = PencereGenislik - 2 - 10 - 94;
        _giris.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _giris.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            e.Handled = true;
            await GonderAsync();
        };

        _gonder.Text = "Gönder";
        _gonder.Size = new Size(78, 30);
        _gonder.Location = new Point(PencereGenislik - 2 - 88, 12);
        _gonder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _gonder.FlatStyle = FlatStyle.Flat;
        _gonder.FlatAppearance.BorderSize = 0;
        _gonder.BackColor = Renkler.Mavi;
        _gonder.ForeColor = Color.White;
        _gonder.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _gonder.Cursor = Cursors.Hand;
        _gonder.UseVisualStyleBackColor = false;
        _gonder.Click += async (_, _) => await GonderAsync();

        alt.Controls.Add(_giris);
        alt.Controls.Add(_gonder);
        alt.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(226, 232, 240) });

        // Dock sırası: önce dolduran, sonra alt, en son üst
        _pencere.Controls.Add(_akis);
        _pencere.Controls.Add(alt);
        _pencere.Controls.Add(ust);

        _form.Controls.Add(_pencere);
        _form.Controls.Add(_dugme);
        _pencere.BringToFront();
        _dugme.BringToFront();
    }

    private void PencereAcKapat()
    {
        if (_pencere.Visible) PencereGizle();
        else PencereGoster();
    }

    private void PencereGoster()
    {
        _pencere.Visible = true;
        _pencere.BringToFront();
        _dugme.BringToFront();

        if (!_karsilamaGosterildi)
        {
            _karsilamaGosterildi = true;
            MesajEkle(
                "Merhaba! Ben SağlıkKapında asistanıyım. Sipariş vermek ve ilaçlar hakkında genel bilgi konusunda yardımcı olabilirim. " +
                "Teşhis koyamam ve doz öneremem; bunlar için doktorunuza ya da eczacınıza danışın.",
                kullanici: false);
        }
        _giris.Focus();
    }

    private void PencereGizle() => _pencere.Visible = false;

    private async Task GonderAsync()
    {
        var soru = _giris.Text.Trim();
        if (soru.Length == 0 || _bekliyor) return;

        _bekliyor = true;
        _giris.Clear();
        _giris.Enabled = false;
        _gonder.Enabled = false;

        MesajEkle(soru, kullanici: true);
        _gecmis.Add(new AsistanMesaji("user", soru));
        _yaziyorSatiri = MesajEkle("Asistan yazıyor…", kullanici: false, soluk: true);

        try
        {
            var cevap = await _servis.SorAsync(_gecmis.ToList(), _panelAdi);
            if (_form.IsDisposed) return;

            YaziyorKaldir();
            _gecmis.Add(new AsistanMesaji("model", cevap));
            MesajEkle(cevap, kullanici: false);
        }
        catch (IsKuraliException ex)
        {
            if (!_form.IsDisposed) HataGoster(ex.Message);
        }
        catch (TaskCanceledException)
        {
            if (!_form.IsDisposed) HataGoster("Asistan zamanında yanıt veremedi. Lütfen sorunuzu tekrar yazın.");
        }
        catch (HttpRequestException)
        {
            if (!_form.IsDisposed) HataGoster("İnternet bağlantısı kurulamadı. Bağlantınızı kontrol edip tekrar deneyin.");
        }
        catch (Exception ex)
        {
            if (!_form.IsDisposed) HataGoster("Beklenmeyen bir hata oluştu: " + ex.Message);
        }
        finally
        {
            _bekliyor = false;
            if (!_form.IsDisposed)
            {
                _giris.Enabled = true;
                _gonder.Enabled = true;
                _giris.Focus();
            }
        }
    }

    private void HataGoster(string mesaj)
    {
        YaziyorKaldir();
        // Cevap alınamayan soru geçmişte kalmasın; kullanıcı tekrar yazınca düzgün gitsin.
        if (_gecmis.Count > 0 && _gecmis[^1].Rol == "user") _gecmis.RemoveAt(_gecmis.Count - 1);
        MesajEkle(mesaj, kullanici: false, hata: true);
    }

    private void YaziyorKaldir()
    {
        if (_yaziyorSatiri == null) return;
        _akis.Controls.Remove(_yaziyorSatiri);
        _yaziyorSatiri.Dispose();
        _yaziyorSatiri = null;
    }

    private int SatirGenisligi()
    {
        // Kaydırma çubuğu için her zaman yer ayır: çubuk sonradan çıksa bile yatay kaydırma oluşmaz.
        int genislik = _akis.Width - _akis.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 2;
        return Math.Max(genislik, 240);
    }

    private Panel MesajEkle(string metin, bool kullanici, bool hata = false, bool soluk = false)
    {
        var dolgu = new Padding(10, 7, 10, 7);
        var yazi = soluk ? SolukFont : YaziFontu;
        var olcu = TextRenderer.MeasureText(
            metin, yazi,
            new Size(BalonEnFazla - dolgu.Horizontal, int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);

        var etiket = new Label
        {
            Text = metin,
            Font = yazi,
            UseMnemonic = false,
            AutoSize = false,
            Padding = dolgu,
            // Biraz pay bırakılır: ölçüm ile çizim arasındaki küçük farklar metni kesmesin.
            Size = new Size(olcu.Width + dolgu.Horizontal + 8, olcu.Height + dolgu.Vertical + 8),
            ForeColor = hata ? Renkler.Kirmizi
                      : soluk ? Renkler.Gri
                      : kullanici ? Color.White
                      : Color.FromArgb(30, 41, 59),
            BackColor = hata ? Color.FromArgb(254, 226, 226)
                      : kullanici ? Renkler.Mavi
                      : Color.White
        };

        int satirGenisligi = SatirGenisligi();
        var satir = new Panel
        {
            Width = satirGenisligi,
            Height = etiket.Height,
            Margin = new Padding(0, 0, 0, 8),
            BackColor = Renkler.AcikGri
        };
        etiket.Location = new Point(kullanici ? satirGenisligi - etiket.Width : 0, 0);
        satir.Controls.Add(etiket);

        _akis.Controls.Add(satir);
        _akis.ScrollControlIntoView(satir);
        return satir;
    }
}

/// <summary>Sağ alttaki yuvarlak sohbet düğmesi: mavi daire üzerinde konuşma balonu çizimi.</summary>
internal sealed class YuvarlakDugme : Control
{
    private bool _ustunde;

    public YuvarlakDugme()
    {
        SetStyle(
            ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
        Cursor = Cursors.Hand;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        using var daire = new GraphicsPath();
        daire.AddEllipse(0, 0, Width, Height);
        Region = new Region(daire);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _ustunde = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _ustunde = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var zemin = _ustunde ? Renkler.Lacivert : Renkler.Mavi;
        using (var firca = new SolidBrush(zemin))
            g.FillEllipse(firca, 0, 0, Width - 1, Height - 1);

        float w = Width, h = Height;
        var balon = new RectangleF(w * 0.24f, h * 0.26f, w * 0.52f, h * 0.36f);
        float r = balon.Height * 0.35f;
        float d = r * 2;

        using var yol = new GraphicsPath();
        yol.AddArc(balon.X, balon.Y, d, d, 180, 90);
        yol.AddArc(balon.Right - d, balon.Y, d, d, 270, 90);
        yol.AddArc(balon.Right - d, balon.Bottom - d, d, d, 0, 90);
        yol.AddLine(balon.X + balon.Width * 0.62f, balon.Bottom, balon.X + balon.Width * 0.30f, balon.Bottom + h * 0.14f);
        yol.AddArc(balon.X, balon.Bottom - d, d, d, 90, 90);
        yol.CloseFigure();

        using (var beyaz = new SolidBrush(Color.White))
            g.FillPath(beyaz, yol);

        // Balonun içindeki üç nokta
        float nokta = h * 0.04f;
        float orta = balon.Y + balon.Height / 2f;
        using var noktaFircasi = new SolidBrush(zemin);
        foreach (var oran in new[] { 0.30f, 0.50f, 0.70f })
        {
            float x = balon.X + balon.Width * oran;
            g.FillEllipse(noktaFircasi, x - nokta, orta - nokta, nokta * 2, nokta * 2);
        }
    }
}
