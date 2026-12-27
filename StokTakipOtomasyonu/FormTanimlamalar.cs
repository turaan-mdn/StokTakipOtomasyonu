using System.ComponentModel;
using StokTakipOtomasyonu.Helpers;
using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Services;
using StokTakipOtomasyonu.Validators;

namespace StokTakipOtomasyonu
{
    public partial class FormTanimlamalar : Form
    {
        private readonly KategoriValidator _kategoriValidator = new();
        private readonly KategoriService _kategoriService = new();
        private readonly MarkaValidator _markaValidator = new();
        private readonly MarkaService _markaService = new();

        private int _seciliKategoriId;
        private int _seciliMarkaId;

        public FormTanimlamalar()
        {
            InitializeComponent();
        }

        private void FormTanimlamalar_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            UIHelper.GridStille(dgvKategoriler);
            UIHelper.GridStille(dgvMarkalar);
            VerileriYukle();
        }

        private void BtnKatTemizle_Click(object sender, EventArgs e) => KategoriTemizle();
        private void BtnMarkaTemizle_Click(object sender, EventArgs e) => MarkaTemizle();

        public void VerileriYukle()
        {
            try
            {
                var kategoriler = _kategoriService.TumunuGetir();
                dgvKategoriler.DataSource = kategoriler;
                UIHelper.KolonAyarla(dgvKategoriler, nameof(Kategori.Id), "ID", agirlik: 18);
                UIHelper.KolonAyarla(dgvKategoriler, nameof(Kategori.Ad), "Kategori Adı", agirlik: 38);
                UIHelper.KolonAyarla(dgvKategoriler, nameof(Kategori.Aciklama), "Açıklama", agirlik: 44);
                UIHelper.KolonGizle(dgvKategoriler, nameof(Kategori.OlusturmaTarihi));

                var markalar = _markaService.TumunuGetir();
                dgvMarkalar.DataSource = markalar;
                UIHelper.KolonAyarla(dgvMarkalar, nameof(Marka.Id), "ID", agirlik: 18);
                UIHelper.KolonAyarla(dgvMarkalar, nameof(Marka.Ad), "Marka Adı", agirlik: 42);
                UIHelper.KolonAyarla(dgvMarkalar, nameof(Marka.Ulke), "Ülke", agirlik: 40);
                UIHelper.KolonGizle(dgvMarkalar, nameof(Marka.OlusturmaTarihi));
            }
            catch (Exception ex)
            {
                UIHelper.HataGoster($"Tanımlamalar yüklenemedi: {ex.Message}");
            }
        }

        private void DgvKategoriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvKategoriler.Rows[e.RowIndex].DataBoundItem is Kategori k)
            {
                _seciliKategoriId = k.Id;
                txtKategoriAd.Text = k.Ad;
                txtKategoriAciklama.Text = k.Aciklama;
            }
        }

        private void DgvMarkalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvMarkalar.Rows[e.RowIndex].DataBoundItem is Marka m)
            {
                _seciliMarkaId = m.Id;
                txtMarkaAd.Text = m.Ad;
                txtMarkaUlke.Text = m.Ulke;
            }
        }

        private void BtnKategoriKaydet_Click(object sender, EventArgs e)
        {
            // Akış: Form -> Validator -> Service -> Repository -> Model
            var model = new Kategori { Ad = txtKategoriAd.Text, Aciklama = txtKategoriAciklama.Text };
            var dogrulama = _kategoriValidator.Dogrula(model);
            if (!dogrulama.GecerliMi)
            {
                UIHelper.UyariGoster(dogrulama.HataMesaji);
                return;
            }

            var sonuc = _kategoriService.Ekle(model);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }
            UIHelper.BilgiGoster(sonuc.Mesaj);
            KategoriTemizle();
            VerileriYukle();
        }

        private void BtnKategoriGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliKategoriId <= 0) { UIHelper.UyariGoster("Lütfen listeden güncellenecek bir kategori seçiniz."); return; }

            var model = new Kategori { Id = _seciliKategoriId, Ad = txtKategoriAd.Text, Aciklama = txtKategoriAciklama.Text };
            var dogrulama = _kategoriValidator.Dogrula(model);
            if (!dogrulama.GecerliMi)
            {
                UIHelper.UyariGoster(dogrulama.HataMesaji);
                return;
            }

            var sonuc = _kategoriService.Guncelle(model);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }
            UIHelper.BilgiGoster(sonuc.Mesaj);
            KategoriTemizle();
            VerileriYukle();
        }

        private void BtnKategoriSil_Click(object sender, EventArgs e)
        {
            if (_seciliKategoriId <= 0) { UIHelper.UyariGoster("Lütfen listeden silinecek bir kategori seçiniz."); return; }
            if (!UIHelper.OnayAl($"'{txtKategoriAd.Text}' kategorisini silmek istediğinize emin misiniz?")) return;

            var sonuc = _kategoriService.Sil(_seciliKategoriId);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }
            UIHelper.BilgiGoster(sonuc.Mesaj);
            KategoriTemizle();
            VerileriYukle();
        }

        private void BtnMarkaKaydet_Click(object sender, EventArgs e)
        {
            var model = new Marka { Ad = txtMarkaAd.Text, Ulke = txtMarkaUlke.Text };
            var dogrulama = _markaValidator.Dogrula(model);
            if (!dogrulama.GecerliMi)
            {
                UIHelper.UyariGoster(dogrulama.HataMesaji);
                return;
            }

            var sonuc = _markaService.Ekle(model);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }
            UIHelper.BilgiGoster(sonuc.Mesaj);
            MarkaTemizle();
            VerileriYukle();
        }

        private void BtnMarkaGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliMarkaId <= 0) { UIHelper.UyariGoster("Lütfen listeden güncellenecek bir marka seçiniz."); return; }

            var model = new Marka { Id = _seciliMarkaId, Ad = txtMarkaAd.Text, Ulke = txtMarkaUlke.Text };
            var dogrulama = _markaValidator.Dogrula(model);
            if (!dogrulama.GecerliMi)
            {
                UIHelper.UyariGoster(dogrulama.HataMesaji);
                return;
            }

            var sonuc = _markaService.Guncelle(model);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }
            UIHelper.BilgiGoster(sonuc.Mesaj);
            MarkaTemizle();
            VerileriYukle();
        }

        private void BtnMarkaSil_Click(object sender, EventArgs e)
        {
            if (_seciliMarkaId <= 0) { UIHelper.UyariGoster("Lütfen listeden silinecek bir marka seçiniz."); return; }
            if (!UIHelper.OnayAl($"'{txtMarkaAd.Text}' markasını silmek istediğinize emin misiniz?")) return;

            var sonuc = _markaService.Sil(_seciliMarkaId);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }
            UIHelper.BilgiGoster(sonuc.Mesaj);
            MarkaTemizle();
            VerileriYukle();
        }

        private void KategoriTemizle()
        {
            _seciliKategoriId = 0;
            txtKategoriAd.Clear();
            txtKategoriAciklama.Clear();
            dgvKategoriler.ClearSelection();
        }

        private void MarkaTemizle()
        {
            _seciliMarkaId = 0;
            txtMarkaAd.Clear();
            txtMarkaUlke.Clear();
            dgvMarkalar.ClearSelection();
        }
    }
}
