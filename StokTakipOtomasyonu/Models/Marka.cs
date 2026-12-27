namespace StokTakipOtomasyonu.Models
{
    public class Marka
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Ulke { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; }

        public override string ToString() => Ad;
    }
}
