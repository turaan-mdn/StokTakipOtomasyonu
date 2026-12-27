using MySqlConnector;
using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Repositories;
using StokTakipOtomasyonu.Validators;

namespace StokTakipOtomasyonu.Services
{
    public class KategoriService
    {
        private readonly KategoriRepository _repository;
        private readonly KategoriValidator _validator;

        public KategoriService() : this(new KategoriRepository(), new KategoriValidator()) { }

        public KategoriService(KategoriRepository repository, KategoriValidator validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public List<Kategori> TumunuGetir() => _repository.TumunuGetir();

        public IslemSonucu Ekle(Kategori kategori)
        {
            var dogrulama = _validator.Dogrula(kategori);
            if (!dogrulama.GecerliMi)
                return IslemSonucu.Hata(dogrulama.HataMesaji);

            try
            {
                if (_repository.AdVarMi(kategori.Ad))
                    return IslemSonucu.Hata("Bu kategori adı zaten kayıtlıdır.");

                var id = _repository.Ekle(kategori);
                return IslemSonucu.Ok("Kategori başarıyla eklendi.", id);
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }

        public IslemSonucu Guncelle(Kategori kategori)
        {
            if (kategori.Id <= 0)
                return IslemSonucu.Hata("Güncellenecek kategori seçilmedi.");

            var dogrulama = _validator.Dogrula(kategori);
            if (!dogrulama.GecerliMi)
                return IslemSonucu.Hata(dogrulama.HataMesaji);

            try
            {
                if (_repository.AdVarMi(kategori.Ad, kategori.Id))
                    return IslemSonucu.Hata("Bu kategori adı başka bir kayıtta kullanılıyor.");

                return _repository.Guncelle(kategori)
                    ? IslemSonucu.Ok("Kategori başarıyla güncellendi.")
                    : IslemSonucu.Hata("Güncellenecek kategori bulunamadı.");
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }

        public IslemSonucu Sil(int id)
        {
            if (id <= 0)
                return IslemSonucu.Hata("Silinecek kategori seçilmedi.");

            try
            {
                if (_repository.UrunlerdeKullaniliyorMu(id))
                    return IslemSonucu.Hata("Bu kategoriye bağlı ürünler olduğu için silinemez. Önce ilgili ürünleri silin veya kategorisini değiştirin.");

                return _repository.Sil(id)
                    ? IslemSonucu.Ok("Kategori başarıyla silindi.")
                    : IslemSonucu.Hata("Silinecek kategori bulunamadı.");
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }
    }
}
