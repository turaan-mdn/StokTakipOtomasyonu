using MySqlConnector;
using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Repositories
{
    public class KategoriRepository : IRepository<Kategori>
    {
        public List<Kategori> TumunuGetir()
        {
            var liste = new List<Kategori>();
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"SELECT id, ad, COALESCE(aciklama, '') AS aciklama, olusturma_tarihi
                                 FROM kategoriler
                                 ORDER BY ad ASC;";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liste.Add(Map(reader));
            }
            return liste;
        }

        public Kategori? IdIleGetir(int id)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"SELECT id, ad, COALESCE(aciklama, '') AS aciklama, olusturma_tarihi
                                 FROM kategoriler WHERE id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        public bool AdVarMi(string ad, int haricId = 0)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = "SELECT COUNT(*) FROM kategoriler WHERE LOWER(ad) = LOWER(@ad) AND id <> @haricId;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ad", ad.Trim());
            cmd.Parameters.AddWithValue("@haricId", haricId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool UrunlerdeKullaniliyorMu(int kategoriId)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = "SELECT COUNT(*) FROM urunler WHERE kategori_id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", kategoriId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public int Ekle(Kategori entity)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"INSERT INTO kategoriler (ad, aciklama)
                                 VALUES (@ad, @aciklama);
                                 SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ad", entity.Ad.Trim());
            cmd.Parameters.AddWithValue("@aciklama", string.IsNullOrWhiteSpace(entity.Aciklama) ? DBNull.Value : entity.Aciklama.Trim());
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Guncelle(Kategori entity)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"UPDATE kategoriler
                                 SET ad = @ad, aciklama = @aciklama
                                 WHERE id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", entity.Id);
            cmd.Parameters.AddWithValue("@ad", entity.Ad.Trim());
            cmd.Parameters.AddWithValue("@aciklama", string.IsNullOrWhiteSpace(entity.Aciklama) ? DBNull.Value : entity.Aciklama.Trim());
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Sil(int id)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = "DELETE FROM kategoriler WHERE id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static Kategori Map(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"),
            Ad = r.GetString("ad"),
            Aciklama = r.GetString("aciklama"),
            OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
        };
    }
}
