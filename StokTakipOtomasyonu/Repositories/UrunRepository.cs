using MySqlConnector;
using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Repositories
{
    public class UrunRepository : IRepository<Urun>
    {
        private const string BaseSelect = @"
            SELECT u.id, u.urun_kodu, u.ad, u.kategori_id, k.ad AS kategori_adi,
                   u.marka_id, m.ad AS marka_adi, u.enerji_sinifi, u.fiyat,
                   u.stok_adedi, u.kritik_stok, u.garanti_ay,
                   COALESCE(u.aciklama, '') AS aciklama, u.olusturma_tarihi
            FROM urunler u
            INNER JOIN kategoriler k ON k.id = u.kategori_id
            INNER JOIN markalar m ON m.id = u.marka_id";

        public List<Urun> TumunuGetir() => Filtrele(string.Empty, null, false);

        public List<Urun> Filtrele(string arama, int? kategoriId, bool sadeceKritikStok)
        {
            var liste = new List<Urun>();
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            var kosullar = new List<string>();
            using var cmd = new MySqlCommand { Connection = conn };

            if (!string.IsNullOrWhiteSpace(arama))
            {
                kosullar.Add("(u.urun_kodu LIKE @arama OR u.ad LIKE @arama OR m.ad LIKE @arama OR k.ad LIKE @arama)");
                cmd.Parameters.AddWithValue("@arama", $"%{arama.Trim()}%");
            }

            if (kategoriId.HasValue && kategoriId.Value > 0)
            {
                kosullar.Add("u.kategori_id = @kategoriId");
                cmd.Parameters.AddWithValue("@kategoriId", kategoriId.Value);
            }

            if (sadeceKritikStok)
            {
                kosullar.Add("u.stok_adedi <= u.kritik_stok");
            }

            var whereSql = kosullar.Count > 0 ? " WHERE " + string.Join(" AND ", kosullar) : "";
            cmd.CommandText = BaseSelect + whereSql + " ORDER BY u.id DESC;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liste.Add(Map(reader));
            }
            return liste;
        }

        public Urun? IdIleGetir(int id)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            using var cmd = new MySqlCommand(BaseSelect + " WHERE u.id = @id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        public bool UrunKoduVarMi(string urunKodu, int haricId = 0)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = "SELECT COUNT(*) FROM urunler WHERE LOWER(urun_kodu) = LOWER(@kod) AND id <> @haricId;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@kod", urunKodu.Trim());
            cmd.Parameters.AddWithValue("@haricId", haricId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool SatislardaKullaniliyorMu(int urunId)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = "SELECT COUNT(*) FROM satislar WHERE urun_id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", urunId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public int Ekle(Urun entity)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"INSERT INTO urunler
                (urun_kodu, ad, kategori_id, marka_id, enerji_sinifi, fiyat, stok_adedi, kritik_stok, garanti_ay, aciklama)
                VALUES
                (@urun_kodu, @ad, @kategori_id, @marka_id, @enerji_sinifi, @fiyat, @stok_adedi, @kritik_stok, @garanti_ay, @aciklama);
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            ParametreleriEkle(cmd, entity);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Guncelle(Urun entity)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"UPDATE urunler SET
                urun_kodu = @urun_kodu,
                ad = @ad,
                kategori_id = @kategori_id,
                marka_id = @marka_id,
                enerji_sinifi = @enerji_sinifi,
                fiyat = @fiyat,
                stok_adedi = @stok_adedi,
                kritik_stok = @kritik_stok,
                garanti_ay = @garanti_ay,
                aciklama = @aciklama
                WHERE id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", entity.Id);
            ParametreleriEkle(cmd, entity);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool StokDegistir(int urunId, int fark)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"UPDATE urunler
                                 SET stok_adedi = stok_adedi + @fark
                                 WHERE id = @id AND (stok_adedi + @fark) >= 0;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", urunId);
            cmd.Parameters.AddWithValue("@fark", fark);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Sil(int id)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = "DELETE FROM urunler WHERE id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static void ParametreleriEkle(MySqlCommand cmd, Urun u)
        {
            cmd.Parameters.AddWithValue("@urun_kodu", u.UrunKodu.Trim().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@ad", u.Ad.Trim());
            cmd.Parameters.AddWithValue("@kategori_id", u.KategoriId);
            cmd.Parameters.AddWithValue("@marka_id", u.MarkaId);
            cmd.Parameters.AddWithValue("@enerji_sinifi", u.EnerjiSinifi.Trim());
            cmd.Parameters.AddWithValue("@fiyat", u.Fiyat);
            cmd.Parameters.AddWithValue("@stok_adedi", u.StokAdedi);
            cmd.Parameters.AddWithValue("@kritik_stok", u.KritikStok);
            cmd.Parameters.AddWithValue("@garanti_ay", u.GarantiAy);
            cmd.Parameters.AddWithValue("@aciklama", string.IsNullOrWhiteSpace(u.Aciklama) ? DBNull.Value : u.Aciklama.Trim());
        }

        private static Urun Map(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"),
            UrunKodu = r.GetString("urun_kodu"),
            Ad = r.GetString("ad"),
            KategoriId = r.GetInt32("kategori_id"),
            KategoriAdi = r.GetString("kategori_adi"),
            MarkaId = r.GetInt32("marka_id"),
            MarkaAdi = r.GetString("marka_adi"),
            EnerjiSinifi = r.GetString("enerji_sinifi"),
            Fiyat = r.GetDecimal("fiyat"),
            StokAdedi = r.GetInt32("stok_adedi"),
            KritikStok = r.GetInt32("kritik_stok"),
            GarantiAy = r.GetInt32("garanti_ay"),
            Aciklama = r.GetString("aciklama"),
            OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
        };
    }
}
