using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Validators
{
    public class MarkaValidator
    {
        public ValidationResult Dogrula(Marka marka)
        {
            var sonuc = new ValidationResult();

            if (marka == null)
            {
                sonuc.HataEkle("Marka bilgisi boş olamaz.");
                return sonuc;
            }

            if (string.IsNullOrWhiteSpace(marka.Ad))
                sonuc.HataEkle("Marka adı zorunludur.");
            else if (marka.Ad.Trim().Length < 2)
                sonuc.HataEkle("Marka adı en az 2 karakter olmalıdır.");
            else if (marka.Ad.Trim().Length > 100)
                sonuc.HataEkle("Marka adı en fazla 100 karakter olabilir.");

            if (!string.IsNullOrEmpty(marka.Ulke) && marka.Ulke.Trim().Length > 80)
                sonuc.HataEkle("Ülke adı en fazla 80 karakter olabilir.");

            return sonuc;
        }
    }
}
