namespace StokTakipOtomasyonu
{
    partial class FormUrunler
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlAna;
        private System.Windows.Forms.Panel pnlFormKart;
        private System.Windows.Forms.Panel pnlScrollIcerik;
        private System.Windows.Forms.Label lblFormBaslik;
        private System.Windows.Forms.Label lblUrunKodu;
        private System.Windows.Forms.TextBox txtUrunKodu;
        private System.Windows.Forms.Label lblUrunAdi;
        private System.Windows.Forms.TextBox txtUrunAdi;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.ComboBox cmbMarka;
        private System.Windows.Forms.Label lblEnerji;
        private System.Windows.Forms.ComboBox cmbEnerjiSinifi;
        private System.Windows.Forms.Label lblGaranti;
        private System.Windows.Forms.NumericUpDown nudGaranti;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.NumericUpDown nudFiyat;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.NumericUpDown nudStok;
        private System.Windows.Forms.Label lblKritikStok;
        private System.Windows.Forms.NumericUpDown nudKritikStok;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnStokArtir;
        private System.Windows.Forms.Button btnStokAzalt;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Panel pnlListeKart;
        private System.Windows.Forms.Panel pnlFiltreBar;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblFiltreKategori;
        private System.Windows.Forms.ComboBox cmbFiltreKategori;
        private System.Windows.Forms.CheckBox chkKritikStok;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.DataGridView dgvUrunler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.components = new System.ComponentModel.Container();
            this.pnlAna = new System.Windows.Forms.Panel();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.pnlListeKart = new System.Windows.Forms.Panel();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.pnlFiltreBar = new System.Windows.Forms.Panel();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.chkKritikStok = new System.Windows.Forms.CheckBox();
            this.cmbFiltreKategori = new System.Windows.Forms.ComboBox();
            this.lblFiltreKategori = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.pnlFormKart = new System.Windows.Forms.Panel();
            this.pnlScrollIcerik = new System.Windows.Forms.Panel();
            this.btnStokAzalt = new System.Windows.Forms.Button();
            this.btnStokArtir = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.nudKritikStok = new System.Windows.Forms.NumericUpDown();
            this.lblKritikStok = new System.Windows.Forms.Label();
            this.nudStok = new System.Windows.Forms.NumericUpDown();
            this.lblStok = new System.Windows.Forms.Label();
            this.nudFiyat = new System.Windows.Forms.NumericUpDown();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.nudGaranti = new System.Windows.Forms.NumericUpDown();
            this.lblGaranti = new System.Windows.Forms.Label();
            this.cmbEnerjiSinifi = new System.Windows.Forms.ComboBox();
            this.lblEnerji = new System.Windows.Forms.Label();
            this.cmbMarka = new System.Windows.Forms.ComboBox();
            this.lblMarka = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.txtUrunKodu = new System.Windows.Forms.TextBox();
            this.lblUrunKodu = new System.Windows.Forms.Label();
            this.lblFormBaslik = new System.Windows.Forms.Label();
            this.pnlAna.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.pnlListeKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            this.pnlFiltreBar.SuspendLayout();
            this.pnlFormKart.SuspendLayout();
            this.pnlScrollIcerik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKritikStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiyat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGaranti)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlAna
            // 
            this.pnlAna.Controls.Add(this.pnlSag);
            this.pnlAna.Controls.Add(this.pnlFormKart);
            this.pnlAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAna.Location = new System.Drawing.Point(0, 0);
            this.pnlAna.Name = "pnlAna";
            this.pnlAna.Padding = new System.Windows.Forms.Padding(18);
            this.pnlAna.Size = new System.Drawing.Size(1092, 728);
            this.pnlAna.TabIndex = 0;
            // 
            // pnlFormKart
            // 
            this.pnlFormKart.BackColor = System.Drawing.Color.White;
            this.pnlFormKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFormKart.Controls.Add(this.pnlScrollIcerik);
            this.pnlFormKart.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFormKart.Location = new System.Drawing.Point(18, 18);
            this.pnlFormKart.Name = "pnlFormKart";
            this.pnlFormKart.Padding = new System.Windows.Forms.Padding(16);
            this.pnlFormKart.Size = new System.Drawing.Size(345, 692);
            this.pnlFormKart.TabIndex = 0;
            // 
            // pnlScrollIcerik
            // 
            this.pnlScrollIcerik.AutoScroll = true;
            this.pnlScrollIcerik.Controls.Add(this.btnStokAzalt);
            this.pnlScrollIcerik.Controls.Add(this.btnStokArtir);
            this.pnlScrollIcerik.Controls.Add(this.btnTemizle);
            this.pnlScrollIcerik.Controls.Add(this.btnSil);
            this.pnlScrollIcerik.Controls.Add(this.btnGuncelle);
            this.pnlScrollIcerik.Controls.Add(this.btnKaydet);
            this.pnlScrollIcerik.Controls.Add(this.txtAciklama);
            this.pnlScrollIcerik.Controls.Add(this.lblAciklama);
            this.pnlScrollIcerik.Controls.Add(this.nudKritikStok);
            this.pnlScrollIcerik.Controls.Add(this.lblKritikStok);
            this.pnlScrollIcerik.Controls.Add(this.nudStok);
            this.pnlScrollIcerik.Controls.Add(this.lblStok);
            this.pnlScrollIcerik.Controls.Add(this.nudFiyat);
            this.pnlScrollIcerik.Controls.Add(this.lblFiyat);
            this.pnlScrollIcerik.Controls.Add(this.nudGaranti);
            this.pnlScrollIcerik.Controls.Add(this.lblGaranti);
            this.pnlScrollIcerik.Controls.Add(this.cmbEnerjiSinifi);
            this.pnlScrollIcerik.Controls.Add(this.lblEnerji);
            this.pnlScrollIcerik.Controls.Add(this.cmbMarka);
            this.pnlScrollIcerik.Controls.Add(this.lblMarka);
            this.pnlScrollIcerik.Controls.Add(this.cmbKategori);
            this.pnlScrollIcerik.Controls.Add(this.lblKategori);
            this.pnlScrollIcerik.Controls.Add(this.txtUrunAdi);
            this.pnlScrollIcerik.Controls.Add(this.lblUrunAdi);
            this.pnlScrollIcerik.Controls.Add(this.txtUrunKodu);
            this.pnlScrollIcerik.Controls.Add(this.lblUrunKodu);
            this.pnlScrollIcerik.Controls.Add(this.lblFormBaslik);
            this.pnlScrollIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScrollIcerik.Location = new System.Drawing.Point(16, 16);
            this.pnlScrollIcerik.Name = "pnlScrollIcerik";
            this.pnlScrollIcerik.Size = new System.Drawing.Size(311, 658);
            this.pnlScrollIcerik.TabIndex = 0;
            // 
            // lblFormBaslik
            // 
            this.lblFormBaslik.AutoSize = true;
            this.lblFormBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFormBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblFormBaslik.Location = new System.Drawing.Point(2, 4);
            this.lblFormBaslik.Name = "lblFormBaslik";
            this.lblFormBaslik.Size = new System.Drawing.Size(108, 20);
            this.lblFormBaslik.TabIndex = 0;
            this.lblFormBaslik.Text = "Ürün Bilgileri";
            // 
            // lblUrunKodu
            // 
            this.lblUrunKodu.AutoSize = true;
            this.lblUrunKodu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUrunKodu.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUrunKodu.Location = new System.Drawing.Point(2, 34);
            this.lblUrunKodu.Name = "lblUrunKodu";
            this.lblUrunKodu.Size = new System.Drawing.Size(78, 15);
            this.lblUrunKodu.TabIndex = 1;
            this.lblUrunKodu.Text = "Ürün Kodu *";
            // 
            // txtUrunKodu
            // 
            this.txtUrunKodu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUrunKodu.Location = new System.Drawing.Point(2, 53);
            this.txtUrunKodu.Name = "txtUrunKodu";
            this.txtUrunKodu.Size = new System.Drawing.Size(296, 24);
            this.txtUrunKodu.TabIndex = 2;
            // 
            // lblUrunAdi
            // 
            this.lblUrunAdi.AutoSize = true;
            this.lblUrunAdi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUrunAdi.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUrunAdi.Location = new System.Drawing.Point(2, 84);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Size = new System.Drawing.Size(69, 15);
            this.lblUrunAdi.TabIndex = 3;
            this.lblUrunAdi.Text = "Ürün Adı *";
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUrunAdi.Location = new System.Drawing.Point(2, 103);
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.Size = new System.Drawing.Size(296, 24);
            this.txtUrunAdi.TabIndex = 4;
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKategori.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblKategori.Location = new System.Drawing.Point(2, 134);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(65, 15);
            this.lblKategori.TabIndex = 5;
            this.lblKategori.Text = "Kategori *";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(2, 153);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(296, 25);
            this.cmbKategori.TabIndex = 6;
            // 
            // lblMarka
            // 
            this.lblMarka.AutoSize = true;
            this.lblMarka.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMarka.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblMarka.Location = new System.Drawing.Point(2, 185);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new System.Drawing.Size(53, 15);
            this.lblMarka.TabIndex = 7;
            this.lblMarka.Text = "Marka *";
            // 
            // cmbMarka
            // 
            this.cmbMarka.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMarka.FormattingEnabled = true;
            this.cmbMarka.Location = new System.Drawing.Point(2, 204);
            this.cmbMarka.Name = "cmbMarka";
            this.cmbMarka.Size = new System.Drawing.Size(296, 25);
            this.cmbMarka.TabIndex = 8;
            // 
            // lblEnerji
            // 
            this.lblEnerji.AutoSize = true;
            this.lblEnerji.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEnerji.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEnerji.Location = new System.Drawing.Point(2, 236);
            this.lblEnerji.Name = "lblEnerji";
            this.lblEnerji.Size = new System.Drawing.Size(87, 15);
            this.lblEnerji.TabIndex = 9;
            this.lblEnerji.Text = "Enerji Sınıfı *";
            // 
            // cmbEnerjiSinifi
            // 
            this.cmbEnerjiSinifi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEnerjiSinifi.FormattingEnabled = true;
            this.cmbEnerjiSinifi.Items.AddRange(new object[] { "A+++", "A++", "A+", "A", "B", "C", "D", "E", "F", "G" });
            this.cmbEnerjiSinifi.Location = new System.Drawing.Point(2, 255);
            this.cmbEnerjiSinifi.Name = "cmbEnerjiSinifi";
            this.cmbEnerjiSinifi.Size = new System.Drawing.Size(140, 25);
            this.cmbEnerjiSinifi.TabIndex = 10;
            // 
            // lblGaranti
            // 
            this.lblGaranti.AutoSize = true;
            this.lblGaranti.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGaranti.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblGaranti.Location = new System.Drawing.Point(156, 236);
            this.lblGaranti.Name = "lblGaranti";
            this.lblGaranti.Size = new System.Drawing.Size(78, 15);
            this.lblGaranti.TabIndex = 11;
            this.lblGaranti.Text = "Garanti (Ay)";
            // 
            // nudGaranti
            // 
            this.nudGaranti.Location = new System.Drawing.Point(156, 255);
            this.nudGaranti.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            this.nudGaranti.Name = "nudGaranti";
            this.nudGaranti.Size = new System.Drawing.Size(142, 24);
            this.nudGaranti.TabIndex = 12;
            this.nudGaranti.Value = new decimal(new int[] { 24, 0, 0, 0 });
            // 
            // lblFiyat
            // 
            this.lblFiyat.AutoSize = true;
            this.lblFiyat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiyat.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFiyat.Location = new System.Drawing.Point(2, 288);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(102, 15);
            this.lblFiyat.TabIndex = 13;
            this.lblFiyat.Text = "Birim Fiyat (₺) *";
            // 
            // nudFiyat
            // 
            this.nudFiyat.DecimalPlaces = 2;
            this.nudFiyat.Location = new System.Drawing.Point(2, 307);
            this.nudFiyat.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.nudFiyat.Name = "nudFiyat";
            this.nudFiyat.Size = new System.Drawing.Size(296, 24);
            this.nudFiyat.TabIndex = 14;
            this.nudFiyat.ThousandsSeparator = true;
            // 
            // lblStok
            // 
            this.lblStok.AutoSize = true;
            this.lblStok.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStok.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblStok.Location = new System.Drawing.Point(2, 339);
            this.lblStok.Name = "lblStok";
            this.lblStok.Size = new System.Drawing.Size(80, 15);
            this.lblStok.TabIndex = 15;
            this.lblStok.Text = "Stok Adedi *";
            // 
            // nudStok
            // 
            this.nudStok.Location = new System.Drawing.Point(2, 358);
            this.nudStok.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudStok.Name = "nudStok";
            this.nudStok.Size = new System.Drawing.Size(140, 24);
            this.nudStok.TabIndex = 16;
            // 
            // lblKritikStok
            // 
            this.lblKritikStok.AutoSize = true;
            this.lblKritikStok.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKritikStok.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblKritikStok.Location = new System.Drawing.Point(156, 339);
            this.lblKritikStok.Name = "lblKritikStok";
            this.lblKritikStok.Size = new System.Drawing.Size(102, 15);
            this.lblKritikStok.TabIndex = 17;
            this.lblKritikStok.Text = "Kritik Stok Eşiği";
            // 
            // nudKritikStok
            // 
            this.nudKritikStok.Location = new System.Drawing.Point(156, 358);
            this.nudKritikStok.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudKritikStok.Name = "nudKritikStok";
            this.nudKritikStok.Size = new System.Drawing.Size(142, 24);
            this.nudKritikStok.TabIndex = 18;
            this.nudKritikStok.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAciklama.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAciklama.Location = new System.Drawing.Point(2, 390);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(60, 15);
            this.lblAciklama.TabIndex = 19;
            this.lblAciklama.Text = "Açıklama";
            // 
            // txtAciklama
            // 
            this.txtAciklama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAciklama.Location = new System.Drawing.Point(2, 409);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAciklama.Size = new System.Drawing.Size(296, 58);
            this.txtAciklama.TabIndex = 20;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(2, 478);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(143, 36);
            this.btnKaydet.TabIndex = 21;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(155, 478);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(143, 36);
            this.btnGuncelle.TabIndex = 22;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.BtnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(2, 522);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(143, 36);
            this.btnSil.TabIndex = 23;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.BtnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(155, 522);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(143, 36);
            this.btnTemizle.TabIndex = 24;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
            // 
            // btnStokArtir
            // 
            this.btnStokArtir.BackColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.btnStokArtir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStokArtir.FlatAppearance.BorderSize = 0;
            this.btnStokArtir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStokArtir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStokArtir.ForeColor = System.Drawing.Color.White;
            this.btnStokArtir.Location = new System.Drawing.Point(2, 568);
            this.btnStokArtir.Name = "btnStokArtir";
            this.btnStokArtir.Size = new System.Drawing.Size(143, 32);
            this.btnStokArtir.TabIndex = 25;
            this.btnStokArtir.Text = "+1 Stok Giriş";
            this.btnStokArtir.UseVisualStyleBackColor = false;
            this.btnStokArtir.Click += new System.EventHandler(this.BtnStokArtir_Click);
            // 
            // btnStokAzalt
            // 
            this.btnStokAzalt.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnStokAzalt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStokAzalt.FlatAppearance.BorderSize = 0;
            this.btnStokAzalt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStokAzalt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStokAzalt.ForeColor = System.Drawing.Color.White;
            this.btnStokAzalt.Location = new System.Drawing.Point(155, 568);
            this.btnStokAzalt.Name = "btnStokAzalt";
            this.btnStokAzalt.Size = new System.Drawing.Size(143, 32);
            this.btnStokAzalt.TabIndex = 26;
            this.btnStokAzalt.Text = "-1 Stok Çıkış";
            this.btnStokAzalt.UseVisualStyleBackColor = false;
            this.btnStokAzalt.Click += new System.EventHandler(this.BtnStokAzalt_Click);
            // 
            // pnlSag
            // 
            this.pnlSag.Controls.Add(this.pnlListeKart);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSag.Location = new System.Drawing.Point(363, 18);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.pnlSag.Size = new System.Drawing.Size(711, 692);
            this.pnlSag.TabIndex = 1;
            // 
            // pnlListeKart
            // 
            this.pnlListeKart.BackColor = System.Drawing.Color.White;
            this.pnlListeKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlListeKart.Controls.Add(this.dgvUrunler);
            this.pnlListeKart.Controls.Add(this.pnlFiltreBar);
            this.pnlListeKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListeKart.Location = new System.Drawing.Point(14, 0);
            this.pnlListeKart.Name = "pnlListeKart";
            this.pnlListeKart.Padding = new System.Windows.Forms.Padding(14);
            this.pnlListeKart.Size = new System.Drawing.Size(697, 692);
            this.pnlListeKart.TabIndex = 0;
            // 
            // pnlFiltreBar
            // 
            this.pnlFiltreBar.Controls.Add(this.lblKayitSayisi);
            this.pnlFiltreBar.Controls.Add(this.chkKritikStok);
            this.pnlFiltreBar.Controls.Add(this.cmbFiltreKategori);
            this.pnlFiltreBar.Controls.Add(this.lblFiltreKategori);
            this.pnlFiltreBar.Controls.Add(this.txtAra);
            this.pnlFiltreBar.Controls.Add(this.lblAra);
            this.pnlFiltreBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltreBar.Location = new System.Drawing.Point(14, 14);
            this.pnlFiltreBar.Name = "pnlFiltreBar";
            this.pnlFiltreBar.Size = new System.Drawing.Size(667, 56);
            this.pnlFiltreBar.TabIndex = 0;
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAra.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAra.Location = new System.Drawing.Point(0, 0);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(134, 15);
            this.lblAra.TabIndex = 0;
            this.lblAra.Text = "Ara (Kod / Ad / Marka)";
            // 
            // txtAra
            // 
            this.txtAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAra.Location = new System.Drawing.Point(0, 20);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(210, 24);
            this.txtAra.TabIndex = 1;
            this.txtAra.TextChanged += new System.EventHandler(this.Filtre_Changed);
            // 
            // lblFiltreKategori
            // 
            this.lblFiltreKategori.AutoSize = true;
            this.lblFiltreKategori.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltreKategori.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFiltreKategori.Location = new System.Drawing.Point(224, 0);
            this.lblFiltreKategori.Name = "lblFiltreKategori";
            this.lblFiltreKategori.Size = new System.Drawing.Size(96, 15);
            this.lblFiltreKategori.TabIndex = 2;
            this.lblFiltreKategori.Text = "Kategori Filtresi";
            // 
            // cmbFiltreKategori
            // 
            this.cmbFiltreKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltreKategori.FormattingEnabled = true;
            this.cmbFiltreKategori.Location = new System.Drawing.Point(224, 20);
            this.cmbFiltreKategori.Name = "cmbFiltreKategori";
            this.cmbFiltreKategori.Size = new System.Drawing.Size(165, 25);
            this.cmbFiltreKategori.TabIndex = 3;
            this.cmbFiltreKategori.SelectedIndexChanged += new System.EventHandler(this.Filtre_Changed);
            // 
            // chkKritikStok
            // 
            this.chkKritikStok.AutoSize = true;
            this.chkKritikStok.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkKritikStok.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.chkKritikStok.Location = new System.Drawing.Point(402, 23);
            this.chkKritikStok.Name = "chkKritikStok";
            this.chkKritikStok.Size = new System.Drawing.Size(130, 19);
            this.chkKritikStok.TabIndex = 4;
            this.chkKritikStok.Text = "Sadece Kritik Stok";
            this.chkKritikStok.UseVisualStyleBackColor = true;
            this.chkKritikStok.CheckedChanged += new System.EventHandler(this.Filtre_Changed);
            // 
            // lblKayitSayisi
            // 
            this.lblKayitSayisi.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKayitSayisi.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblKayitSayisi.Location = new System.Drawing.Point(547, 0);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Padding = new System.Windows.Forms.Padding(0, 0, 4, 8);
            this.lblKayitSayisi.Size = new System.Drawing.Size(120, 56);
            this.lblKayitSayisi.TabIndex = 5;
            this.lblKayitSayisi.Text = "Toplam: 0 kayıt";
            this.lblKayitSayisi.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // dgvUrunler
            // 
            this.dgvUrunler.AllowUserToAddRows = false;
            this.dgvUrunler.AllowUserToDeleteRows = false;
            this.dgvUrunler.AllowUserToResizeRows = false;
            altCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            altCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            altCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            altCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.dgvUrunler.AlternatingRowsDefaultCellStyle = altCellStyle;
            this.dgvUrunler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUrunler.BackgroundColor = System.Drawing.Color.White;
            this.dgvUrunler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUrunler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvUrunler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvUrunler.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvUrunler.ColumnHeadersHeight = 36;
            this.dgvUrunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.dgvUrunler.DefaultCellStyle = cellStyle;
            this.dgvUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUrunler.EnableHeadersVisualStyles = false;
            this.dgvUrunler.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvUrunler.Location = new System.Drawing.Point(14, 70);
            this.dgvUrunler.MultiSelect = false;
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.ReadOnly = true;
            this.dgvUrunler.RowHeadersVisible = false;
            this.dgvUrunler.RowTemplate.Height = 32;
            this.dgvUrunler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUrunler.Size = new System.Drawing.Size(667, 606);
            this.dgvUrunler.TabIndex = 1;
            this.dgvUrunler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvUrunler_CellClick);
            this.dgvUrunler.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.DgvUrunler_RowPrePaint);
            // 
            // FormUrunler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1092, 728);
            this.Controls.Add(this.pnlAna);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.Name = "FormUrunler";
            this.Text = "Ürün & Stok Yönetimi";
            this.Load += new System.EventHandler(this.FormUrunler_Load);
            this.pnlAna.ResumeLayout(false);
            this.pnlSag.ResumeLayout(false);
            this.pnlListeKart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            this.pnlFiltreBar.ResumeLayout(false);
            this.pnlFiltreBar.PerformLayout();
            this.pnlFormKart.ResumeLayout(false);
            this.pnlScrollIcerik.ResumeLayout(false);
            this.pnlScrollIcerik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKritikStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiyat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGaranti)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
