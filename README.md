# Beyaz Eşya Stok Takip Otomasyonu

C# (.NET 8 Windows Forms) ve **MySQL** (`MySqlConnector`) ile geliştirilmiş, **NLayer / MVC** katmanlı mimariye sahip masaüstü stok takip otomasyonu.

## Mimari Yapı

Uygulama aşağıdaki akışa göre katmanlara ayrılmıştır:

`Formlar -> Validator -> Service -> Repository -> Model`

- **Models/** (`Kategori`, `Marka`, `Urun`, `Musteri`, `Satis`, `RaporOzeti`, `ValidationResult`, `IslemSonucu`, `DbConfig`)
- **Repositories/** (`Veritabani`, `IRepository<T>`, `KategoriRepository`, `MarkaRepository`, `UrunRepository`, `MusteriRepository`, `SatisRepository`, `RaporRepository`)
- **Validators/** (`KategoriValidator`, `MarkaValidator`, `UrunValidator`, `MusteriValidator`, `SatisValidator`)
- **Services/** (`KategoriService`, `MarkaService`, `UrunService`, `MusteriService`, `SatisService`, `RaporService`)
- **Forms** (`Form1`, `FormRaporlar`, `FormUrunler`, `FormTanimlamalar`, `FormMusteriler`, `FormSatis`, `FormBaglantiAyarlari`)
- **Helpers/** (`UIHelper`)

## Veritabanı Tabloları (MySQL - 5 İlişkisel Tablo)

1. `kategoriler` — Ürün kategorileri (Buzdolabı, Çamaşır Makinesi, vb.)
2. `markalar` — Beyaz eşya markaları (Arçelik, Beko, Bosch, vb.)
3. `urunler` — Ürünler, fiyat, stok adedi, kritik stok eşiği, enerji sınıfı, garanti süresi (`kategori_id`, `marka_id` FK)
4. `musteriler` — Müşteri iletişim ve adres bilgileri
5. `satislar` — Satış kayıtları (`urun_id`, `musteri_id` FK; ekleme/güncelleme/silme işlemlerinde stok atomik `MySqlTransaction` ile güncellenir)

## Kurulum ve Çalıştırma

1. **MySQL** sunucusunu başlatın (XAMPP / WAMP / MySQL Server).
2. İsterseniz `database.sql` dosyasını phpMyAdmin veya MySQL Workbench üzerinden içe aktarın. (Uygulama ilk açıldığında da veritabanı ve tabloları otomatik oluşturur ve boşsa örnek verileri ekler.)
3. Varsayılan bağlantı: `localhost:3306`, kullanıcı: `root`, şifre: boş, veritabanı: `beyaz_esya_stok`.
4. Farklı bir sunucu/şifre/port kullanıyorsanız uygulama içindeki **MySQL Ayarları** butonundan güncelleyebilirsiniz (`dbconfig.json`).
5. `StokTakipOtomasyonu.sln` dosyasını Visual Studio ile açıp çalıştırın veya terminalde:
   ```bash
   dotnet build StokTakipOtomasyonu.sln
   dotnet run --project StokTakipOtomasyonu\StokTakipOtomasyonu.csproj
   ```

## Yapılabilen İşlemler (CRUD)

- **Ürünler:** Ekleme, güncelleme, silme, arama, kategori/kritik stok filtresi, hızlı stok artırma/azaltma (`+1` / `-1`).
- **Kategoriler & Markalar:** Ekleme, güncelleme, silme (bağlı ürün varsa silme engellenir).
- **Müşteriler:** Ekleme, güncelleme, silme, arama (bağlı satış varsa silme engellenir).
- **Satışlar:** Kayıt (stoktan düşer), güncelleme (stok farkını atomik ayarlar), iptal/silme (stoğa iade eder), tarih ve metin filtresi.
- **Raporlar / Gösterge Paneli:** Toplam ürün çeşidi, toplam stok, stok değeri, kritik stok sayısı, müşteri sayısı, toplam/aylık ciro, kritik stok uyarı listesi, kategori bazlı dağılım ve en çok satan ürünler.
