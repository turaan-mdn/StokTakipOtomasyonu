using MySqlConnector;
using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Repositories
{
    public class MusteriRepository : IRepository<Musteri>
    {
        public List<Musteri> TumunuGetir() => Ara(string.Empty);

        public List<Musteri> Ara(string arama)
        {
            var liste = new List<Musteri>();
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            using var cmd = new MySqlCommand { Connection = conn };
            if (string.IsNullOrWhiteSpace(arama))
            {
                cmd.CommandText = @"SELECT id, ad_soyad, telefon, COALESCE(email, '') AS email,
                                           COALESCE(adres, '') AS adres, olusturma_tarihi
                                    FROM musteriler ORDER BY id DESC;";
            }
            else
            {
                cmd.CommandText = @"SELECT id, ad_soyad, telefon, COALESCE(email, '') AS email,
                                           COALESCE(adres, '') AS adres, olusturma_tarihi
                                    FROM musteriler
                                    WHERE ad_soyad LIKE @arama OR telefon LIKE @arama OR email LIKE @arama OR adres LIKE @arama
                                    ORDER BY id DESC;";
                cmd.Parameters.AddWithValue("@arama", $"%{arama.Trim()}%");
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liste.Add(Map(reader));
            }
            return liste;
        }

        public Musteri? IdIleGetir(int id)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"SELECT id, ad_soyad, telefon, COALESCE(email, '') AS email,
                                        COALESCE(adres, '') AS adres, olusturma_tarihi
                                 FROM musteriler WHERE id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        public bool SatislardaKullaniliyorMu(int musteriId)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = "SELECT COUNT(*) FROM satislar WHERE musteri_id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", musteriId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public int Ekle(Musteri entity)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"INSERT INTO musteriler (ad_soyad, telefon, email, adres)
                                 VALUES (@ad_soyad, @telefon, @email, @adres);
                                 SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, conn);
            ParametreleriEkle(cmd, entity);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Guncelle(Musteri entity)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"UPDATE musteriler
                                 SET ad_soyad = @ad_soyad, telefon = @telefon, email = @email, adres = @adres
                                 WHERE id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", entity.Id);
            ParametreleriEkle(cmd, entity);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Sil(int id)
        {
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = "DELETE FROM musteriler WHERE id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static void ParametreleriEkle(MySqlCommand cmd, Musteri m)
        {
            cmd.Parameters.AddWithValue("@ad_soyad", m.AdSoyad.Trim());
            cmd.Parameters.AddWithValue("@telefon", m.Telefon.Trim());
            cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(m.Email) ? DBNull.Value : m.Email.Trim());
            cmd.Parameters.AddWithValue("@adres", string.IsNullOrWhiteSpace(m.Adres) ? DBNull.Value : m.Adres.Trim());
        }

        private static Musteri Map(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"),
            AdSoyad = r.GetString("ad_soyad"),
            Telefon = r.GetString("telefon"),
            Email = r.GetString("email"),
            Adres = r.GetString("adres"),
            OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
        };
    }
}
