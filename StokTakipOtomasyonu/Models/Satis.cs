namespace StokTakipOtomasyonu.Models
{
    public class Satis
    {
        public int Id { get; set; }
        public int UrunId { get; set; }
        public string UrunKodu { get; set; } = string.Empty;
        public string UrunAdi { get; set; } = string.Empty;
        public string MarkaAdi { get; set; } = string.Empty;
        public int MusteriId { get; set; }
        public string MusteriAdi { get; set; } = string.Empty;
        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal ToplamTutar { get; set; }
        public string OdemeTuru { get; set; } = "Nakit";
        public DateTime SatisTarihi { get; set; } = DateTime.Now;
        public string Notlar { get; set; } = string.Empty;
    }
}
