using MySqlConnector;
using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Repositories;
using StokTakipOtomasyonu.Validators;

namespace StokTakipOtomasyonu.Services
{
    public class MusteriService
    {
        private readonly MusteriRepository _repository;
        private readonly MusteriValidator _validator;

        public MusteriService() : this(new MusteriRepository(), new MusteriValidator()) { }

        public MusteriService(MusteriRepository repository, MusteriValidator validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public List<Musteri> TumunuGetir() => _repository.TumunuGetir();

        public List<Musteri> Ara(string arama) => _repository.Ara(arama);

        public IslemSonucu Ekle(Musteri musteri)
        {
            var dogrulama = _validator.Dogrula(musteri);
            if (!dogrulama.GecerliMi)
                return IslemSonucu.Hata(dogrulama.HataMesaji);

            try
            {
                var id = _repository.Ekle(musteri);
                return IslemSonucu.Ok("Müşteri başarıyla kaydedildi.", id);
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }

        public IslemSonucu Guncelle(Musteri musteri)
        {
            if (musteri.Id <= 0)
                return IslemSonucu.Hata("Güncellenecek müşteri seçilmedi.");

            var dogrulama = _validator.Dogrula(musteri);
            if (!dogrulama.GecerliMi)
                return IslemSonucu.Hata(dogrulama.HataMesaji);

            try
            {
                return _repository.Guncelle(musteri)
                    ? IslemSonucu.Ok("Müşteri bilgileri başarıyla güncellendi.")
                    : IslemSonucu.Hata("Güncellenecek müşteri bulunamadı.");
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }

        public IslemSonucu Sil(int id)
        {
            if (id <= 0)
                return IslemSonucu.Hata("Silinecek müşteri seçilmedi.");

            try
            {
                if (_repository.SatislardaKullaniliyorMu(id))
                    return IslemSonucu.Hata("Bu müşteriye ait satış kayıtları bulunduğu için silinemez. Önce ilgili satış kayıtlarını silmelisiniz.");

                return _repository.Sil(id)
                    ? IslemSonucu.Ok("Müşteri başarıyla silindi.")
                    : IslemSonucu.Hata("Silinecek müşteri bulunamadı.");
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }
    }
}
