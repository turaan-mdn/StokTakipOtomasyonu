using System.ComponentModel;
using StokTakipOtomasyonu.Helpers;
using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Services;
using StokTakipOtomasyonu.Validators;

namespace StokTakipOtomasyonu
{
    public partial class FormUrunler : Form
    {
        private readonly UrunValidator _urunValidator = new();
        private readonly UrunService _urunService = new();
        private readonly KategoriService _kategoriService = new();
        private readonly MarkaService _markaService = new();

        private int _seciliUrunId;
        private bool _yukleniyor;

        public FormUrunler()
        {
            InitializeComponent();
            cmbEnerjiSinifi.SelectedItem = "A";
        }

        private void FormUrunler_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            UIHelper.GridStille(dgvUrunler);
            VerileriYukle();
        }

        private void Filtre_Changed(object sender, EventArgs e)
        {
            if (_yukleniyor || DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            ListeyiYukle();
        }

        private void BtnTemizle_Click(object sender, EventArgs e) => FormuTemizle();
        private void BtnStokArtir_Click(object sender, EventArgs e) => HizliStokDegistir(1);
        private void BtnStokAzalt_Click(object sender, EventArgs e) => HizliStokDegistir(-1);

        public void VerileriYukle()
        {
            try
            {
                _yukleniyor = true;
                var kategoriler = _kategoriService.TumunuGetir();
                var markalar = _markaService.TumunuGetir();

                cmbKategori.DataSource = null;
                cmbKategori.DataSource = new List<Kategori>(kategoriler);
                cmbKategori.DisplayMember = nameof(Kategori.Ad);
                cmbKategori.ValueMember = nameof(Kategori.Id);

                cmbMarka.DataSource = null;
                cmbMarka.DataSource = new List<Marka>(markalar);
                cmbMarka.DisplayMember = nameof(Marka.Ad);
                cmbMarka.ValueMember = nameof(Marka.Id);

                var filtreListesi = new List<Kategori> { new() { Id = 0, Ad = "Tüm Kategoriler" } };
                filtreListesi.AddRange(kategoriler);
                cmbFiltreKategori.DataSource = null;
                cmbFiltreKategori.DataSource = filtreListesi;
                cmbFiltreKategori.DisplayMember = nameof(Kategori.Ad);
                cmbFiltreKategori.ValueMember = nameof(Kategori.Id);
                _yukleniyor = false;

                ListeyiYukle();
            }
            catch (Exception ex)
            {
                _yukleniyor = false;
                UIHelper.HataGoster($"Ürün verileri yüklenemedi: {ex.Message}");
            }
        }

        private void ListeyiYukle()
        {
            try
            {
                int? katId = cmbFiltreKategori.SelectedValue is int id && id > 0 ? id : null;
                var urunler = _urunService.Filtrele(txtAra.Text, katId, chkKritikStok.Checked);
                dgvUrunler.DataSource = urunler;

                UIHelper.KolonGizle(dgvUrunler,
                    nameof(Urun.Id), nameof(Urun.KategoriId), nameof(Urun.MarkaId),
                    nameof(Urun.Aciklama), nameof(Urun.OlusturmaTarihi),
                    nameof(Urun.KritikStoktaMi), nameof(Urun.ListeEtiketi));

                UIHelper.KolonAyarla(dgvUrunler, nameof(Urun.UrunKodu), "Kod", agirlik: 13);
                UIHelper.KolonAyarla(dgvUrunler, nameof(Urun.Ad), "Ürün Adı", agirlik: 26);
                UIHelper.KolonAyarla(dgvUrunler, nameof(Urun.KategoriAdi), "Kategori", agirlik: 14);
                UIHelper.KolonAyarla(dgvUrunler, nameof(Urun.MarkaAdi), "Marka", agirlik: 11);
                UIHelper.KolonAyarla(dgvUrunler, nameof(Urun.EnerjiSinifi), "Enerji", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 7);
                UIHelper.KolonAyarla(dgvUrunler, nameof(Urun.Fiyat), "Fiyat (₺)", format: "C2", hiza: DataGridViewContentAlignment.MiddleRight, agirlik: 12);
                UIHelper.KolonAyarla(dgvUrunler, nameof(Urun.StokAdedi), "Stok", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 7);
                UIHelper.KolonAyarla(dgvUrunler, nameof(Urun.KritikStok), "Kritik", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 7);
                UIHelper.KolonAyarla(dgvUrunler, nameof(Urun.GarantiAy), "Garanti", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 7);
                UIHelper.KolonAyarla(dgvUrunler, nameof(Urun.ToplamStokDegeri), "Stok Değeri", format: "C2", hiza: DataGridViewContentAlignment.MiddleRight, agirlik: 13);

                lblKayitSayisi.Text = $"Toplam: {urunler.Count} kayıt";
            }
            catch (Exception ex)
            {
                UIHelper.HataGoster($"Ürün listesi yüklenemedi: {ex.Message}");
            }
        }

        private void DgvUrunler_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvUrunler.Rows[e.RowIndex].DataBoundItem is Urun u && u.KritikStoktaMi)
            {
                dgvUrunler.Rows[e.RowIndex].DefaultCellStyle.BackColor = UIHelper.WarningBg;
                dgvUrunler.Rows[e.RowIndex].DefaultCellStyle.ForeColor = UIHelper.WarningText;
            }
        }

        private void DgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvUrunler.Rows[e.RowIndex].DataBoundItem is Urun u)
            {
                _seciliUrunId = u.Id;
                txtUrunKodu.Text = u.UrunKodu;
                txtUrunAdi.Text = u.Ad;
                cmbKategori.SelectedValue = u.KategoriId;
                cmbMarka.SelectedValue = u.MarkaId;
                cmbEnerjiSinifi.SelectedItem = u.EnerjiSinifi;
                nudFiyat.Value = Math.Clamp(u.Fiyat, nudFiyat.Minimum, nudFiyat.Maximum);
                nudStok.Value = Math.Clamp(u.StokAdedi, (int)nudStok.Minimum, (int)nudStok.Maximum);
                nudKritikStok.Value = Math.Clamp(u.KritikStok, (int)nudKritikStok.Minimum, (int)nudKritikStok.Maximum);
                nudGaranti.Value = Math.Clamp(u.GarantiAy, (int)nudGaranti.Minimum, (int)nudGaranti.Maximum);
                txtAciklama.Text = u.Aciklama;
            }
        }

        private Urun FormdanModelOlustur() => new()
        {
            Id = _seciliUrunId,
            UrunKodu = txtUrunKodu.Text,
            Ad = txtUrunAdi.Text,
            KategoriId = cmbKategori.SelectedValue is int kId ? kId : 0,
            MarkaId = cmbMarka.SelectedValue is int mId ? mId : 0,
            EnerjiSinifi = cmbEnerjiSinifi.SelectedItem?.ToString() ?? string.Empty,
            Fiyat = nudFiyat.Value,
            StokAdedi = (int)nudStok.Value,
            KritikStok = (int)nudKritikStok.Value,
            GarantiAy = (int)nudGaranti.Value,
            Aciklama = txtAciklama.Text
        };

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            // Akış: Form -> Validator -> Service -> Repository -> Model
            var model = FormdanModelOlustur();
            model.Id = 0;

            var dogrulama = _urunValidator.Dogrula(model);
            if (!dogrulama.GecerliMi)
            {
                UIHelper.UyariGoster(dogrulama.HataMesaji);
                return;
            }

            var sonuc = _urunService.Ekle(model);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }

            UIHelper.BilgiGoster(sonuc.Mesaj);
            FormuTemizle();
            ListeyiYukle();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliUrunId <= 0)
            {
                UIHelper.UyariGoster("Lütfen tablodan güncellenecek bir ürün seçiniz.");
                return;
            }

            var model = FormdanModelOlustur();
            var dogrulama = _urunValidator.Dogrula(model);
            if (!dogrulama.GecerliMi)
            {
                UIHelper.UyariGoster(dogrulama.HataMesaji);
                return;
            }

            var sonuc = _urunService.Guncelle(model);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }

            UIHelper.BilgiGoster(sonuc.Mesaj);
            FormuTemizle();
            ListeyiYukle();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_seciliUrunId <= 0)
            {
                UIHelper.UyariGoster("Lütfen tablodan silinecek bir ürün seçiniz.");
                return;
            }

            if (!UIHelper.OnayAl($"'{txtUrunAdi.Text}' ürününü silmek istediğinize emin misiniz?"))
                return;

            var sonuc = _urunService.Sil(_seciliUrunId);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }

            UIHelper.BilgiGoster(sonuc.Mesaj);
            FormuTemizle();
            ListeyiYukle();
        }

        private void HizliStokDegistir(int fark)
        {
            if (_seciliUrunId <= 0)
            {
                UIHelper.UyariGoster("Stok güncellemek için önce listeden bir ürün seçiniz.");
                return;
            }

            var sonuc = _urunService.StokGuncelle(_seciliUrunId, fark);
            if (!sonuc.Basarili) { UIHelper.HataGoster(sonuc.Mesaj); return; }

            var guncel = _urunService.IdIleGetir(_seciliUrunId);
            if (guncel != null)
                nudStok.Value = Math.Clamp(guncel.StokAdedi, (int)nudStok.Minimum, (int)nudStok.Maximum);

            ListeyiYukle();
        }

        private void FormuTemizle()
        {
            _seciliUrunId = 0;
            txtUrunKodu.Clear();
            txtUrunAdi.Clear();
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            if (cmbMarka.Items.Count > 0) cmbMarka.SelectedIndex = 0;
            cmbEnerjiSinifi.SelectedItem = "A";
            nudFiyat.Value = 0;
            nudStok.Value = 0;
            nudKritikStok.Value = 5;
            nudGaranti.Value = 24;
            txtAciklama.Clear();
            dgvUrunler.ClearSelection();
        }
    }
}
