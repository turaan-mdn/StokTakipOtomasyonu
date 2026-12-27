using MySqlConnector;
using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Repositories;
using StokTakipOtomasyonu.Validators;

namespace StokTakipOtomasyonu.Services
{
    public class SatisService
    {
        private readonly SatisRepository _repository;
        private readonly SatisValidator _validator;

        public SatisService() : this(new SatisRepository(), new SatisValidator()) { }

        public SatisService(SatisRepository repository, SatisValidator validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public List<Satis> TumunuGetir() => _repository.TumunuGetir();

        public List<Satis> Filtrele(string arama, DateTime? baslangic, DateTime? bitis)
            => _repository.Filtrele(arama, baslangic, bitis);

        public IslemSonucu Ekle(Satis satis)
        {
            var dogrulama = _validator.Dogrula(satis);
            if (!dogrulama.GecerliMi)
                return IslemSonucu.Hata(dogrulama.HataMesaji);

            try
            {
                satis.ToplamTutar = satis.Adet * satis.BirimFiyat;
                var id = _repository.Ekle(satis);
                return IslemSonucu.Ok("Satış başarıyla kaydedildi ve stoktan düşüldü.", id);
            }
            catch (InvalidOperationException ex)
            {
                return IslemSonucu.Hata(ex.Message);
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }

        public IslemSonucu Guncelle(Satis satis)
        {
            if (satis.Id <= 0)
                return IslemSonucu.Hata("Güncellenecek satış kaydı seçilmedi.");

            var dogrulama = _validator.Dogrula(satis);
            if (!dogrulama.GecerliMi)
                return IslemSonucu.Hata(dogrulama.HataMesaji);

            try
            {
                satis.ToplamTutar = satis.Adet * satis.BirimFiyat;
                return _repository.Guncelle(satis)
                    ? IslemSonucu.Ok("Satış kaydı ve stok miktarı başarıyla güncellendi.")
                    : IslemSonucu.Hata("Güncellenecek satış kaydı bulunamadı.");
            }
            catch (InvalidOperationException ex)
            {
                return IslemSonucu.Hata(ex.Message);
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }

        public IslemSonucu Sil(int id)
        {
            if (id <= 0)
                return IslemSonucu.Hata("Silinecek satış kaydı seçilmedi.");

            try
            {
                return _repository.Sil(id)
                    ? IslemSonucu.Ok("Satış iptal edildi ve ürün stoğa geri eklendi.")
                    : IslemSonucu.Hata("Silinecek satış kaydı bulunamadı.");
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }
    }
}
