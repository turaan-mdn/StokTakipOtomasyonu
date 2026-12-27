using MySqlConnector;
using StokTakipOtomasyonu.Models;

namespace StokTakipOtomasyonu.Repositories
{
    public class RaporRepository
    {
        public RaporOzeti OzetGetir()
        {
            var ozet = new RaporOzeti();
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string urunSql = @"
                SELECT COUNT(*),
                       COALESCE(SUM(stok_adedi), 0),
                       COALESCE(SUM(fiyat * stok_adedi), 0),
                       COALESCE(SUM(CASE WHEN stok_adedi <= kritik_stok THEN 1 ELSE 0 END), 0)
                FROM urunler;";
            using (var cmd = new MySqlCommand(urunSql, conn))
            using (var r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    ozet.ToplamUrunCesidi = Convert.ToInt32(r[0]);
                    ozet.ToplamStokAdedi = Convert.ToInt32(r[1]);
                    ozet.ToplamStokDegeri = Convert.ToDecimal(r[2]);
                    ozet.KritikStokSayisi = Convert.ToInt32(r[3]);
                }
            }

            using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM musteriler;", conn))
            {
                ozet.ToplamMusteriSayisi = Convert.ToInt32(cmd.ExecuteScalar());
            }

            const string satisSql = @"
                SELECT COALESCE(SUM(adet), 0),
                       COALESCE(SUM(toplam_tutar), 0),
                       COALESCE(SUM(CASE WHEN DATE(satis_tarihi) = CURDATE() THEN toplam_tutar ELSE 0 END), 0),
                       COALESCE(SUM(CASE WHEN YEAR(satis_tarihi) = YEAR(CURDATE()) AND MONTH(satis_tarihi) = MONTH(CURDATE()) THEN toplam_tutar ELSE 0 END), 0)
                FROM satislar;";
            using (var cmd = new MySqlCommand(satisSql, conn))
            using (var r = cmd.ExecuteReader())
            {
                if (r.Read())
                {
                    ozet.ToplamSatisAdedi = Convert.ToInt32(r[0]);
                    ozet.ToplamCiro = Convert.ToDecimal(r[1]);
                    ozet.BugunkuCiro = Convert.ToDecimal(r[2]);
                    ozet.BuAykiCiro = Convert.ToDecimal(r[3]);
                }
            }

            return ozet;
        }

        public List<KategoriStokRaporu> KategoriBazliStokGetir()
        {
            var liste = new List<KategoriStokRaporu>();
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"
                SELECT k.ad AS kategori_adi,
                       COUNT(u.id) AS urun_cesidi,
                       COALESCE(SUM(u.stok_adedi), 0) AS toplam_adet,
                       COALESCE(SUM(u.fiyat * u.stok_adedi), 0) AS toplam_deger
                FROM kategoriler k
                LEFT JOIN urunler u ON u.kategori_id = k.id
                GROUP BY k.id, k.ad
                ORDER BY toplam_deger DESC, k.ad ASC;";

            using var cmd = new MySqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                liste.Add(new KategoriStokRaporu
                {
                    KategoriAdi = r.GetString("kategori_adi"),
                    UrunCesidi = Convert.ToInt32(r["urun_cesidi"]),
                    ToplamAdet = Convert.ToInt32(r["toplam_adet"]),
                    ToplamDeger = Convert.ToDecimal(r["toplam_deger"])
                });
            }
            return liste;
        }

        public List<CokSatanUrunRaporu> EnCokSatanlariGetir(int limit = 10)
        {
            var liste = new List<CokSatanUrunRaporu>();
            using var conn = Veritabani.BaglantiOlustur();
            conn.Open();

            const string sql = @"
                SELECT u.urun_kodu,
                       u.ad AS urun_adi,
                       m.ad AS marka_adi,
                       SUM(s.adet) AS toplam_adet,
                       SUM(s.toplam_tutar) AS toplam_tutar
                FROM satislar s
                INNER JOIN urunler u ON u.id = s.urun_id
                INNER JOIN markalar m ON m.id = u.marka_id
                GROUP BY u.id, u.urun_kodu, u.ad, m.ad
                ORDER BY toplam_adet DESC, toplam_tutar DESC
                LIMIT @limit;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@limit", limit);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                liste.Add(new CokSatanUrunRaporu
                {
                    UrunKodu = r.GetString("urun_kodu"),
                    UrunAdi = r.GetString("urun_adi"),
                    MarkaAdi = r.GetString("marka_adi"),
                    ToplamSatilanAdet = Convert.ToInt32(r["toplam_adet"]),
                    ToplamSatisTutari = Convert.ToDecimal(r["toplam_tutar"])
                });
            }
            return liste;
        }
    }
}
