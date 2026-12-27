using System.Text.Json;
using MySqlConnector;
using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Repositories
{
    public static class Veritabani
    {
        private static readonly string ConfigDosyaYolu =
            Path.Combine(AppContext.BaseDirectory, "dbconfig.json");

        private static DbConfig _ayar = AyarlariYukle();

        public static DbConfig MevcutAyar => new()
        {
            Server = _ayar.Server,
            Port = _ayar.Port,
            Database = _ayar.Database,
            UserId = _ayar.UserId,
            Password = _ayar.Password
        };

        public static DbConfig AyarlariYukle()
        {
            try
            {
                if (File.Exists(ConfigDosyaYolu))
                {
                    var json = File.ReadAllText(ConfigDosyaYolu);
                    var config = JsonSerializer.Deserialize<DbConfig>(json);
                    if (config != null)
                        return config;
                }
            }
            catch
            {
                // Varsayılan ayarlarla devam edilir
            }

            return new DbConfig();
        }

        public static void AyarlariKaydet(DbConfig yeniAyar)
        {
            _ayar = new DbConfig
            {
                Server = yeniAyar.Server.Trim(),
                Port = yeniAyar.Port == 0 ? 3306u : yeniAyar.Port,
                Database = yeniAyar.Database.Trim(),
                UserId = yeniAyar.UserId.Trim(),
                Password = yeniAyar.Password
            };

            var json = JsonSerializer.Serialize(_ayar, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigDosyaYolu, json);
        }

        private static string BaglantiCumlesiOlustur(bool veritabaniDahil, DbConfig? ozelAyar = null)
        {
            var cfg = ozelAyar ?? _ayar;
            var builder = new MySqlConnectionStringBuilder
            {
                Server = cfg.Server,
                Port = cfg.Port,
                UserID = cfg.UserId,
                Password = cfg.Password,
                CharacterSet = "utf8mb4",
                ConnectionTimeout = 5,
                AllowUserVariables = true
            };

            if (veritabaniDahil && !string.IsNullOrWhiteSpace(cfg.Database))
                builder.Database = cfg.Database;

            return builder.ConnectionString;
        }

        public static MySqlConnection BaglantiOlustur()
            => new(BaglantiCumlesiOlustur(veritabaniDahil: true));

        public static MySqlConnection SunucuBaglantisiOlustur(DbConfig? ozelAyar = null)
            => new(BaglantiCumlesiOlustur(veritabaniDahil: false, ozelAyar));

        public static (bool Basarili, string Mesaj) BaglantiyiTestEt(DbConfig? ozelAyar = null)
        {
            try
            {
                using var conn = SunucuBaglantisiOlustur(ozelAyar);
                conn.Open();
                return (true, $"MySQL bağlantısı başarılı! (Sürüm: {conn.ServerVersion})");
            }
            catch (Exception ex)
            {
                return (false, $"MySQL bağlantısı kurulamadı: {ex.Message}");
            }
        }

        public static (bool Basarili, string Mesaj) VeritabaniniHazirla()
        {
            try
            {
                var guvenliDbAdi = _ayar.Database.Replace("`", "");
                if (string.IsNullOrWhiteSpace(guvenliDbAdi))
                    return (false, "Veritabanı adı boş olamaz.");

                // 1) Veritabanını oluştur
                using (var sunucuConn = SunucuBaglantisiOlustur())
                {
                    sunucuConn.Open();
                    using var cmdDb = sunucuConn.CreateCommand();
                    cmdDb.CommandText = $"CREATE DATABASE IF NOT EXISTS `{guvenliDbAdi}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;";
                    cmdDb.ExecuteNonQuery();
                }

                // 2) Tabloları oluştur
                using (var conn = BaglantiOlustur())
                {
                    conn.Open();

                    string[] tabloSqlListesi =
                    {
                        @"CREATE TABLE IF NOT EXISTS kategoriler (
                            id INT AUTO_INCREMENT PRIMARY KEY,
                            ad VARCHAR(100) NOT NULL UNIQUE,
                            aciklama VARCHAR(255) NULL,
                            olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                        ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",

                        @"CREATE TABLE IF NOT EXISTS markalar (
                            id INT AUTO_INCREMENT PRIMARY KEY,
                            ad VARCHAR(100) NOT NULL UNIQUE,
                            ulke VARCHAR(80) NULL,
                            olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                        ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",

                        @"CREATE TABLE IF NOT EXISTS urunler (
                            id INT AUTO_INCREMENT PRIMARY KEY,
                            urun_kodu VARCHAR(50) NOT NULL UNIQUE,
                            ad VARCHAR(150) NOT NULL,
                            kategori_id INT NOT NULL,
                            marka_id INT NOT NULL,
                            enerji_sinifi VARCHAR(10) NOT NULL DEFAULT 'A',
                            fiyat DECIMAL(12,2) NOT NULL,
                            stok_adedi INT NOT NULL DEFAULT 0,
                            kritik_stok INT NOT NULL DEFAULT 5,
                            garanti_ay INT NOT NULL DEFAULT 24,
                            aciklama VARCHAR(500) NULL,
                            olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                            INDEX idx_urunler_kategori (kategori_id),
                            INDEX idx_urunler_marka (marka_id),
                            CONSTRAINT fk_urunler_kategori FOREIGN KEY (kategori_id) REFERENCES kategoriler(id) ON DELETE RESTRICT ON UPDATE CASCADE,
                            CONSTRAINT fk_urunler_marka FOREIGN KEY (marka_id) REFERENCES markalar(id) ON DELETE RESTRICT ON UPDATE CASCADE
                        ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",

                        @"CREATE TABLE IF NOT EXISTS musteriler (
                            id INT AUTO_INCREMENT PRIMARY KEY,
                            ad_soyad VARCHAR(120) NOT NULL,
                            telefon VARCHAR(25) NOT NULL,
                            email VARCHAR(120) NULL,
                            adres VARCHAR(300) NULL,
                            olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                        ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",

                        @"CREATE TABLE IF NOT EXISTS satislar (
                            id INT AUTO_INCREMENT PRIMARY KEY,
                            urun_id INT NOT NULL,
                            musteri_id INT NOT NULL,
                            adet INT NOT NULL,
                            birim_fiyat DECIMAL(12,2) NOT NULL,
                            toplam_tutar DECIMAL(12,2) NOT NULL,
                            odeme_turu VARCHAR(40) NOT NULL DEFAULT 'Nakit',
                            satis_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                            notlar VARCHAR(300) NULL,
                            INDEX idx_satislar_urun (urun_id),
                            INDEX idx_satislar_musteri (musteri_id),
                            INDEX idx_satislar_tarih (satis_tarihi),
                            CONSTRAINT fk_satislar_urun FOREIGN KEY (urun_id) REFERENCES urunler(id) ON DELETE RESTRICT ON UPDATE CASCADE,
                            CONSTRAINT fk_satislar_musteri FOREIGN KEY (musteri_id) REFERENCES musteriler(id) ON DELETE RESTRICT ON UPDATE CASCADE
                        ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;"
                    };

                    foreach (var sql in tabloSqlListesi)
                    {
                        using var cmd = new MySqlCommand(sql, conn);
                        cmd.ExecuteNonQuery();
                    }

                    // 3) Tablolar boşsa örnek verileri ekle
                    OrnekVerileriYukle(conn);
                }

                return (true, "Veritabanı ve tablolar hazır.");
            }
            catch (Exception ex)
            {
                return (false, $"Veritabanı hazırlanırken hata oluştu: {ex.Message}");
            }
        }

        private static void OrnekVerileriYukle(MySqlConnection conn)
        {
            if (TabloKayitSayisi(conn, "kategoriler") == 0)
            {
                const string sql = @"INSERT IGNORE INTO kategoriler (ad, aciklama) VALUES
                    ('Buzdolabı', 'No-Frost, gardırop tipi ve çift kapılı buzdolapları'),
                    ('Çamaşır Makinesi', 'Önden yüklemeli ve kurutmalı çamaşır makineleri'),
                    ('Bulaşık Makinesi', 'Ankastre ve solo bulaşık makineleri'),
                    ('Kurutma Makinesi', 'Isı pompalı ve yoğuşturmalı kurutma makineleri'),
                    ('Fırın & Ocak', 'Ankastre fırın, set üstü ocak ve davlumbazlar'),
                    ('Derin Dondurucu', 'Yatay ve dikey derin dondurucular'),
                    ('Klima', 'Inverter duvar tipi split klimalar');";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }

            if (TabloKayitSayisi(conn, "markalar") == 0)
            {
                const string sql = @"INSERT IGNORE INTO markalar (ad, ulke) VALUES
                    ('Arçelik', 'Türkiye'),
                    ('Beko', 'Türkiye'),
                    ('Vestel', 'Türkiye'),
                    ('Bosch', 'Almanya'),
                    ('Siemens', 'Almanya'),
                    ('Profilo', 'Türkiye'),
                    ('Samsung', 'Güney Kore'),
                    ('LG', 'Güney Kore');";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }

            if (TabloKayitSayisi(conn, "urunler") == 0 &&
                TabloKayitSayisi(conn, "kategoriler") >= 7 &&
                TabloKayitSayisi(conn, "markalar") >= 8)
            {
                const string sql = @"INSERT IGNORE INTO urunler
                    (urun_kodu, ad, kategori_id, marka_id, enerji_sinifi, fiyat, stok_adedi, kritik_stok, garanti_ay, aciklama) VALUES
                    ('ARC-BZ-570', '570 LT No-Frost Gardırop Tipi Buzdolabı',
                        (SELECT id FROM kategoriler WHERE ad='Buzdolabı' LIMIT 1),
                        (SELECT id FROM markalar WHERE ad='Arçelik' LIMIT 1), 'E', 42999.00, 12, 4, 36, 'Inverter kompresör, LED aydınlatma'),
                    ('BSH-CM-900', '9 KG 1200 Devir Çamaşır Makinesi',
                        (SELECT id FROM kategoriler WHERE ad='Çamaşır Makinesi' LIMIT 1),
                        (SELECT id FROM markalar WHERE ad='Bosch' LIMIT 1), 'A', 28499.00, 8, 3, 24, 'EcoSilence Drive sessiz motor'),
                    ('BKO-BM-604', '6 Programlı Solo Bulaşık Makinesi',
                        (SELECT id FROM kategoriler WHERE ad='Bulaşık Makinesi' LIMIT 1),
                        (SELECT id FROM markalar WHERE ad='Beko' LIMIT 1), 'D', 19750.00, 4, 5, 24, 'Yarım yük yıkama ve hızlı program'),
                    ('SMN-KR-800', '8 KG Isı Pompalı Kurutma Makinesi',
                        (SELECT id FROM kategoriler WHERE ad='Kurutma Makinesi' LIMIT 1),
                        (SELECT id FROM markalar WHERE ad='Siemens' LIMIT 1), 'A++', 31200.00, 6, 3, 36, 'Otomatik kondenser temizleme'),
                    ('VST-FR-701', '72 LT Ankastre Multifonksiyon Fırın',
                        (SELECT id FROM kategoriler WHERE ad='Fırın & Ocak' LIMIT 1),
                        (SELECT id FROM markalar WHERE ad='Vestel' LIMIT 1), 'A+', 14800.00, 15, 4, 24, 'Buhar destekli pişirme özelliği'),
                    ('PRF-DD-320', '310 LT Dikey Derin Dondurucu',
                        (SELECT id FROM kategoriler WHERE ad='Derin Dondurucu' LIMIT 1),
                        (SELECT id FROM markalar WHERE ad='Profilo' LIMIT 1), 'E', 23900.00, 3, 4, 36, 'No-Frost, 7 çekmeceli geniş hacim'),
                    ('SMG-KL-120', '12000 BTU Inverter Split Klima',
                        (SELECT id FROM kategoriler WHERE ad='Klima' LIMIT 1),
                        (SELECT id FROM markalar WHERE ad='Samsung' LIMIT 1), 'A++', 29500.00, 9, 3, 36, 'Wi-Fi kontrollü hızlı soğutma'),
                    ('LG-CM-105', '10.5 KG TurboWash Çamaşır Makinesi',
                        (SELECT id FROM kategoriler WHERE ad='Çamaşır Makinesi' LIMIT 1),
                        (SELECT id FROM markalar WHERE ad='LG' LIMIT 1), 'A', 36400.00, 2, 3, 24, 'AI DD akıllı yıkama teknolojisi');";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }

            if (TabloKayitSayisi(conn, "musteriler") == 0)
            {
                const string sql = @"INSERT INTO musteriler (ad_soyad, telefon, email, adres) VALUES
                    ('Ahmet Yılmaz', '0532 111 22 33', 'ahmet.yilmaz@ornek.com', 'Kadıköy / İstanbul'),
                    ('Ayşe Demir', '0535 222 33 44', 'ayse.demir@ornek.com', 'Çankaya / Ankara'),
                    ('Mehmet Kaya', '0542 333 44 55', 'mehmet.kaya@ornek.com', 'Konak / İzmir'),
                    ('Fatma Şahin', '0555 444 55 66', 'fatma.sahin@ornek.com', 'Nilüfer / Bursa');";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }

            if (TabloKayitSayisi(conn, "satislar") == 0 &&
                TabloKayitSayisi(conn, "urunler") > 0 &&
                TabloKayitSayisi(conn, "musteriler") > 0)
            {
                const string sql = @"INSERT INTO satislar (urun_id, musteri_id, adet, birim_fiyat, toplam_tutar, odeme_turu, satis_tarihi, notlar) VALUES
                    ((SELECT id FROM urunler WHERE urun_kodu='ARC-BZ-570' LIMIT 1),
                     (SELECT id FROM musteriler WHERE ad_soyad='Ahmet Yılmaz' LIMIT 1),
                     1, 42999.00, 42999.00, 'Kredi Kartı', NOW() - INTERVAL 3 DAY, 'Kurulum dahil teslimat'),
                    ((SELECT id FROM urunler WHERE urun_kodu='BSH-CM-900' LIMIT 1),
                     (SELECT id FROM musteriler WHERE ad_soyad='Ayşe Demir' LIMIT 1),
                     1, 28499.00, 28499.00, 'Havale/EFT', NOW() - INTERVAL 2 DAY, 'Hafta içi teslim'),
                    ((SELECT id FROM urunler WHERE urun_kodu='VST-FR-701' LIMIT 1),
                     (SELECT id FROM musteriler WHERE ad_soyad='Mehmet Kaya' LIMIT 1),
                     2, 14800.00, 29600.00, 'Nakit', NOW() - INTERVAL 1 DAY, 'Mağazadan teslim alındı'),
                    ((SELECT id FROM urunler WHERE urun_kodu='SMG-KL-120' LIMIT 1),
                     (SELECT id FROM musteriler WHERE ad_soyad='Fatma Şahin' LIMIT 1),
                     1, 29500.00, 29500.00, 'Taksitli Kredi Kartı', NOW(), 'Ücretsiz keşif planlandı');";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
        }

        private static long TabloKayitSayisi(MySqlConnection conn, string tabloAdi)
        {
            using var cmd = new MySqlCommand($"SELECT COUNT(*) FROM `{tabloAdi}`;", conn);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }
    }
}
