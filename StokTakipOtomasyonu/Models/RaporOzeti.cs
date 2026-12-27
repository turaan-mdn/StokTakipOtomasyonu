namespace StokTakipOtomasyonu.Models
{
    public class RaporOzeti
    {
        public int ToplamUrunCesidi { get; set; }
        public int ToplamStokAdedi { get; set; }
        public decimal ToplamStokDegeri { get; set; }
        public int KritikStokSayisi { get; set; }
        public int ToplamMusteriSayisi { get; set; }
        public int ToplamSatisAdedi { get; set; }
        public decimal ToplamCiro { get; set; }
        public decimal BugunkuCiro { get; set; }
        public decimal BuAykiCiro { get; set; }
    }

    public class KategoriStokRaporu
    {
        public string KategoriAdi { get; set; } = string.Empty;
        public int UrunCesidi { get; set; }
        public int ToplamAdet { get; set; }
        public decimal ToplamDeger { get; set; }
    }

    public class CokSatanUrunRaporu
    {
        public string UrunKodu { get; set; } = string.Empty;
        public string UrunAdi { get; set; } = string.Empty;
        public string MarkaAdi { get; set; } = string.Empty;
        public int ToplamSatilanAdet { get; set; }
        public decimal ToplamSatisTutari { get; set; }
    }
}
