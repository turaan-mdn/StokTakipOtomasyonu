namespace StokTakipOtomasyonu.Models
{
    public class Urun
    {
        public int Id { get; set; }
        public string UrunKodu { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public int KategoriId { get; set; }
        public string KategoriAdi { get; set; } = string.Empty;
        public int MarkaId { get; set; }
        public string MarkaAdi { get; set; } = string.Empty;
        public string EnerjiSinifi { get; set; } = "A";
        public decimal Fiyat { get; set; }
        public int StokAdedi { get; set; }
        public int KritikStok { get; set; } = 5;
        public int GarantiAy { get; set; } = 24;
        public string Aciklama { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; }

        public decimal ToplamStokDegeri => Fiyat * StokAdedi;
        public bool KritikStoktaMi => StokAdedi <= KritikStok;
        public string ListeEtiketi => $"{UrunKodu} - {MarkaAdi} {Ad} (Stok: {StokAdedi})";

        public override string ToString() => ListeEtiketi;
    }
}
