using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Validators
{
    public class SatisValidator
    {
        private static readonly string[] GecerliOdemeTurleri =
            { "Nakit", "Kredi Kartı", "Taksitli Kredi Kartı", "Havale/EFT" };

        public ValidationResult Dogrula(Satis satis)
        {
            var sonuc = new ValidationResult();

            if (satis == null)
            {
                sonuc.HataEkle("Satış bilgisi boş olamaz.");
                return sonuc;
            }

            if (satis.UrunId <= 0)
                sonuc.HataEkle("Lütfen bir ürün seçiniz.");

            if (satis.MusteriId <= 0)
                sonuc.HataEkle("Lütfen bir müşteri seçiniz.");

            if (satis.Adet <= 0)
                sonuc.HataEkle("Satış adedi en az 1 olmalıdır.");
            else if (satis.Adet > 10000)
                sonuc.HataEkle("Tek seferde en fazla 10.000 adet satış girilebilir.");

            if (satis.BirimFiyat <= 0)
                sonuc.HataEkle("Birim fiyat 0'dan büyük olmalıdır.");

            if (string.IsNullOrWhiteSpace(satis.OdemeTuru) ||
                !GecerliOdemeTurleri.Contains(satis.OdemeTuru.Trim(), StringComparer.OrdinalIgnoreCase))
                sonuc.HataEkle("Geçerli bir ödeme türü seçiniz.");

            if (satis.SatisTarihi.Date > DateTime.Today.AddDays(1))
                sonuc.HataEkle("Satış tarihi gelecekte bir tarih olamaz.");

            if (!string.IsNullOrEmpty(satis.Notlar) && satis.Notlar.Trim().Length > 300)
                sonuc.HataEkle("Not alanı en fazla 300 karakter olabilir.");

            return sonuc;
        }
    }
}
