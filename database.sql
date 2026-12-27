-- ============================================================
-- Beyaz Eşya Stok Takip Otomasyonu - MySQL Veritabanı Betiği
-- ============================================================

CREATE DATABASE IF NOT EXISTS beyaz_esya_stok
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE beyaz_esya_stok;

-- 1. Kategoriler Tablosu
CREATE TABLE IF NOT EXISTS kategoriler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(100) NOT NULL UNIQUE,
    aciklama VARCHAR(255) NULL,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 2. Markalar Tablosu
CREATE TABLE IF NOT EXISTS markalar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(100) NOT NULL UNIQUE,
    ulke VARCHAR(80) NULL,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 3. Ürünler Tablosu
CREATE TABLE IF NOT EXISTS urunler (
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
    CONSTRAINT fk_urunler_kategori
        FOREIGN KEY (kategori_id) REFERENCES kategoriler(id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_urunler_marka
        FOREIGN KEY (marka_id) REFERENCES markalar(id)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 4. Müşteriler Tablosu
CREATE TABLE IF NOT EXISTS musteriler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad_soyad VARCHAR(120) NOT NULL,
    telefon VARCHAR(25) NOT NULL,
    email VARCHAR(120) NULL,
    adres VARCHAR(300) NULL,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 5. Satışlar Tablosu
CREATE TABLE IF NOT EXISTS satislar (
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
    CONSTRAINT fk_satislar_urun
        FOREIGN KEY (urun_id) REFERENCES urunler(id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_satislar_musteri
        FOREIGN KEY (musteri_id) REFERENCES musteriler(id)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================
-- Örnek Başlangıç Verileri (İsteğe bağlı)
-- ============================================================
INSERT IGNORE INTO kategoriler (ad, aciklama) VALUES
    ('Buzdolabı', 'No-Frost, gardırop tipi ve çift kapılı buzdolapları'),
    ('Çamaşır Makinesi', 'Önden yüklemeli ve kurutmalı çamaşır makineleri'),
    ('Bulaşık Makinesi', 'Ankastre ve solo bulaşık makineleri'),
    ('Kurutma Makinesi', 'Isı pompalı ve yoğuşturmalı kurutma makineleri'),
    ('Fırın & Ocak', 'Ankastre fırın, set üstü ocak ve davlumbazlar'),
    ('Derin Dondurucu', 'Yatay ve dikey derin dondurucular'),
    ('Klima', 'Inverter duvar tipi split klimalar');

INSERT IGNORE INTO markalar (ad, ulke) VALUES
    ('Arçelik', 'Türkiye'),
    ('Beko', 'Türkiye'),
    ('Vestel', 'Türkiye'),
    ('Bosch', 'Almanya'),
    ('Siemens', 'Almanya'),
    ('Profilo', 'Türkiye'),
    ('Samsung', 'Güney Kore'),
    ('LG', 'Güney Kore');

INSERT IGNORE INTO urunler (urun_kodu, ad, kategori_id, marka_id, enerji_sinifi, fiyat, stok_adedi, kritik_stok, garanti_ay, aciklama) VALUES
    ('ARC-BZ-570', '570 LT No-Frost Gardırop Tipi Buzdolabı', 1, 1, 'E', 42999.00, 12, 4, 36, 'Inverter kompresör, LED aydınlatma'),
    ('BSH-CM-900', '9 KG 1200 Devir Çamaşır Makinesi', 2, 4, 'A', 28499.00, 8, 3, 24, 'EcoSilence Drive sessiz motor'),
    ('BKO-BM-604', '6 Programlı Solo Bulaşık Makinesi', 3, 2, 'D', 19750.00, 4, 5, 24, 'Yarım yük yıkama ve hızlı program'),
    ('SMN-KR-800', '8 KG Isı Pompalı Kurutma Makinesi', 4, 5, 'A++', 31200.00, 6, 3, 36, 'Otomatik kondenser temizleme'),
    ('VST-FR-701', '72 LT Ankastre Multifonksiyon Fırın', 5, 3, 'A+', 14800.00, 15, 4, 24, 'Buhar destekli pişirme özelliği'),
    ('PRF-DD-320', '310 LT Dikey Derin Dondurucu', 6, 6, 'E', 23900.00, 3, 4, 36, 'No-Frost, 7 çekmeceli geniş hacim'),
    ('SMG-KL-120', '12000 BTU Inverter Split Klima', 7, 7, 'A++', 29500.00, 9, 3, 36, 'Wi-Fi kontrollü hızlı soğutma'),
    ('LG-CM-105', '10.5 KG TurboWash Çamaşır Makinesi', 2, 8, 'A', 36400.00, 2, 3, 24, 'AI DD akıllı yıkama teknolojisi');

INSERT INTO musteriler (ad_soyad, telefon, email, adres)
SELECT * FROM (
    SELECT 'Ahmet Yılmaz' AS a, '0532 111 22 33' AS t, 'ahmet.yilmaz@ornek.com' AS e, 'Kadıköy / İstanbul' AS d
    UNION ALL SELECT 'Ayşe Demir', '0535 222 33 44', 'ayse.demir@ornek.com', 'Çankaya / Ankara'
    UNION ALL SELECT 'Mehmet Kaya', '0542 333 44 55', 'mehmet.kaya@ornek.com', 'Konak / İzmir'
    UNION ALL SELECT 'Fatma Şahin', '0555 444 55 66', 'fatma.sahin@ornek.com', 'Nilüfer / Bursa'
) AS tmp
WHERE NOT EXISTS (SELECT 1 FROM musteriler LIMIT 1);

INSERT INTO satislar (urun_id, musteri_id, adet, birim_fiyat, toplam_tutar, odeme_turu, satis_tarihi, notlar)
SELECT * FROM (
    SELECT 1 AS u, 1 AS m, 1 AS a, 42999.00 AS b, 42999.00 AS tp, 'Kredi Kartı' AS o, NOW() - INTERVAL 3 DAY AS st, 'Kurulum dahil teslimat' AS n
    UNION ALL SELECT 2, 2, 1, 28499.00, 28499.00, 'Havale/EFT', NOW() - INTERVAL 2 DAY, 'Hafta içi teslim'
    UNION ALL SELECT 5, 3, 2, 14800.00, 29600.00, 'Nakit', NOW() - INTERVAL 1 DAY, 'Mağazadan teslim alındı'
    UNION ALL SELECT 7, 4, 1, 29500.00, 29500.00, 'Taksitli Kredi Kartı', NOW(), 'Ücretsiz keşif planlandı'
) AS tmp
WHERE NOT EXISTS (SELECT 1 FROM satislar LIMIT 1);
