using System.Text.RegularExpressions;
using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Validators
{
    public class UrunValidator
    {
        private static readonly string[] GecerliEnerjiSiniflari =
            { "A+++", "A++", "A+", "A", "B", "C", "D", "E", "F", "G" };

        public ValidationResult Dogrula(Urun urun)
        {
            var sonuc = new ValidationResult();

            if (urun == null)
            {
                sonuc.HataEkle("Ürün bilgisi boş olamaz.");
                return sonuc;
            }

            if (string.IsNullOrWhiteSpace(urun.UrunKodu))
                sonuc.HataEkle("Ürün kodu zorunludur.");
            else if (urun.UrunKodu.Trim().Length < 3 || urun.UrunKodu.Trim().Length > 50)
                sonuc.HataEkle("Ürün kodu 3 ile 50 karakter arasında olmalıdır.");
            else if (!Regex.IsMatch(urun.UrunKodu.Trim(), @"^[A-Za-z0-9\-_]+$"))
                sonuc.HataEkle("Ürün kodu yalnızca harf, rakam, tire (-) ve alt çizgi (_) içerebilir.");

            if (string.IsNullOrWhiteSpace(urun.Ad))
                sonuc.HataEkle("Ürün adı zorunludur.");
            else if (urun.Ad.Trim().Length < 2 || urun.Ad.Trim().Length > 150)
                sonuc.HataEkle("Ürün adı 2 ile 150 karakter arasında olmalıdır.");

            if (urun.KategoriId <= 0)
                sonuc.HataEkle("Lütfen bir kategori seçiniz.");

            if (urun.MarkaId <= 0)
                sonuc.HataEkle("Lütfen bir marka seçiniz.");

            if (string.IsNullOrWhiteSpace(urun.EnerjiSinifi) ||
                !GecerliEnerjiSiniflari.Contains(urun.EnerjiSinifi.Trim(), StringComparer.OrdinalIgnoreCase))
                sonuc.HataEkle("Geçerli bir enerji sınıfı seçiniz (A+++ .. G).");

            if (urun.Fiyat <= 0)
                sonuc.HataEkle("Ürün fiyatı 0'dan büyük olmalıdır.");
            else if (urun.Fiyat > 10_000_000m)
                sonuc.HataEkle("Ürün fiyatı çok yüksek görünüyor (en fazla 10.000.000 TL).");

            if (urun.StokAdedi < 0)
                sonuc.HataEkle("Stok adedi negatif olamaz.");

            if (urun.KritikStok < 0)
                sonuc.HataEkle("Kritik stok seviyesi negatif olamaz.");

            if (urun.GarantiAy < 0 || urun.GarantiAy > 120)
                sonuc.HataEkle("Garanti süresi 0 ile 120 ay arasında olmalıdır.");

            if (!string.IsNullOrEmpty(urun.Aciklama) && urun.Aciklama.Trim().Length > 500)
                sonuc.HataEkle("Açıklama en fazla 500 karakter olabilir.");

            return sonuc;
        }
    }
}
