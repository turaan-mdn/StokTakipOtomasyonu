using MySqlConnector;
using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Repositories
{
    public class SatisRepository : IRepository<Satis>
    {
        private const string BaseSelect = @"
            SELECT s.id, s.urun_id, u.urun_kodu, u.ad AS urun_adi, mk.ad AS marka_adi,
                   s.musteri_id, m.ad_soyad AS musteri_adi, s.adet, s.birim_fiyat,
                   s.toplam_tutar, s.odeme_turu, s.satis_tarihi, COALESCE(s.notlar, '') AS notlar
            FROM satislar s
            INNER JOIN urunler u ON u.id = s.urun_id
            INNER JOIN markalar mk ON mk.id = u.marka_id
            INNER JOIN musteriler m ON m.id = s.musteri_id";

        public List<Satis> TumunuGetir() => Filtrele(string.Empty, null, null);

        public List<Satis> Filtrele(string arama, DateTime? baslangic, DateTime? bitis)
        {
            var liste = new List<Satis>();
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            var kosullar = new List<string>();
            using var cmd = new MySqlCommand { Connection = conn };

            if (!string.IsNullOrWhiteSpace(arama))
            {
                kosullar.Add("(u.ad LIKE @arama OR u.urun_kodu LIKE @arama OR m.ad_soyad LIKE @arama OR s.odeme_turu LIKE @arama)");
                cmd.Parameters.AddWithValue("@arama", $"%{arama.Trim()}%");
            }

            if (baslangic.HasValue)
            {
                kosullar.Add("s.satis_tarihi >= @baslangic");
                cmd.Parameters.AddWithValue("@baslangic", baslangic.Value.Date);
            }

            if (bitis.HasValue)
            {
                kosullar.Add("s.satis_tarihi < @bitis");
                cmd.Parameters.AddWithValue("@bitis", bitis.Value.Date.AddDays(1));
            }

            var whereSql = kosullar.Count > 0 ? " WHERE " + string.Join(" AND ", kosullar) : "";
            cmd.CommandText = BaseSelect + whereSql + " ORDER BY s.satis_tarihi DESC, s.id DESC;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liste.Add(Map(reader));
            }
            return liste;
        }

        public Satis? IdIleGetir(int id)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            using var cmd = new MySqlCommand(BaseSelect + " WHERE s.id = @id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        public int Ekle(Satis entity)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                // Stoğu kilitle ve kontrol et
                int mevcutStok;
                using (var cmdStok = new MySqlCommand("SELECT stok_adedi FROM urunler WHERE id = @urunId FOR UPDATE;", conn, tx))
                {
                    cmdStok.Parameters.AddWithValue("@urunId", entity.UrunId);
                    var sonuc = cmdStok.ExecuteScalar();
                    if (sonuc == null)
                        throw new InvalidOperationException("Seçilen ürün bulunamadı.");
                    mevcutStok = Convert.ToInt32(sonuc);
                }

                if (mevcutStok < entity.Adet)
                    throw new InvalidOperationException($"Yetersiz stok! Mevcut stok: {mevcutStok} adet.");

                // Stoktan düş
                using (var cmdStokDus = new MySqlCommand("UPDATE urunler SET stok_adedi = stok_adedi - @adet WHERE id = @urunId;", conn, tx))
                {
                    cmdStokDus.Parameters.AddWithValue("@adet", entity.Adet);
                    cmdStokDus.Parameters.AddWithValue("@urunId", entity.UrunId);
                    cmdStokDus.ExecuteNonQuery();
                }

                // Satışı kaydet
                entity.ToplamTutar = entity.Adet * entity.BirimFiyat;
                const string sql = @"INSERT INTO satislar
                    (urun_id, musteri_id, adet, birim_fiyat, toplam_tutar, odeme_turu, satis_tarihi, notlar)
                    VALUES
                    (@urun_id, @musteri_id, @adet, @birim_fiyat, @toplam_tutar, @odeme_turu, @satis_tarihi, @notlar);
                    SELECT LAST_INSERT_ID();";

                int yeniId;
                using (var cmd = new MySqlCommand(sql, conn, tx))
                {
                    ParametreleriEkle(cmd, entity);
                    yeniId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                tx.Commit();
                return yeniId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public bool Guncelle(Satis entity)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                // Eski satış kaydını al
                int eskiUrunId;
                int eskiAdet;
                using (var cmdEski = new MySqlCommand("SELECT urun_id, adet FROM satislar WHERE id = @id FOR UPDATE;", conn, tx))
                {
                    cmdEski.Parameters.AddWithValue("@id", entity.Id);
                    using var r = cmdEski.ExecuteReader();
                    if (!r.Read())
                        return false;
                    eskiUrunId = r.GetInt32("urun_id");
                    eskiAdet = r.GetInt32("adet");
                }

                // Eski adedi eski ürüne iade et
                using (var cmdIade = new MySqlCommand("UPDATE urunler SET stok_adedi = stok_adedi + @adet WHERE id = @urunId;", conn, tx))
                {
                    cmdIade.Parameters.AddWithValue("@adet", eskiAdet);
                    cmdIade.Parameters.AddWithValue("@urunId", eskiUrunId);
                    cmdIade.ExecuteNonQuery();
                }

                // Yeni ürünün stoğunu kontrol et
                int guncelStok;
                using (var cmdStok = new MySqlCommand("SELECT stok_adedi FROM urunler WHERE id = @urunId FOR UPDATE;", conn, tx))
                {
                    cmdStok.Parameters.AddWithValue("@urunId", entity.UrunId);
                    var sonuc = cmdStok.ExecuteScalar();
                    if (sonuc == null)
                        throw new InvalidOperationException("Seçilen ürün bulunamadı.");
                    guncelStok = Convert.ToInt32(sonuc);
                }

                if (guncelStok < entity.Adet)
                    throw new InvalidOperationException($"Yetersiz stok! Bu güncelleme için kullanılabilir stok: {guncelStok} adet.");

                // Yeni adedi yeni üründen düş
                using (var cmdDus = new MySqlCommand("UPDATE urunler SET stok_adedi = stok_adedi - @adet WHERE id = @urunId;", conn, tx))
                {
                    cmdDus.Parameters.AddWithValue("@adet", entity.Adet);
                    cmdDus.Parameters.AddWithValue("@urunId", entity.UrunId);
                    cmdDus.ExecuteNonQuery();
                }

                // Satış kaydını güncelle
                entity.ToplamTutar = entity.Adet * entity.BirimFiyat;
                const string sql = @"UPDATE satislar SET
                    urun_id = @urun_id,
                    musteri_id = @musteri_id,
                    adet = @adet,
                    birim_fiyat = @birim_fiyat,
                    toplam_tutar = @toplam_tutar,
                    odeme_turu = @odeme_turu,
                    satis_tarihi = @satis_tarihi,
                    notlar = @notlar
                    WHERE id = @id;";

                int etkilenen;
                using (var cmd = new MySqlCommand(sql, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", entity.Id);
                    ParametreleriEkle(cmd, entity);
                    etkilenen = cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return etkilenen > 0;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public bool Sil(int id)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                int urunId;
                int adet;
                using (var cmdBul = new MySqlCommand("SELECT urun_id, adet FROM satislar WHERE id = @id FOR UPDATE;", conn, tx))
                {
                    cmdBul.Parameters.AddWithValue("@id", id);
                    using var r = cmdBul.ExecuteReader();
                    if (!r.Read())
                        return false;
                    urunId = r.GetInt32("urun_id");
                    adet = r.GetInt32("adet");
                }

                // Satış iptal edildiği için stoğu iade et
                using (var cmdIade = new MySqlCommand("UPDATE urunler SET stok_adedi = stok_adedi + @adet WHERE id = @urunId;", conn, tx))
                {
                    cmdIade.Parameters.AddWithValue("@adet", adet);
                    cmdIade.Parameters.AddWithValue("@urunId", urunId);
                    cmdIade.ExecuteNonQuery();
                }

                int etkilenen;
                using (var cmdSil = new MySqlCommand("DELETE FROM satislar WHERE id = @id;", conn, tx))
                {
                    cmdSil.Parameters.AddWithValue("@id", id);
                    etkilenen = cmdSil.ExecuteNonQuery();
                }

                tx.Commit();
                return etkilenen > 0;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        private static void ParametreleriEkle(MySqlCommand cmd, Satis s)
        {
            cmd.Parameters.AddWithValue("@urun_id", s.UrunId);
            cmd.Parameters.AddWithValue("@musteri_id", s.MusteriId);
            cmd.Parameters.AddWithValue("@adet", s.Adet);
            cmd.Parameters.AddWithValue("@birim_fiyat", s.BirimFiyat);
            cmd.Parameters.AddWithValue("@toplam_tutar", s.ToplamTutar);
            cmd.Parameters.AddWithValue("@odeme_turu", s.OdemeTuru.Trim());
            cmd.Parameters.AddWithValue("@satis_tarihi", s.SatisTarihi);
            cmd.Parameters.AddWithValue("@notlar", string.IsNullOrWhiteSpace(s.Notlar) ? DBNull.Value : s.Notlar.Trim());
        }

        private static Satis Map(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"),
            UrunId = r.GetInt32("urun_id"),
            UrunKodu = r.GetString("urun_kodu"),
            UrunAdi = r.GetString("urun_adi"),
            MarkaAdi = r.GetString("marka_adi"),
            MusteriId = r.GetInt32("musteri_id"),
            MusteriAdi = r.GetString("musteri_adi"),
            Adet = r.GetInt32("adet"),
            BirimFiyat = r.GetDecimal("birim_fiyat"),
            ToplamTutar = r.GetDecimal("toplam_tutar"),
            OdemeTuru = r.GetString("odeme_turu"),
            SatisTarihi = r.GetDateTime("satis_tarihi"),
            Notlar = r.GetString("notlar")
        };
    }
}
