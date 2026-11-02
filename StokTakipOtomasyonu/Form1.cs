using System;
using System.Data;
using MySqlConnector;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace StokTakipOtomasyonu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Form açıldığı an ürünleri listeleme metodunu çağırıyoruz

        }

        private void UrunleriListele()
        {
            // Ortak sınıftan bağlantı cümlemizi alıyoruz
            using (MySqlConnection baglanti = new MySqlConnection(Veritabani.BaglantiCumlesi))
            {
                // Ürünler tablosunu Kategoriler tablosuyla birleştiriyoruz ki kategori adını da görebilelim
                string query = @"SELECT U.Id, U.UrunAdi, K.KategoriAdi, U.AlisFiyati, U.SatisFiyati, U.StokMiktari, U.KritikSeviye 
                                 FROM Urunler U 
                                 LEFT JOIN Kategoriler K ON U.KategoriId = K.Id";

                MySqlDataAdapter da = new MySqlDataAdapter(query, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Verileri formdaki DataGridView bileşenine aktarıyoruz
                dataGridView1.DataSource = dt;

                // İsteğe bağlı: ID sütununu kullanıcıdan gizleyelim
                if (dataGridView1.Columns["Id"] != null)
                    dataGridView1.Columns["Id"].Visible = false;

                // Sütun başlıklarını Türkçeleştirelim
                dataGridView1.Columns["UrunAdi"].HeaderText = "Ürün Adı";
                dataGridView1.Columns["KategoriAdi"].HeaderText = "Kategori";
                dataGridView1.Columns["AlisFiyati"].HeaderText = "Alış Fiyatı (₺)";
                dataGridView1.Columns["SatisFiyati"].HeaderText = "Satış Fiyatı (₺)";
                dataGridView1.Columns["StokMiktari"].HeaderText = "Stok Miktarı";
                dataGridView1.Columns["KritikSeviye"].HeaderText = "Kritik Sınır";
            }
        }

        private void lblAltBaslik_Click(object sender, EventArgs e)
        {

        }

        private void pnlUrunForm_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {

        }
    }
}