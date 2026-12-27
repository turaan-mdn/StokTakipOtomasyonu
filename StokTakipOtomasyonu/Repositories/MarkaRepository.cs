using MySqlConnector;
using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Repositories
{
    public class MarkaRepository : IRepository<Marka>
    {
        public List<Marka> TumunuGetir()
        {
            var liste = new List<Marka>();
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"SELECT id, ad, COALESCE(ulke, '') AS ulke, olusturma_tarihi
                                 FROM markalar
                                 ORDER BY ad ASC;";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liste.Add(Map(reader));
            }
            return liste;
        }

        public Marka? IdIleGetir(int id)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"SELECT id, ad, COALESCE(ulke, '') AS ulke, olusturma_tarihi
                                 FROM markalar WHERE id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        public bool AdVarMi(string ad, int haricId = 0)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = "SELECT COUNT(*) FROM markalar WHERE LOWER(ad) = LOWER(@ad) AND id <> @haricId;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ad", ad.Trim());
            cmd.Parameters.AddWithValue("@haricId", haricId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool UrunlerdeKullaniliyorMu(int markaId)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = "SELECT COUNT(*) FROM urunler WHERE marka_id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", markaId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public int Ekle(Marka entity)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"INSERT INTO markalar (ad, ulke)
                                 VALUES (@ad, @ulke);
                                 SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ad", entity.Ad.Trim());
            cmd.Parameters.AddWithValue("@ulke", string.IsNullOrWhiteSpace(entity.Ulke) ? DBNull.Value : entity.Ulke.Trim());
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Guncelle(Marka entity)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"UPDATE markalar
                                 SET ad = @ad, ulke = @ulke
                                 WHERE id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", entity.Id);
            cmd.Parameters.AddWithValue("@ad", entity.Ad.Trim());
            cmd.Parameters.AddWithValue("@ulke", string.IsNullOrWhiteSpace(entity.Ulke) ? DBNull.Value : entity.Ulke.Trim());
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Sil(int id)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = "DELETE FROM markalar WHERE id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static Marka Map(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"),
            Ad = r.GetString("ad"),
            Ulke = r.GetString("ulke"),
            OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
        };
    }
}
