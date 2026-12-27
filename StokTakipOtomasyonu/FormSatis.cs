using System.ComponentModel;
using StokTakipOtomasyonu.Helpers;
using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Services;
using StokTakipOtomasyonu.Validators;

namespace StokTakipOtomasyonu
{
    public partial class FormSatis : Form
    {
        private readonly SatisValidator _satisValidator = new();
        private readonly SatisService _satisService = new();
        private readonly UrunService _urunService = new();
        private readonly MusteriService _musteriService = new();

        private int _seciliSatisId;
        private bool _fiyatElleDegistirildi;
        private bool _yukleniyor;

        public FormSatis()
        {
            InitializeComponent();
            cmbOdemeTuru.SelectedIndex = 0;
        }

        private void FormSatis_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            _yukleniyor = true;
            dtpBaslangic.Value = DateTime.Today.AddDays(-30);
            dtpBitis.Value = DateTime.Today;
            _yukleniyor = false;

            UIHelper.GridStille(dgvSatislar);
            VerileriYukle();
        }

        private void NudAdet_ValueChanged(object sender, EventArgs e) => ToplamiGuncelle();

        private void NudBirimFiyat_ValueChanged(object sender, EventArgs e)
        {
            _fiyatElleDegistirildi = true;
            ToplamiGuncelle();
        }

        private void ChkTarihFiltre_CheckedChanged(object sender, EventArgs e)
        {
            dtpBaslangic.Enabled = chkTarihFiltre.Checked;
            dtpBitis.Enabled = chkTarihFiltre.Checked;
            if (!_yukleniyor && !DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                ListeyiYukle();
        }

        private void Filtre_Changed(object sender, EventArgs e)
        {
            if (_yukleniyor || DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            ListeyiYukle();
        }

        private void BtnTemizle_Click(object sender, EventArgs e) => FormuTemizle();

        public void VerileriYukle()
        {
            try
            {
                _yukleniyor = true;
                var urunler = _urunService.TumunuGetir();
                var musteriler = _musteriService.TumunuGetir();

                _fiyatElleDegistirildi = false;
                cmbUrun.DataSource = null;
                cmbUrun.DataSource = urunler;
                cmbUrun.DisplayMember = nameof(Urun.ListeEtiketi);
                cmbUrun.ValueMember = nameof(Urun.Id);

                cmbMusteri.DataSource = null;
                cmbMusteri.DataSource = musteriler;
                cmbMusteri.DisplayMember = nameof(Musteri.AdSoyad);
                cmbMusteri.ValueMember = nameof(Musteri.Id);
                _yukleniyor = false;

                CmbUrun_SelectedIndexChanged(this, EventArgs.Empty);
                ListeyiYukle();
            }
            catch (Exception ex)
            {
                _yukleniyor = false;
                UIHelper.HataGoster($"Satış verileri yüklenemedi: {ex.Message}");
            }
        }

        private void ListeyiYukle()
        {
            try
            {
                DateTime? bas = chkTarihFiltre.Checked ? dtpBaslangic.Value.Date : null;
                DateTime? bit = chkTarihFiltre.Checked ? dtpBitis.Value.Date : null;
                var satislar = _satisService.Filtrele(txtAra.Text, bas, bit);

                dgvSatislar.DataSource = satislar;
                UIHelper.KolonGizle(dgvSatislar, nameof(Satis.UrunId), nameof(Satis.MusteriId), nameof(Satis.Notlar));

                UIHelper.KolonAyarla(dgvSatislar, nameof(Satis.Id), "No", agirlik: 7);
                UIHelper.KolonAyarla(dgvSatislar, nameof(Satis.UrunKodu), "Kod", agirlik: 12);
                UIHelper.KolonAyarla(dgvSatislar, nameof(Satis.MarkaAdi), "Marka", agirlik: 10);
                UIHelper.KolonAyarla(dgvSatislar, nameof(Satis.UrunAdi), "Ürün", agirlik: 23);
                UIHelper.KolonAyarla(dgvSatislar, nameof(Satis.MusteriAdi), "Müşteri", agirlik: 16);
                UIHelper.KolonAyarla(dgvSatislar, nameof(Satis.Adet), "Adet", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 7);
                UIHelper.KolonAyarla(dgvSatislar, nameof(Satis.BirimFiyat), "Birim Fiyat", format: "C2", hiza: DataGridViewContentAlignment.MiddleRight, agirlik: 12);
                UIHelper.KolonAyarla(dgvSatislar, nameof(Satis.ToplamTutar), "Toplam", format: "C2", hiza: DataGridViewContentAlignment.MiddleRight, agirlik: 13);
                UIHelper.KolonAyarla(dgvSatislar, nameof(Satis.OdemeTuru), "Ödeme", agirlik: 13);
                UIHelper.KolonAyarla(dgvSatislar, nameof(Satis.SatisTarihi), "Tarih", format: "dd.MM.yyyy", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 11);

                var ciro = satislar.Sum(s => s.ToplamTutar);
                lblOzet.Text = $"{satislar.Count} satış | {ciro:C2}";
            }
            catch (Exception ex)
            {
                UIHelper.HataGoster($"Satış listesi yüklenemedi: {ex.Message}");
            }
        }

        private void CmbUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor || DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            if (cmbUrun.SelectedItem is Urun u)
            {
                lblStokBilgi.Text = $"Mevcut Stok: {u.StokAdedi} adet" + (u.KritikStoktaMi ? " (Kritik!)" : "");
                lblStokBilgi.ForeColor = u.KritikStoktaMi ? UIHelper.DangerRed : UIHelper.AccentBlue;

                if (_seciliSatisId == 0 && !_fiyatElleDegistirildi)
                {
                    nudBirimFiyat.Value = Math.Clamp(u.Fiyat, nudBirimFiyat.Minimum, nudBirimFiyat.Maximum);
                    _fiyatElleDegistirildi = false;
                }
                ToplamiGuncelle();
            }
            else
            {
                lblStokBilgi.Text = "Ürün seçilmedi";
            }
        }

        private void ToplamiGuncelle()
        {
            var toplam = nudAdet.Value * nudBirimFiyat.Value;
            lblToplamTutar.Text = $"{toplam:C2}";
        }

        private void DgvSatislar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvSatislar.Rows[e.RowIndex].DataBoundItem is Satis s)
            {
                _seciliSatisId = s.Id;
                _fiyatElleDegistirildi = true;
                cmbUrun.SelectedValue = s.UrunId;
                cmbMusteri.SelectedValue = s.MusteriId;
                nudAdet.Value = Math.Clamp(s.Adet, (int)nudAdet.Minimum, (int)nudAdet.Maximum);
                nudBirimFiyat.Value = Math.Clamp(s.BirimFiyat, nudBirimFiyat.Minimum, nudBirimFiyat.Maximum);
                cmbOdemeTuru.SelectedItem = s.OdemeTuru;
                dtpTarih.Value = s.SatisTarihi < dtpTarih.MinDate ? DateTime.Today : s.SatisTarihi;
                txtNotlar.Text = s.Notlar;
                ToplamiGuncelle();
            }
        }

        private Satis FormdanModelOlustur() => new()
        {
            Id = _seciliSatisId,
            UrunId = cmbUrun.SelectedValue is int uId ? uId : 0,
            MusteriId = cmbMusteri.SelectedValue is int mId ? mId : 0,
            Adet = (int)nudAdet.Value,
            BirimFiyat = nudBirimFiyat.Value,
            ToplamTutar = nudAdet.Value * nudBirimFiyat.Value,
            OdemeTuru = cmbOdemeTuru.SelectedItem?.ToString() ?? "Nakit",
            SatisTarihi = dtpTarih.Value,
            Notlar = txtNotlar.Text
        };

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;  
            // Akış: Form -> Validator -> Service -> Repository -> Model
            var model = FormdanModelOlustur();
            model.Id = 0;

            var dogrulama = _satisValidator.Dogrula(model);
            if (!dogrulama.GecerliMi)
            {
                UIHelper.UyariGoster(dogrulama.HataMesaji);
                return;
            }

            var sonuc = _satisService.Ekle(model);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }

            UIHelper.BilgiGoster(sonuc.Mesaj);
            FormuTemizle();
            VerileriYukle();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliSatisId <= 0)
            {
                UIHelper.UyariGoster("Lütfen tablodan güncellenecek bir satış kaydı seçiniz.");
                return;
            }

            var model = FormdanModelOlustur();
            var dogrulama = _satisValidator.Dogrula(model);
            if (!dogrulama.GecerliMi)
            {
                UIHelper.UyariGoster(dogrulama.HataMesaji);
                return;
            }

            var sonuc = _satisService.Guncelle(model);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }

            UIHelper.BilgiGoster(sonuc.Mesaj);
            FormuTemizle();
            VerileriYukle();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_seciliSatisId <= 0)
            {
                UIHelper.UyariGoster("Lütfen tablodan iptal edilecek / silinecek bir satış kaydı seçiniz.");
                return;
            }

            if (!UIHelper.OnayAl("Bu satış kaydını silmek istediğinize emin misiniz?\nÜrün adedi stoğa otomatik olarak geri eklenecektir.", "Satış İptal Onayı"))
                return;

            var sonuc = _satisService.Sil(_seciliSatisId);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }

            UIHelper.BilgiGoster(sonuc.Mesaj);
            FormuTemizle();
            VerileriYukle();
        }

        private void FormuTemizle()
        {
            _seciliSatisId = 0;
            _fiyatElleDegistirildi = false;
            nudAdet.Value = 1;
            cmbOdemeTuru.SelectedIndex = 0;
            dtpTarih.Value = DateTime.Today;
            txtNotlar.Clear();
            dgvSatislar.ClearSelection();
            if (cmbUrun.SelectedItem is Urun u)
            {
                nudBirimFiyat.Value = Math.Clamp(u.Fiyat, nudBirimFiyat.Minimum, nudBirimFiyat.Maximum);
                _fiyatElleDegistirildi = false;
            }
            ToplamiGuncelle();
        }
    }
}
