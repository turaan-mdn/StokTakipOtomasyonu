using MySqlConnector;
using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Repositories;
using StokTakipOtomasyonu.Validators;

namespace StokTakipOtomasyonu.Services
{
    public class MarkaService
    {
        private readonly MarkaRepository _repository;
        private readonly MarkaValidator _validator;

        public MarkaService() : this(new MarkaRepository(), new MarkaValidator()) { }

        public MarkaService(MarkaRepository repository, MarkaValidator validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public List<Marka> TumunuGetir() => _repository.TumunuGetir();

        public IslemSonucu Ekle(Marka marka)
        {
            var dogrulama = _validator.Dogrula(marka);
            if (!dogrulama.GecerliMi)
                return IslemSonucu.Hata(dogrulama.HataMesaji);

            try
            {
                if (_repository.AdVarMi(marka.Ad))
                    return IslemSonucu.Hata("Bu marka adı zaten kayıtlıdır.");

                var id = _repository.Ekle(marka);
                return IslemSonucu.Ok("Marka başarıyla eklendi.", id);
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }

        public IslemSonucu Guncelle(Marka marka)
        {
            if (marka.Id <= 0)
                return IslemSonucu.Hata("Güncellenecek marka seçilmedi.");

            var dogrulama = _validator.Dogrula(marka);
            if (!dogrulama.GecerliMi)
                return IslemSonucu.Hata(dogrulama.HataMesaji);

            try
            {
                if (_repository.AdVarMi(marka.Ad, marka.Id))
                    return IslemSonucu.Hata("Bu marka adı başka bir kayıtta kullanılıyor.");

                return _repository.Guncelle(marka)
                    ? IslemSonucu.Ok("Marka başarıyla güncellendi.")
                    : IslemSonucu.Hata("Güncellenecek marka bulunamadı.");
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }

        public IslemSonucu Sil(int id)
        {
            if (id <= 0)
                return IslemSonucu.Hata("Silinecek marka seçilmedi.");

            try
            {
                if (_repository.UrunlerdeKullaniliyorMu(id))
                    return IslemSonucu.Hata("Bu markaya bağlı ürünler olduğu için silinemez. Önce ilgili ürünleri silin veya markasını değiştirin.");

                return _repository.Sil(id)
                    ? IslemSonucu.Ok("Marka başarıyla silindi.")
                    : IslemSonucu.Hata("Silinecek marka bulunamadı.");
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }
    }
}
