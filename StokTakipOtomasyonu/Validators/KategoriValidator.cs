using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Validators
{
    public class KategoriValidator
    {
        public ValidationResult Dogrula(Kategori kategori)
        {
            var sonuc = new ValidationResult();

            if (kategori == null)
            {
                sonuc.HataEkle("Kategori bilgisi boş olamaz.");
                return sonuc;
            }

            if (string.IsNullOrWhiteSpace(kategori.Ad))
                sonuc.HataEkle("Kategori adı zorunludur.");
            else if (kategori.Ad.Trim().Length < 2)
                sonuc.HataEkle("Kategori adı en az 2 karakter olmalıdır.");
            else if (kategori.Ad.Trim().Length > 100)
                sonuc.HataEkle("Kategori adı en fazla 100 karakter olabilir.");

            if (!string.IsNullOrEmpty(kategori.Aciklama) && kategori.Aciklama.Trim().Length > 255)
                sonuc.HataEkle("Açıklama en fazla 255 karakter olabilir.");

            return sonuc;
        }
    }
}
