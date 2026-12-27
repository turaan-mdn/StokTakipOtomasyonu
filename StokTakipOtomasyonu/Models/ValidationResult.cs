namespace StokTakipOtomasyonu.Models
{
    public class ValidationResult
    {
        public List<string> Hatalar { get; } = new();
        public bool GecerliMi => Hatalar.Count == 0;
        public string HataMesaji => string.Join(Environment.NewLine + "• ", Hatalar.Select((h, i) => i == 0 ? "• " + h : h));

        public void HataEkle(string mesaj)
        {
            if (!string.IsNullOrWhiteSpace(mesaj))
                Hatalar.Add(mesaj);
        }

        public static ValidationResult Basarili() => new();
    }

    public class IslemSonucu
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; } = string.Empty;
        public int? EklenenId { get; set; }

        public static IslemSonucu Ok(string mesaj, int? eklenenId = null) =>
            new() { Basarili = true, Mesaj = mesaj, EklenenId = eklenenId };

        public static IslemSonucu Hata(string mesaj) =>
            new() { Basarili = false, Mesaj = mesaj };
    }

    public class DbConfig
    {
        public string Server { get; set; } = "localhost";
        public uint Port { get; set; } = 3306;
        public string Database { get; set; } = "beyaz_esya_stok";
        public string UserId { get; set; } = "root";
        public string Password { get; set; } = "";
    }
}
