using System.ComponentModel;
using StokTakipOtomasyonu.Helpers;
using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Services;

namespace StokTakipOtomasyonu
{
    public partial class FormRaporlar : Form
    {
        private readonly RaporService _raporService = new();

        public FormRaporlar()
        {
            InitializeComponent();
        }

        private void FormRaporlar_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            UIHelper.GridStille(dgvKritikStok);
            UIHelper.GridStille(dgvKategoriStok);
            UIHelper.GridStille(dgvCokSatanlar);
            VerileriYukle();
        }

        public void VerileriYukle()
        {
            try
            {
                var ozet = _raporService.OzetGetir();
                lblUrunCesidi.Text = ozet.ToplamUrunCesidi.ToString("N0");
                lblStokAdedi.Text = ozet.ToplamStokAdedi.ToString("N0");
                lblStokDegeri.Text = ozet.ToplamStokDegeri.ToString("C0");
                lblKritikStok.Text = ozet.KritikStokSayisi.ToString("N0");
                lblMusteriSayisi.Text = ozet.ToplamMusteriSayisi.ToString("N0");
                lblToplamCiro.Text = ozet.ToplamCiro.ToString("C0");
                lblBugunAyCiro.Text = $"Bu ay: {ozet.BuAykiCiro:C0}";

                var kritikler = _raporService.KritikStokUrunleriniGetir();
                dgvKritikStok.DataSource = kritikler;
                UIHelper.KolonGizle(dgvKritikStok,
                    nameof(Urun.Id), nameof(Urun.KategoriId), nameof(Urun.MarkaId),
                    nameof(Urun.Aciklama), nameof(Urun.OlusturmaTarihi),
                    nameof(Urun.KritikStoktaMi), nameof(Urun.ListeEtiketi), nameof(Urun.GarantiAy));
                UIHelper.KolonAyarla(dgvKritikStok, nameof(Urun.UrunKodu), "Ürün Kodu", agirlik: 14);
                UIHelper.KolonAyarla(dgvKritikStok, nameof(Urun.Ad), "Ürün Adı", agirlik: 28);
                UIHelper.KolonAyarla(dgvKritikStok, nameof(Urun.KategoriAdi), "Kategori", agirlik: 16);
                UIHelper.KolonAyarla(dgvKritikStok, nameof(Urun.MarkaAdi), "Marka", agirlik: 12);
                UIHelper.KolonAyarla(dgvKritikStok, nameof(Urun.EnerjiSinifi), "Enerji", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 8);
                UIHelper.KolonAyarla(dgvKritikStok, nameof(Urun.StokAdedi), "Mevcut", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 9);
                UIHelper.KolonAyarla(dgvKritikStok, nameof(Urun.KritikStok), "Eşik", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 8);
                UIHelper.KolonAyarla(dgvKritikStok, nameof(Urun.Fiyat), "Fiyat (₺)", format: "C2", hiza: DataGridViewContentAlignment.MiddleRight, agirlik: 14);
                UIHelper.KolonAyarla(dgvKritikStok, nameof(Urun.ToplamStokDegeri), "Değer", format: "C2", hiza: DataGridViewContentAlignment.MiddleRight, agirlik: 14);

                var katRapor = _raporService.KategoriBazliStokGetir();
                dgvKategoriStok.DataSource = katRapor;
                UIHelper.KolonAyarla(dgvKategoriStok, nameof(KategoriStokRaporu.KategoriAdi), "Kategori", agirlik: 35);
                UIHelper.KolonAyarla(dgvKategoriStok, nameof(KategoriStokRaporu.UrunCesidi), "Çeşit", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 16);
                UIHelper.KolonAyarla(dgvKategoriStok, nameof(KategoriStokRaporu.ToplamAdet), "Toplam Adet", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 20);
                UIHelper.KolonAyarla(dgvKategoriStok, nameof(KategoriStokRaporu.ToplamDeger), "Stok Değeri", format: "C2", hiza: DataGridViewContentAlignment.MiddleRight, agirlik: 29);

                var cokSatan = _raporService.EnCokSatanlariGetir(10);
                dgvCokSatanlar.DataSource = cokSatan;
                UIHelper.KolonAyarla(dgvCokSatanlar, nameof(CokSatanUrunRaporu.UrunKodu), "Kod", agirlik: 18);
                UIHelper.KolonAyarla(dgvCokSatanlar, nameof(CokSatanUrunRaporu.MarkaAdi), "Marka", agirlik: 16);
                UIHelper.KolonAyarla(dgvCokSatanlar, nameof(CokSatanUrunRaporu.UrunAdi), "Ürün Adı", agirlik: 32);
                UIHelper.KolonAyarla(dgvCokSatanlar, nameof(CokSatanUrunRaporu.ToplamSatilanAdet), "Satılan", hiza: DataGridViewContentAlignment.MiddleCenter, agirlik: 14);
                UIHelper.KolonAyarla(dgvCokSatanlar, nameof(CokSatanUrunRaporu.ToplamSatisTutari), "Toplam Tutar", format: "C2", hiza: DataGridViewContentAlignment.MiddleRight, agirlik: 22);
            }
            catch (Exception ex)
            {
                UIHelper.HataGoster($"Raporlar yüklenemedi: {ex.Message}");
            }
        }
    }
}
