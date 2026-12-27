namespace StokTakipOtomasyonu.Models
{
    public class Musteri
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; }

        public override string ToString() => $"{AdSoyad} ({Telefon})";
    }
}
