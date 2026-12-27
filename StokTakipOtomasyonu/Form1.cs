using System.ComponentModel;
using StokTakipOtomasyonu.Helpers;
using StokTakipOtomasyonu.Repositories;

namespace StokTakipOtomasyonu
{
    public partial class Form1 : Form
    {
        private readonly List<Button> _menuButonlari = new();
        private Button? _aktifButon;
        private Form? _aktifForm;
        private bool _dbBagli;

        public Form1()
        {
            InitializeComponent();

            _menuButonlari.AddRange(new[]
            {
                btnMenuRapor, btnMenuUrun, btnMenuTanim, btnMenuMusteri, btnMenuSatis
            });
            _aktifButon = btnMenuRapor;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            lblIcerikBilgi.Visible = false;
            VeritabaniBaslat();
            if (_dbBagli)
            {
                SayfaAc("rapor", btnMenuRapor);
            }
        }

        private void BtnMenuRapor_Click(object sender, EventArgs e) => SayfaAc("rapor", btnMenuRapor);
        private void BtnMenuUrun_Click(object sender, EventArgs e) => SayfaAc("urun", btnMenuUrun);
        private void BtnMenuTanim_Click(object sender, EventArgs e) => SayfaAc("tanim", btnMenuTanim);
        private void BtnMenuMusteri_Click(object sender, EventArgs e) => SayfaAc("musteri", btnMenuMusteri);
        private void BtnMenuSatis_Click(object sender, EventArgs e) => SayfaAc("satis", btnMenuSatis);
        private void BtnMysqlAyarlari_Click(object sender, EventArgs e) => BaglantiAyarlariAc();
        private void BtnBannerAyar_Click(object sender, EventArgs e) => BaglantiAyarlariAc();
        private void BtnYenile_Click(object sender, EventArgs e) => AktifSayfayiYenile();

        private void ButonVurgula(Button secili)
        {
            foreach (var b in _menuButonlari)
            {
                b.BackColor = UIHelper.SidebarBg;
                b.ForeColor = Color.FromArgb(203, 213, 225);
            }
            secili.BackColor = UIHelper.SidebarActive;
            secili.ForeColor = Color.White;
            _aktifButon = secili;
        }

        private void VeritabaniBaslat()
        {
            var (ok, mesaj) = Veritabani.VeritabaniniHazirla();
            _dbBagli = ok;

            if (ok)
            {
                lblDbDurum.Text = $"● MySQL Bağlı ({Veritabani.MevcutAyar.Database})";
                lblDbDurum.ForeColor = Color.FromArgb(74, 222, 128);
                pnlBaglantiUyari.Visible = false;
            }
            else
            {
                lblDbDurum.Text = "● Bağlantı Kurulamadı";
                lblDbDurum.ForeColor = Color.FromArgb(248, 113, 113);
                lblBaglantiUyari.Text = mesaj;
                pnlBaglantiUyari.Visible = true;
            }
        }

        private void BaglantiAyarlariAc()
        {
            using var dlg = new FormBaglantiAyarlari();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                VeritabaniBaslat();
                if (_dbBagli)
                {
                    if (_aktifForm == null)
                        SayfaAc("rapor", btnMenuRapor);
                    else
                        AktifSayfayiYenile();
                }
            }
        }

        private void SayfaAc(string sayfaKodu, Button menuButon)
        {
            ButonVurgula(menuButon);

            if (!_dbBagli)
            {
                pnlBaglantiUyari.Visible = true;
                return;
            }

            if (_aktifForm != null)
            {
                pnlIcerik.Controls.Remove(_aktifForm);
                _aktifForm.Dispose();
                _aktifForm = null;
            }

            Form yeniForm;
            switch (sayfaKodu)
            {
                case "urun":
                    lblSayfaBaslik.Text = "Ürün & Stok Yönetimi";
                    lblSayfaAlt.Text = "Ürün kayıt, güncelleme, silme, arama ve hızlı stok işlemleri";
                    yeniForm = new FormUrunler();
                    break;
                case "tanim":
                    lblSayfaBaslik.Text = "Kategori & Marka Yönetimi";
                    lblSayfaAlt.Text = "Beyaz eşya kategorilerini ve markalarını yönetin";
                    yeniForm = new FormTanimlamalar();
                    break;
                case "musteri":
                    lblSayfaBaslik.Text = "Müşteri Yönetimi";
                    lblSayfaAlt.Text = "Müşteri kayıt, güncelleme, silme ve iletişim bilgileri";
                    yeniForm = new FormMusteriler();
                    break;
                case "satis":
                    lblSayfaBaslik.Text = "Satış İşlemleri";
                    lblSayfaAlt.Text = "Otomatik stok düşümü ve iade destekli satış yönetimi";
                    yeniForm = new FormSatis();
                    break;
                default:
                    lblSayfaBaslik.Text = "Gösterge Paneli & Raporlar";
                    lblSayfaAlt.Text = "Anlık stok özeti, kritik uyarılar ve satış analizleri";
                    yeniForm = new FormRaporlar();
                    break;
            }

            yeniForm.TopLevel = false;
            yeniForm.FormBorderStyle = FormBorderStyle.None;
            yeniForm.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(yeniForm);
            yeniForm.Show();
            _aktifForm = yeniForm;
        }

        private void AktifSayfayiYenile()
        {
            if (!_dbBagli)
            {
                VeritabaniBaslat();
                if (!_dbBagli) return;
            }

            switch (_aktifForm)
            {
                case FormRaporlar r: r.VerileriYukle(); break;
                case FormUrunler u: u.VerileriYukle(); break;
                case FormTanimlamalar t: t.VerileriYukle(); break;
                case FormMusteriler m: m.ListeyiYukle(); break;
                case FormSatis s: s.VerileriYukle(); break;
                default:
                    if (_aktifButon != null) SayfaAc("rapor", _aktifButon);
                    break;
            }
        }
    }
}
