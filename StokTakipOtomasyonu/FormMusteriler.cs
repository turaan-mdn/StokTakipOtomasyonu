using System.ComponentModel;
using StokTakipOtomasyonu.Helpers;
using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Services;
using StokTakipOtomasyonu.Validators;

namespace StokTakipOtomasyonu
{
    public partial class FormMusteriler : Form
    {
        private readonly MusteriValidator _musteriValidator = new();
        private readonly MusteriService _musteriService = new();

        private int _seciliMusteriId;

        public FormMusteriler()
        {
            InitializeComponent();
        }

        private void FormMusteriler_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            UIHelper.GridStille(dgvMusteriler);
            ListeyiYukle();
        }

        private void TxtAra_TextChanged(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            ListeyiYukle();
        }

        private void BtnTemizle_Click(object sender, EventArgs e) => FormuTemizle();

        public void ListeyiYukle()
        {
            try
            {
                var musteriler = _musteriService.Ara(txtAra.Text);
                dgvMusteriler.DataSource = musteriler;

                UIHelper.KolonAyarla(dgvMusteriler, nameof(Musteri.Id), "ID", agirlik: 10);
                UIHelper.KolonAyarla(dgvMusteriler, nameof(Musteri.AdSoyad), "Ad Soyad", agirlik: 24);
                UIHelper.KolonAyarla(dgvMusteriler, nameof(Musteri.Telefon), "Telefon", agirlik: 18);
                UIHelper.KolonAyarla(dgvMusteriler, nameof(Musteri.Email), "E-posta", agirlik: 22);
                UIHelper.KolonAyarla(dgvMusteriler, nameof(Musteri.Adres), "Adres", agirlik: 26);
                UIHelper.KolonAyarla(dgvMusteriler, nameof(Musteri.OlusturmaTarihi), "Kayıt Tarihi", format: "dd.MM.yyyy", agirlik: 14);

                lblKayitSayisi.Text = $"Toplam: {musteriler.Count} kayıt";
            }
            catch (Exception ex)
            {
                UIHelper.HataGoster($"Müşteri listesi yüklenemedi: {ex.Message}");
            }
        }

        private void DgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvMusteriler.Rows[e.RowIndex].DataBoundItem is Musteri m)
            {
                _seciliMusteriId = m.Id;
                txtAdSoyad.Text = m.AdSoyad;
                txtTelefon.Text = m.Telefon;
                txtEmail.Text = m.Email;
                txtAdres.Text = m.Adres;
            }
        }

        private Musteri FormdanModelOlustur() => new()
        {
            Id = _seciliMusteriId,
            AdSoyad = txtAdSoyad.Text,
            Telefon = txtTelefon.Text,
            Email = txtEmail.Text,
            Adres = txtAdres.Text
        };

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            // Akış: Form -> Validator -> Service -> Repository -> Model
            var model = FormdanModelOlustur();
            model.Id = 0;

            var dogrulama = _musteriValidator.Dogrula(model);
            if (!dogrulama.GecerliMi)
            {
                UIHelper.UyariGoster(dogrulama.HataMesaji);
                return;
            }

            var sonuc = _musteriService.Ekle(model);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }

            UIHelper.BilgiGoster(sonuc.Mesaj);
            FormuTemizle();
            ListeyiYukle();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliMusteriId <= 0)
            {
                UIHelper.UyariGoster("Lütfen tablodan güncellenecek bir müşteri seçiniz.");
                return;
            }

            var model = FormdanModelOlustur();
            var dogrulama = _musteriValidator.Dogrula(model);
            if (!dogrulama.GecerliMi)
            {
                UIHelper.UyariGoster(dogrulama.HataMesaji);
                return;
            }

            var sonuc = _musteriService.Guncelle(model);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }

            UIHelper.BilgiGoster(sonuc.Mesaj);
            FormuTemizle();
            ListeyiYukle();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_seciliMusteriId <= 0)
            {
                UIHelper.UyariGoster("Lütfen tablodan silinecek bir müşteri seçiniz.");
                return;
            }

            if (!UIHelper.OnayAl($"'{txtAdSoyad.Text}' adlı müşteriyi silmek istediğinize emin misiniz?"))
                return;

            var sonuc = _musteriService.Sil(_seciliMusteriId);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }

            UIHelper.BilgiGoster(sonuc.Mesaj);
            FormuTemizle();
            ListeyiYukle();
        }

        private void FormuTemizle()
        {
            _seciliMusteriId = 0;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            txtAdres.Clear();
            dgvMusteriler.ClearSelection();
        }
    }
}
