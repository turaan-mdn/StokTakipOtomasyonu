using System.Text.RegularExpressions;
using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Validators
{
    public class MusteriValidator
    {
        public ValidationResult Dogrula(Musteri musteri)
        {
            var sonuc = new ValidationResult();

            if (musteri == null)
            {
                sonuc.HataEkle("Müşteri bilgisi boş olamaz.");
                return sonuc;
            }

            if (string.IsNullOrWhiteSpace(musteri.AdSoyad))
                sonuc.HataEkle("Ad soyad alanı zorunludur.");
            else if (musteri.AdSoyad.Trim().Length < 3 || musteri.AdSoyad.Trim().Length > 120)
                sonuc.HataEkle("Ad soyad 3 ile 120 karakter arasında olmalıdır.");

            if (string.IsNullOrWhiteSpace(musteri.Telefon))
                sonuc.HataEkle("Telefon numarası zorunludur.");
            else
            {
                var rakamlar = Regex.Replace(musteri.Telefon, @"\D", "");
                if (rakamlar.Length < 10 || rakamlar.Length > 15)
                    sonuc.HataEkle("Telefon numarası en az 10, en fazla 15 rakam içermelidir.");
            }

            if (!string.IsNullOrWhiteSpace(musteri.Email))
            {
                var email = musteri.Email.Trim();
                if (email.Length > 120 || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    sonuc.HataEkle("Geçerli bir e-posta adresi giriniz.");
            }

            if (!string.IsNullOrEmpty(musteri.Adres) && musteri.Adres.Trim().Length > 300)
                sonuc.HataEkle("Adres en fazla 300 karakter olabilir.");

            return sonuc;
        }
    }
}
