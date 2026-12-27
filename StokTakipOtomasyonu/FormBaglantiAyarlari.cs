using System.ComponentModel;
using StokTakipOtomasyonu.Helpers;
using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Repositories;

namespace StokTakipOtomasyonu
{
    public partial class FormBaglantiAyarlari : Form
    {
        public FormBaglantiAyarlari()
        {
            InitializeComponent();
        }

        private void FormBaglantiAyarlari_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            MevcutAyarlariDoldur();
        }

        private void MevcutAyarlariDoldur()
        {
            var cfg = Veritabani.MevcutAyar;
            txtServer.Text = cfg.Server;
            nudPort.Value = Math.Clamp(cfg.Port, 1u, 65535u);
            txtDatabase.Text = cfg.Database;
            txtUserId.Text = cfg.UserId;
            txtPassword.Text = cfg.Password;
        }

        private DbConfig FormdanConfigAl() => new()
        {
            Server = txtServer.Text.Trim(),
            Port = (uint)nudPort.Value,
            Database = txtDatabase.Text.Trim(),
            UserId = txtUserId.Text.Trim(),
            Password = txtPassword.Text
        };

        private void BtnTest_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            var (basarili, mesaj) = Veritabani.BaglantiyiTestEt(FormdanConfigAl());
            Cursor = Cursors.Default;

            lblDurum.ForeColor = basarili ? UIHelper.SuccessGreen : UIHelper.DangerRed;
            lblDurum.Text = basarili ? "Bağlantı başarılı!" : "Bağlantı başarısız.";

            if (basarili) UIHelper.BilgiGoster(mesaj, "Bağlantı Testi");
            else UIHelper.HataGoster(mesaj, "Bağlantı Hatası");
        }

        private void BtnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            var cfg = FormdanConfigAl();
            if (string.IsNullOrWhiteSpace(cfg.Server) || string.IsNullOrWhiteSpace(cfg.Database) || string.IsNullOrWhiteSpace(cfg.UserId))
            {
                UIHelper.UyariGoster("Sunucu, veritabanı adı ve kullanıcı adı boş bırakılamaz.");
                return;
            }

            Cursor = Cursors.WaitCursor;
            var (testOk, testMsg) = Veritabani.BaglantiyiTestEt(cfg);
            if (!testOk)
            {
                Cursor = Cursors.Default;
                UIHelper.HataGoster(testMsg, "Bağlantı Hatası");
                return;
            }

            Veritabani.AyarlariKaydet(cfg);
            var (hazirOk, hazirMsg) = Veritabani.VeritabaniniHazirla();
            Cursor = Cursors.Default;

            if (!hazirOk)
            {
                UIHelper.HataGoster(hazirMsg, "Veritabanı Hazırlama Hatası");
                return;
            }

            UIHelper.BilgiGoster("MySQL bağlantısı kaydedildi ve tablolar başarıyla hazırlandı.", "Başarılı");
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
