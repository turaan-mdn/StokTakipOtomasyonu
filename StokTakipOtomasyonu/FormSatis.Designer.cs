namespace StokTakipOtomasyonu
{
    partial class FormSatis
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlAna;
        private System.Windows.Forms.Panel pnlFormKart;
        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblUrun;
        private System.Windows.Forms.ComboBox cmbUrun;
        private System.Windows.Forms.Label lblStokBilgi;
        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.Label lblAdet;
        private System.Windows.Forms.NumericUpDown nudAdet;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.NumericUpDown nudBirimFiyat;
        private System.Windows.Forms.Panel pnlToplam;
        private System.Windows.Forms.Label lblTopBaslik;
        private System.Windows.Forms.Label lblToplamTutar;
        private System.Windows.Forms.Label lblOdeme;
        private System.Windows.Forms.ComboBox cmbOdemeTuru;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label lblNotlar;
        private System.Windows.Forms.TextBox txtNotlar;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Panel pnlListeKart;
        private System.Windows.Forms.Panel pnlFiltreBar;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.CheckBox chkTarihFiltre;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.DataGridView dgvSatislar;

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
            this.dgvSatislar = new System.Windows.Forms.DataGridView();
            this.pnlFiltreBar = new System.Windows.Forms.Panel();
            this.lblOzet = new System.Windows.Forms.Label();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.chkTarihFiltre = new System.Windows.Forms.CheckBox();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.pnlFormKart = new System.Windows.Forms.Panel();
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.txtNotlar = new System.Windows.Forms.TextBox();
            this.lblNotlar = new System.Windows.Forms.Label();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.lblTarih = new System.Windows.Forms.Label();
            this.cmbOdemeTuru = new System.Windows.Forms.ComboBox();
            this.lblOdeme = new System.Windows.Forms.Label();
            this.pnlToplam = new System.Windows.Forms.Panel();
            this.lblToplamTutar = new System.Windows.Forms.Label();
            this.lblTopBaslik = new System.Windows.Forms.Label();
            this.nudBirimFiyat = new System.Windows.Forms.NumericUpDown();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.nudAdet = new System.Windows.Forms.NumericUpDown();
            this.lblAdet = new System.Windows.Forms.Label();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.lblMusteri = new System.Windows.Forms.Label();
            this.lblStokBilgi = new System.Windows.Forms.Label();
            this.cmbUrun = new System.Windows.Forms.ComboBox();
            this.lblUrun = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlAna.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.pnlListeKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).BeginInit();
            this.pnlFiltreBar.SuspendLayout();
            this.pnlFormKart.SuspendLayout();
            this.pnlScroll.SuspendLayout();
            this.pnlToplam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBirimFiyat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).BeginInit();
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
            this.pnlFormKart.Controls.Add(this.pnlScroll);
            this.pnlFormKart.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFormKart.Location = new System.Drawing.Point(18, 18);
            this.pnlFormKart.Name = "pnlFormKart";
            this.pnlFormKart.Padding = new System.Windows.Forms.Padding(16);
            this.pnlFormKart.Size = new System.Drawing.Size(355, 692);
            this.pnlFormKart.TabIndex = 0;
            // 
            // pnlScroll
            // 
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.Controls.Add(this.btnTemizle);
            this.pnlScroll.Controls.Add(this.btnSil);
            this.pnlScroll.Controls.Add(this.btnGuncelle);
            this.pnlScroll.Controls.Add(this.btnKaydet);
            this.pnlScroll.Controls.Add(this.txtNotlar);
            this.pnlScroll.Controls.Add(this.lblNotlar);
            this.pnlScroll.Controls.Add(this.dtpTarih);
            this.pnlScroll.Controls.Add(this.lblTarih);
            this.pnlScroll.Controls.Add(this.cmbOdemeTuru);
            this.pnlScroll.Controls.Add(this.lblOdeme);
            this.pnlScroll.Controls.Add(this.pnlToplam);
            this.pnlScroll.Controls.Add(this.nudBirimFiyat);
            this.pnlScroll.Controls.Add(this.lblFiyat);
            this.pnlScroll.Controls.Add(this.nudAdet);
            this.pnlScroll.Controls.Add(this.lblAdet);
            this.pnlScroll.Controls.Add(this.cmbMusteri);
            this.pnlScroll.Controls.Add(this.lblMusteri);
            this.pnlScroll.Controls.Add(this.lblStokBilgi);
            this.pnlScroll.Controls.Add(this.cmbUrun);
            this.pnlScroll.Controls.Add(this.lblUrun);
            this.pnlScroll.Controls.Add(this.lblBaslik);
            this.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScroll.Location = new System.Drawing.Point(16, 16);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Size = new System.Drawing.Size(321, 658);
            this.pnlScroll.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBaslik.Location = new System.Drawing.Point(2, 4);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(89, 20);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Satış Kaydı";
            // 
            // lblUrun
            // 
            this.lblUrun.AutoSize = true;
            this.lblUrun.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUrun.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUrun.Location = new System.Drawing.Point(2, 34);
            this.lblUrun.Name = "lblUrun";
            this.lblUrun.Size = new System.Drawing.Size(44, 15);
            this.lblUrun.TabIndex = 1;
            this.lblUrun.Text = "Ürün *";
            // 
            // cmbUrun
            // 
            this.cmbUrun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrun.FormattingEnabled = true;
            this.cmbUrun.Location = new System.Drawing.Point(2, 53);
            this.cmbUrun.Name = "cmbUrun";
            this.cmbUrun.Size = new System.Drawing.Size(306, 25);
            this.cmbUrun.TabIndex = 2;
            this.cmbUrun.SelectedIndexChanged += new System.EventHandler(this.CmbUrun_SelectedIndexChanged);
            // 
            // lblStokBilgi
            // 
            this.lblStokBilgi.AutoSize = true;
            this.lblStokBilgi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStokBilgi.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblStokBilgi.Location = new System.Drawing.Point(2, 82);
            this.lblStokBilgi.Name = "lblStokBilgi";
            this.lblStokBilgi.Size = new System.Drawing.Size(119, 15);
            this.lblStokBilgi.TabIndex = 3;
            this.lblStokBilgi.Text = "Mevcut Stok: - adet";
            // 
            // lblMusteri
            // 
            this.lblMusteri.AutoSize = true;
            this.lblMusteri.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMusteri.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblMusteri.Location = new System.Drawing.Point(2, 106);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.Size = new System.Drawing.Size(61, 15);
            this.lblMusteri.TabIndex = 4;
            this.lblMusteri.Text = "Müşteri *";
            // 
            // cmbMusteri
            // 
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.FormattingEnabled = true;
            this.cmbMusteri.Location = new System.Drawing.Point(2, 125);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(306, 25);
            this.cmbMusteri.TabIndex = 5;
            // 
            // lblAdet
            // 
            this.lblAdet.AutoSize = true;
            this.lblAdet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAdet.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAdet.Location = new System.Drawing.Point(2, 159);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Size = new System.Drawing.Size(44, 15);
            this.lblAdet.TabIndex = 6;
            this.lblAdet.Text = "Adet *";
            // 
            // nudAdet
            // 
            this.nudAdet.Location = new System.Drawing.Point(2, 178);
            this.nudAdet.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudAdet.Name = "nudAdet";
            this.nudAdet.Size = new System.Drawing.Size(100, 24);
            this.nudAdet.TabIndex = 7;
            this.nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudAdet.ValueChanged += new System.EventHandler(this.NudAdet_ValueChanged);
            // 
            // lblFiyat
            // 
            this.lblFiyat.AutoSize = true;
            this.lblFiyat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiyat.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblFiyat.Location = new System.Drawing.Point(116, 159);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(102, 15);
            this.lblFiyat.TabIndex = 8;
            this.lblFiyat.Text = "Birim Fiyat (₺) *";
            // 
            // nudBirimFiyat
            // 
            this.nudBirimFiyat.DecimalPlaces = 2;
            this.nudBirimFiyat.Location = new System.Drawing.Point(116, 178);
            this.nudBirimFiyat.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.nudBirimFiyat.Name = "nudBirimFiyat";
            this.nudBirimFiyat.Size = new System.Drawing.Size(192, 24);
            this.nudBirimFiyat.TabIndex = 9;
            this.nudBirimFiyat.ThousandsSeparator = true;
            this.nudBirimFiyat.ValueChanged += new System.EventHandler(this.NudBirimFiyat_ValueChanged);
            // 
            // pnlToplam
            // 
            this.pnlToplam.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.pnlToplam.Controls.Add(this.lblToplamTutar);
            this.pnlToplam.Controls.Add(this.lblTopBaslik);
            this.pnlToplam.Location = new System.Drawing.Point(2, 214);
            this.pnlToplam.Name = "pnlToplam";
            this.pnlToplam.Size = new System.Drawing.Size(306, 48);
            this.pnlToplam.TabIndex = 10;
            // 
            // lblTopBaslik
            // 
            this.lblTopBaslik.AutoSize = true;
            this.lblTopBaslik.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblTopBaslik.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblTopBaslik.Location = new System.Drawing.Point(10, 6);
            this.lblTopBaslik.Name = "lblTopBaslik";
            this.lblTopBaslik.Size = new System.Drawing.Size(86, 12);
            this.lblTopBaslik.TabIndex = 0;
            this.lblTopBaslik.Text = "TOPLAM TUTAR";
            // 
            // lblToplamTutar
            // 
            this.lblToplamTutar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblToplamTutar.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblToplamTutar.Location = new System.Drawing.Point(10, 20);
            this.lblToplamTutar.Name = "lblToplamTutar";
            this.lblToplamTutar.Size = new System.Drawing.Size(286, 22);
            this.lblToplamTutar.TabIndex = 1;
            this.lblToplamTutar.Text = "0,00 ₺";
            // 
            // lblOdeme
            // 
            this.lblOdeme.AutoSize = true;
            this.lblOdeme.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOdeme.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblOdeme.Location = new System.Drawing.Point(2, 272);
            this.lblOdeme.Name = "lblOdeme";
            this.lblOdeme.Size = new System.Drawing.Size(92, 15);
            this.lblOdeme.TabIndex = 11;
            this.lblOdeme.Text = "Ödeme Türü *";
            // 
            // cmbOdemeTuru
            // 
            this.cmbOdemeTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeTuru.FormattingEnabled = true;
            this.cmbOdemeTuru.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "Taksitli Kredi Kartı", "Havale/EFT" });
            this.cmbOdemeTuru.Location = new System.Drawing.Point(2, 291);
            this.cmbOdemeTuru.Name = "cmbOdemeTuru";
            this.cmbOdemeTuru.Size = new System.Drawing.Size(306, 25);
            this.cmbOdemeTuru.TabIndex = 12;
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTarih.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTarih.Location = new System.Drawing.Point(2, 325);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(83, 15);
            this.lblTarih.TabIndex = 13;
            this.lblTarih.Text = "Satış Tarihi *";
            // 
            // dtpTarih
            // 
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(2, 344);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(306, 24);
            this.dtpTarih.TabIndex = 14;
            // 
            // lblNotlar
            // 
            this.lblNotlar.AutoSize = true;
            this.lblNotlar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNotlar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNotlar.Location = new System.Drawing.Point(2, 377);
            this.lblNotlar.Name = "lblNotlar";
            this.lblNotlar.Size = new System.Drawing.Size(43, 15);
            this.lblNotlar.TabIndex = 15;
            this.lblNotlar.Text = "Notlar";
            // 
            // txtNotlar
            // 
            this.txtNotlar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotlar.Location = new System.Drawing.Point(2, 396);
            this.txtNotlar.Multiline = true;
            this.txtNotlar.Name = "txtNotlar";
            this.txtNotlar.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotlar.Size = new System.Drawing.Size(306, 58);
            this.txtNotlar.TabIndex = 16;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(2, 468);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(148, 36);
            this.btnKaydet.TabIndex = 17;
            this.btnKaydet.Text = "Satış Kaydet";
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
            this.btnGuncelle.Location = new System.Drawing.Point(160, 468);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(148, 36);
            this.btnGuncelle.TabIndex = 18;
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
            this.btnSil.Location = new System.Drawing.Point(2, 512);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(148, 36);
            this.btnSil.TabIndex = 19;
            this.btnSil.Text = "İptal / Sil";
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
            this.btnTemizle.Location = new System.Drawing.Point(160, 512);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(148, 36);
            this.btnTemizle.TabIndex = 20;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
            // 
            // pnlSag
            // 
            this.pnlSag.Controls.Add(this.pnlListeKart);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSag.Location = new System.Drawing.Point(373, 18);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.pnlSag.Size = new System.Drawing.Size(701, 692);
            this.pnlSag.TabIndex = 1;
            // 
            // pnlListeKart
            // 
            this.pnlListeKart.BackColor = System.Drawing.Color.White;
            this.pnlListeKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlListeKart.Controls.Add(this.dgvSatislar);
            this.pnlListeKart.Controls.Add(this.pnlFiltreBar);
            this.pnlListeKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListeKart.Location = new System.Drawing.Point(14, 0);
            this.pnlListeKart.Name = "pnlListeKart";
            this.pnlListeKart.Padding = new System.Windows.Forms.Padding(14);
            this.pnlListeKart.Size = new System.Drawing.Size(687, 692);
            this.pnlListeKart.TabIndex = 0;
            // 
            // pnlFiltreBar
            // 
            this.pnlFiltreBar.Controls.Add(this.lblOzet);
            this.pnlFiltreBar.Controls.Add(this.dtpBitis);
            this.pnlFiltreBar.Controls.Add(this.dtpBaslangic);
            this.pnlFiltreBar.Controls.Add(this.chkTarihFiltre);
            this.pnlFiltreBar.Controls.Add(this.txtAra);
            this.pnlFiltreBar.Controls.Add(this.lblAra);
            this.pnlFiltreBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltreBar.Location = new System.Drawing.Point(14, 14);
            this.pnlFiltreBar.Name = "pnlFiltreBar";
            this.pnlFiltreBar.Size = new System.Drawing.Size(657, 58);
            this.pnlFiltreBar.TabIndex = 0;
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAra.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAra.Location = new System.Drawing.Point(0, 0);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(173, 15);
            this.lblAra.TabIndex = 0;
            this.lblAra.Text = "Ara (Ürün / Müşteri / Ödeme)";
            // 
            // txtAra
            // 
            this.txtAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAra.Location = new System.Drawing.Point(0, 20);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(185, 24);
            this.txtAra.TabIndex = 1;
            this.txtAra.TextChanged += new System.EventHandler(this.Filtre_Changed);
            // 
            // chkTarihFiltre
            // 
            this.chkTarihFiltre.AutoSize = true;
            this.chkTarihFiltre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkTarihFiltre.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.chkTarihFiltre.Location = new System.Drawing.Point(195, 22);
            this.chkTarihFiltre.Name = "chkTarihFiltre";
            this.chkTarihFiltre.Size = new System.Drawing.Size(92, 19);
            this.chkTarihFiltre.TabIndex = 2;
            this.chkTarihFiltre.Text = "Tarih Filtresi";
            this.chkTarihFiltre.UseVisualStyleBackColor = true;
            this.chkTarihFiltre.CheckedChanged += new System.EventHandler(this.ChkTarihFiltre_CheckedChanged);
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Enabled = false;
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(293, 20);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(98, 24);
            this.dtpBaslangic.TabIndex = 3;
            this.dtpBaslangic.ValueChanged += new System.EventHandler(this.Filtre_Changed);
            // 
            // dtpBitis
            // 
            this.dtpBitis.Enabled = false;
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(397, 20);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(98, 24);
            this.dtpBitis.TabIndex = 4;
            this.dtpBitis.ValueChanged += new System.EventHandler(this.Filtre_Changed);
            // 
            // lblOzet
            // 
            this.lblOzet.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblOzet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOzet.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.lblOzet.Location = new System.Drawing.Point(497, 0);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Padding = new System.Windows.Forms.Padding(0, 0, 4, 8);
            this.lblOzet.Size = new System.Drawing.Size(160, 58);
            this.lblOzet.TabIndex = 5;
            this.lblOzet.Text = "0 satış | 0,00 ₺";
            this.lblOzet.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // dgvSatislar
            // 
            this.dgvSatislar.AllowUserToAddRows = false;
            this.dgvSatislar.AllowUserToDeleteRows = false;
            this.dgvSatislar.AllowUserToResizeRows = false;
            altCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            altCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            altCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            altCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.dgvSatislar.AlternatingRowsDefaultCellStyle = altCellStyle;
            this.dgvSatislar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSatislar.BackgroundColor = System.Drawing.Color.White;
            this.dgvSatislar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSatislar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSatislar.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvSatislar.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvSatislar.ColumnHeadersHeight = 36;
            this.dgvSatislar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.dgvSatislar.DefaultCellStyle = cellStyle;
            this.dgvSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSatislar.EnableHeadersVisualStyles = false;
            this.dgvSatislar.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvSatislar.Location = new System.Drawing.Point(14, 72);
            this.dgvSatislar.MultiSelect = false;
            this.dgvSatislar.Name = "dgvSatislar";
            this.dgvSatislar.ReadOnly = true;
            this.dgvSatislar.RowHeadersVisible = false;
            this.dgvSatislar.RowTemplate.Height = 32;
            this.dgvSatislar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSatislar.Size = new System.Drawing.Size(657, 604);
            this.dgvSatislar.TabIndex = 1;
            this.dgvSatislar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvSatislar_CellClick);
            // 
            // FormSatis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1092, 728);
            this.Controls.Add(this.pnlAna);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.Name = "FormSatis";
            this.Text = "Satış İşlemleri";
            this.Load += new System.EventHandler(this.FormSatis_Load);
            this.pnlAna.ResumeLayout(false);
            this.pnlSag.ResumeLayout(false);
            this.pnlListeKart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).EndInit();
            this.pnlFiltreBar.ResumeLayout(false);
            this.pnlFiltreBar.PerformLayout();
            this.pnlFormKart.ResumeLayout(false);
            this.pnlScroll.ResumeLayout(false);
            this.pnlScroll.PerformLayout();
            this.pnlToplam.ResumeLayout(false);
            this.pnlToplam.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBirimFiyat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
