using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using SaglikKapinda.Business.Services;
using SaglikKapinda.UI;
using SaglikKapinda.UI.Forms;

ApplicationConfiguration.Initialize();
WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5f);
UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

#if DEBUG
// Geliştirme sırasında her role bir demo hesabı hazırla
try
{
    using var db = VeritabaniFabrikasi.Olustur();
    new DemoVeriYukleyici(db).YukleAsync().GetAwaiter().GetResult();
}
catch (Exception ex)
{
    XtraMessageBox.Show(
        "Veritabanına bağlanılamadı.\n\n• Docker'da saglikkapinda-db çalışıyor mu?\n• SAGLIKKAPINDA_DB ortam değişkeni tanımlı mı?\n\nDetay: " + ex.Message,
        "SağlıkKapında", MessageBoxButtons.OK, MessageBoxIcon.Error);
    return;
}
#endif

// Giriş → panel → çıkış yapılırsa tekrar giriş ekranı
while (true)
{
    Oturum.YenidenGiris = false;

    using var giris = new GirisForm();
    if (giris.ShowDialog() != DialogResult.OK || Oturum.Aktif == null)
        break;

    using var panel = PanelFabrikasi.Olustur(Oturum.Aktif);
    Application.Run(panel);

    if (!Oturum.YenidenGiris)
        break;
}
