using MySqlConnector;
using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Repositories;
using StokTakipOtomasyonu.Validators;

namespace StokTakipOtomasyonu.Services
{
    public class UrunService
    {
        private readonly UrunRepository _repository;
        private readonly UrunValidator _validator;

        public UrunService() : this(new UrunRepository(), new UrunValidator()) { }

        public UrunService(UrunRepository repository, UrunValidator validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public List<Urun> TumunuGetir() => _repository.TumunuGetir();

        public List<Urun> Filtrele(string arama, int? kategoriId, bool sadeceKritikStok)
            => _repository.Filtrele(arama, kategoriId, sadeceKritikStok);

        public Urun? IdIleGetir(int id) => _repository.IdIleGetir(id);

        public IslemSonucu Ekle(Urun urun)
        {
            var dogrulama = _validator.Dogrula(urun);
            if (!dogrulama.GecerliMi)
                return IslemSonucu.Hata(dogrulama.HataMesaji);

            try
            {
                if (_repository.UrunKoduVarMi(urun.UrunKodu))
                    return IslemSonucu.Hata($"'{urun.UrunKodu.Trim().ToUpperInvariant()}' ürün kodu zaten sistemde kayıtlıdır.");

                var id = _repository.Ekle(urun);
                return IslemSonucu.Ok("Ürün başarıyla kaydedildi.", id);
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }

        public IslemSonucu Guncelle(Urun urun)
        {
            if (urun.Id <= 0)
                return IslemSonucu.Hata("Güncellenecek ürün seçilmedi.");

            var dogrulama = _validator.Dogrula(urun);
            if (!dogrulama.GecerliMi)
                return IslemSonucu.Hata(dogrulama.HataMesaji);

            try
            {
                if (_repository.UrunKoduVarMi(urun.UrunKodu, urun.Id))
                    return IslemSonucu.Hata($"'{urun.UrunKodu.Trim().ToUpperInvariant()}' ürün kodu başka bir üründe kullanılıyor.");

                return _repository.Guncelle(urun)
                    ? IslemSonucu.Ok("Ürün bilgileri başarıyla güncellendi.")
                    : IslemSonucu.Hata("Güncellenecek ürün bulunamadı.");
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }

        public IslemSonucu StokGuncelle(int urunId, int degisim)
        {
            if (urunId <= 0)
                return IslemSonucu.Hata("Lütfen bir ürün seçiniz.");
            if (degisim == 0)
                return IslemSonucu.Hata("Stok değişim miktarı 0 olamaz.");

            try
            {
                return _repository.StokDegistir(urunId, degisim)
                    ? IslemSonucu.Ok("Stok adedi güncellendi.")
                    : IslemSonucu.Hata("Stok adedi 0'ın altına düşürülemez veya ürün bulunamadı.");
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }

        public IslemSonucu Sil(int id)
        {
            if (id <= 0)
                return IslemSonucu.Hata("Silinecek ürün seçilmedi.");

            try
            {
                if (_repository.SatislardaKullaniliyorMu(id))
                    return IslemSonucu.Hata("Bu ürüne ait satış kayıtları bulunduğu için silinemez. Önce ilgili satış kayıtlarını silmelisiniz.");

                return _repository.Sil(id)
                    ? IslemSonucu.Ok("Ürün başarıyla silindi.")
                    : IslemSonucu.Hata("Silinecek ürün bulunamadı.");
            }
            catch (MySqlException ex)
            {
                return IslemSonucu.Hata($"Veritabanı hatası: {ex.Message}");
            }
        }
    }
}
