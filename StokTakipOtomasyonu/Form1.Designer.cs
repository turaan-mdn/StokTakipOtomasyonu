namespace StokTakipOtomasyonu
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pnlMenu = new Panel();
            btnRapor = new Button();
            btnSatis = new Button();
            btnUrunler = new Button();
            btnAnaSayfa = new Button();
            btnLogo = new Button();
            pnlUst = new Panel();
            button1 = new Button();
            btnAra = new Button();
            txtArama = new TextBox();
            lblAltBaslik = new Label();
            lblBaslik = new Label();
            pnlUrunKart = new Panel();
            label1 = new Label();
            pnlStokKart = new Panel();
            label2 = new Label();
            pnlKritikKart = new Panel();
            label3 = new Label();
            pnlUrunForm = new Panel();
            btnTemizle = new Button();
            btnKaydet = new Button();
            nudFiyat = new NumericUpDown();
            lblFiyat = new Label();
            nudAdet = new NumericUpDown();
            lblAdet = new Label();
            txtMarka = new TextBox();
            lblMarka = new Label();
            cmbKategori = new ComboBox();
            lblKategori = new Label();
            txtUrunAdi = new TextBox();
            lblUrunAdi = new Label();
            lblFormBaslik = new Label();
            dgvUrunler = new DataGridView();
            lblListeBaslik = new Label();
            btnYeniUrun = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            dataGridViewUrunler = new DataGridView();
            panel1 = new Panel();
            label4 = new Label();
            pnlMenu.SuspendLayout();
            pnlUst.SuspendLayout();
            pnlUrunKart.SuspendLayout();
            pnlStokKart.SuspendLayout();
            pnlKritikKart.SuspendLayout();
            pnlUrunForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUrunler).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.MidnightBlue;
            pnlMenu.Controls.Add(btnRapor);
            pnlMenu.Controls.Add(btnSatis);
            pnlMenu.Controls.Add(btnUrunler);
            pnlMenu.Controls.Add(btnAnaSayfa);
            pnlMenu.Controls.Add(btnLogo);
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(200, 750);
            pnlMenu.TabIndex = 1;
            // 
            // btnRapor
            // 
            btnRapor.BackColor = Color.DarkGoldenrod;
            btnRapor.FlatStyle = FlatStyle.Flat;
            btnRapor.ForeColor = Color.White;
            btnRapor.Image = (Image)resources.GetObject("btnRapor.Image");
            btnRapor.ImageAlign = ContentAlignment.MiddleLeft;
            btnRapor.Location = new Point(15, 280);
            btnRapor.Name = "btnRapor";
            btnRapor.Size = new Size(170, 45);
            btnRapor.TabIndex = 2;
            btnRapor.Text = "Stok Raporu";
            btnRapor.UseVisualStyleBackColor = false;
            // 
            // btnSatis
            // 
            btnSatis.BackColor = Color.DarkGoldenrod;
            btnSatis.FlatStyle = FlatStyle.Flat;
            btnSatis.ForeColor = Color.White;
            btnSatis.Image = (Image)resources.GetObject("btnSatis.Image");
            btnSatis.ImageAlign = ContentAlignment.MiddleLeft;
            btnSatis.Location = new Point(15, 220);
            btnSatis.Name = "btnSatis";
            btnSatis.Size = new Size(170, 45);
            btnSatis.TabIndex = 3;
            btnSatis.Text = "Satış İşlemleri";
            btnSatis.UseVisualStyleBackColor = false;
            // 
            // btnUrunler
            // 
            btnUrunler.BackColor = Color.DarkGoldenrod;
            btnUrunler.FlatStyle = FlatStyle.Flat;
            btnUrunler.ForeColor = Color.White;
            btnUrunler.Image = (Image)resources.GetObject("btnUrunler.Image");
            btnUrunler.ImageAlign = ContentAlignment.MiddleLeft;
            btnUrunler.Location = new Point(15, 160);
            btnUrunler.Name = "btnUrunler";
            btnUrunler.Size = new Size(170, 45);
            btnUrunler.TabIndex = 2;
            btnUrunler.Text = "Ürünler";
            btnUrunler.UseVisualStyleBackColor = false;
            // 
            // btnAnaSayfa
            // 
            btnAnaSayfa.BackColor = Color.DarkGoldenrod;
            btnAnaSayfa.FlatStyle = FlatStyle.Flat;
            btnAnaSayfa.ForeColor = Color.White;
            btnAnaSayfa.Image = (Image)resources.GetObject("btnAnaSayfa.Image");
            btnAnaSayfa.ImageAlign = ContentAlignment.MiddleLeft;
            btnAnaSayfa.Location = new Point(15, 100);
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.Size = new Size(170, 45);
            btnAnaSayfa.TabIndex = 1;
            btnAnaSayfa.Text = "Ana Sayfa";
            btnAnaSayfa.UseVisualStyleBackColor = false;
            // 
            // btnLogo
            // 
            btnLogo.BackColor = Color.White;
            btnLogo.FlatStyle = FlatStyle.Flat;
            btnLogo.ForeColor = Color.White;
            btnLogo.Image = (Image)resources.GetObject("btnLogo.Image");
            btnLogo.Location = new Point(69, 24);
            btnLogo.Name = "btnLogo";
            btnLogo.Size = new Size(64, 48);
            btnLogo.TabIndex = 0;
            btnLogo.UseVisualStyleBackColor = false;
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.White;
            pnlUst.Controls.Add(button1);
            pnlUst.Controls.Add(btnAra);
            pnlUst.Controls.Add(txtArama);
            pnlUst.Controls.Add(lblAltBaslik);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Location = new Point(200, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1000, 90);
            pnlUst.TabIndex = 2;
            // 
            // button1
            // 
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(572, 40);
            button1.Name = "button1";
            button1.Size = new Size(32, 26);
            button1.TabIndex = 3;
            button1.UseVisualStyleBackColor = true;
            // 
            // btnAra
            // 
            btnAra.BackColor = Color.DodgerBlue;
            btnAra.FlatStyle = FlatStyle.Flat;
            btnAra.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnAra.ForeColor = Color.White;
            btnAra.Location = new Point(924, 35);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(64, 37);
            btnAra.TabIndex = 2;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = false;
            // 
            // txtArama
            // 
            txtArama.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtArama.Location = new Point(567, 35);
            txtArama.Multiline = true;
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(351, 37);
            txtArama.TabIndex = 1;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Location = new Point(0, 0);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(100, 23);
            lblAltBaslik.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.MidnightBlue;
            lblBaslik.Location = new Point(20, 25);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(303, 37);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Beyaz Eşya Otomasyonu";
            // 
            // pnlUrunKart
            // 
            pnlUrunKart.BackColor = Color.LightBlue;
            pnlUrunKart.Controls.Add(label1);
            pnlUrunKart.Location = new Point(220, 110);
            pnlUrunKart.Name = "pnlUrunKart";
            pnlUrunKart.Size = new Size(290, 100);
            pnlUrunKart.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Image = (Image)resources.GetObject("label1.Image");
            label1.ImageAlign = ContentAlignment.MiddleLeft;
            label1.Location = new Point(28, 15);
            label1.Name = "label1";
            label1.Size = new Size(162, 80);
            label1.TabIndex = 0;
            label1.Text = "                Toplam Ürün\r\n\r\n                           0\r\n\r\n";
            // 
            // pnlStokKart
            // 
            pnlStokKart.BackColor = Color.Aquamarine;
            pnlStokKart.Controls.Add(label2);
            pnlStokKart.Location = new Point(530, 110);
            pnlStokKart.Name = "pnlStokKart";
            pnlStokKart.Size = new Size(290, 100);
            pnlStokKart.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Aquamarine;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Image = (Image)resources.GetObject("label2.Image");
            label2.ImageAlign = ContentAlignment.MiddleLeft;
            label2.Location = new Point(20, 15);
            label2.Name = "label2";
            label2.Size = new Size(169, 80);
            label2.TabIndex = 0;
            label2.Text = "                   Toplam Stok\r\n\r\n                           0\r\n\r\n";
            // 
            // pnlKritikKart
            // 
            pnlKritikKart.BackColor = Color.AntiqueWhite;
            pnlKritikKart.Controls.Add(label3);
            pnlKritikKart.Location = new Point(840, 110);
            pnlKritikKart.Name = "pnlKritikKart";
            pnlKritikKart.Size = new Size(330, 100);
            pnlKritikKart.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.AntiqueWhite;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Image = (Image)resources.GetObject("label3.Image");
            label3.ImageAlign = ContentAlignment.MiddleLeft;
            label3.Location = new Point(20, 15);
            label3.Name = "label3";
            label3.Size = new Size(151, 80);
            label3.TabIndex = 0;
            label3.Text = "                  Kritik Stok\r\n\r\n                        0\r\n\r\n";
            // 
            // pnlUrunForm
            // 
            pnlUrunForm.BackColor = Color.White;
            pnlUrunForm.Controls.Add(btnTemizle);
            pnlUrunForm.Controls.Add(btnKaydet);
            pnlUrunForm.Controls.Add(nudFiyat);
            pnlUrunForm.Controls.Add(lblFiyat);
            pnlUrunForm.Controls.Add(nudAdet);
            pnlUrunForm.Controls.Add(lblAdet);
            pnlUrunForm.Controls.Add(txtMarka);
            pnlUrunForm.Controls.Add(lblMarka);
            pnlUrunForm.Controls.Add(cmbKategori);
            pnlUrunForm.Controls.Add(lblKategori);
            pnlUrunForm.Controls.Add(txtUrunAdi);
            pnlUrunForm.Controls.Add(lblUrunAdi);
            pnlUrunForm.Controls.Add(lblFormBaslik);
            pnlUrunForm.Location = new Point(840, 230);
            pnlUrunForm.Name = "pnlUrunForm";
            pnlUrunForm.Size = new Size(330, 440);
            pnlUrunForm.TabIndex = 6;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(170, 385);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(140, 35);
            btnTemizle.TabIndex = 12;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(16, 385);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(140, 35);
            btnKaydet.TabIndex = 11;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // nudFiyat
            // 
            nudFiyat.DecimalPlaces = 2;
            nudFiyat.Location = new Point(18, 341);
            nudFiyat.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudFiyat.Name = "nudFiyat";
            nudFiyat.Size = new Size(120, 27);
            nudFiyat.TabIndex = 10;
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblFiyat.Location = new Point(15, 315);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(93, 17);
            lblFiyat.TabIndex = 9;
            lblFiyat.Text = "Birim Fiyat( ₺) :";
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(15, 275);
            nudAdet.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(295, 27);
            nudAdet.TabIndex = 8;
            // 
            // lblAdet
            // 
            lblAdet.AutoSize = true;
            lblAdet.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblAdet.Location = new Point(15, 250);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(78, 17);
            lblAdet.TabIndex = 7;
            lblAdet.Text = "Stok Adedi :";
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(15, 210);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(295, 27);
            txtMarka.TabIndex = 6;
            // 
            // lblMarka
            // 
            lblMarka.AutoSize = true;
            lblMarka.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblMarka.Location = new Point(15, 185);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(52, 17);
            lblMarka.TabIndex = 5;
            lblMarka.Text = "Marka :";
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Items.AddRange(new object[] { "Buzdolabı", "Çamaşır Makinesi", "Bulaşık Makinesi", "Fırın", "Kurutma Makinesi", "Derin Dondurucu" });
            cmbKategori.Location = new Point(15, 145);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.RightToLeft = RightToLeft.Yes;
            cmbKategori.Size = new Size(295, 28);
            cmbKategori.TabIndex = 4;
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblKategori.Location = new Point(15, 120);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(65, 17);
            lblKategori.TabIndex = 3;
            lblKategori.Text = "Kategori :";
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.Location = new Point(15, 80);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(293, 27);
            txtUrunAdi.TabIndex = 2;
            // 
            // lblUrunAdi
            // 
            lblUrunAdi.AutoSize = true;
            lblUrunAdi.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblUrunAdi.Location = new Point(15, 55);
            lblUrunAdi.Name = "lblUrunAdi";
            lblUrunAdi.Size = new Size(66, 17);
            lblUrunAdi.TabIndex = 1;
            lblUrunAdi.Text = "Ürün Adı :";
            // 
            // lblFormBaslik
            // 
            lblFormBaslik.AutoSize = true;
            lblFormBaslik.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblFormBaslik.Location = new Point(15, 10);
            lblFormBaslik.Name = "lblFormBaslik";
            lblFormBaslik.Size = new Size(182, 25);
            lblFormBaslik.TabIndex = 0;
            lblFormBaslik.Text = "Ürün Ekle / Düzenle";
            // 
            // dgvUrunler
            // 
            dgvUrunler.AllowUserToAddRows = false;
            dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUrunler.BackgroundColor = Color.White;
            dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUrunler.Location = new Point(220, 230);
            dgvUrunler.Name = "dgvUrunler";
            dgvUrunler.ReadOnly = true;
            dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUrunler.Size = new Size(600, 390);
            dgvUrunler.TabIndex = 7;
            // 
            // lblListeBaslik
            // 
            lblListeBaslik.AutoSize = true;
            lblListeBaslik.BackColor = Color.White;
            lblListeBaslik.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblListeBaslik.ForeColor = Color.MidnightBlue;
            lblListeBaslik.Location = new Point(236, 249);
            lblListeBaslik.Name = "lblListeBaslik";
            lblListeBaslik.Size = new Size(111, 25);
            lblListeBaslik.TabIndex = 8;
            lblListeBaslik.Text = "Ürün Listesi";
            // 
            // btnYeniUrun
            // 
            btnYeniUrun.BackColor = Color.FromArgb(0, 192, 0);
            btnYeniUrun.FlatStyle = FlatStyle.Flat;
            btnYeniUrun.ForeColor = Color.White;
            btnYeniUrun.Location = new Point(220, 635);
            btnYeniUrun.Name = "btnYeniUrun";
            btnYeniUrun.Size = new Size(130, 40);
            btnYeniUrun.TabIndex = 9;
            btnYeniUrun.Text = "Yeni Ürün Ekle";
            btnYeniUrun.UseVisualStyleBackColor = false;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.DodgerBlue;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(360, 635);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(130, 40);
            btnGuncelle.TabIndex = 10;
            btnGuncelle.Text = " Ürün Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Red;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(500, 635);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(130, 40);
            btnSil.TabIndex = 11;
            btnSil.Text = "Ürün Sil";
            btnSil.UseVisualStyleBackColor = false;
            // 
            // dataGridViewUrunler
            // 
            dataGridViewUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUrunler.Location = new Point(238, 284);
            dataGridViewUrunler.Name = "dataGridViewUrunler";
            dataGridViewUrunler.Size = new Size(566, 314);
            dataGridViewUrunler.TabIndex = 12;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Thistle;
            panel1.Controls.Add(label4);
            panel1.Location = new Point(1187, 110);
            panel1.Name = "panel1";
            panel1.Size = new Size(330, 100);
            panel1.TabIndex = 6;
            panel1.Paint += panel1_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Thistle;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Image = (Image)resources.GetObject("label4.Image");
            label4.ImageAlign = ContentAlignment.MiddleLeft;
            label4.Location = new Point(20, 15);
            label4.Name = "label4";
            label4.Size = new Size(181, 60);
            label4.TabIndex = 0;
            label4.Text = "                   Toplam Değer\r\n\r\n\r\n";
            label4.Click += label4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(1500, 948);
            Controls.Add(panel1);
            Controls.Add(dataGridViewUrunler);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnYeniUrun);
            Controls.Add(lblListeBaslik);
            Controls.Add(dgvUrunler);
            Controls.Add(pnlUrunForm);
            Controls.Add(pnlKritikKart);
            Controls.Add(pnlStokKart);
            Controls.Add(pnlUrunKart);
            Controls.Add(pnlUst);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Beyaz Eşya Otomasyonu";
            pnlMenu.ResumeLayout(false);
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlUrunKart.ResumeLayout(false);
            pnlUrunKart.PerformLayout();
            pnlStokKart.ResumeLayout(false);
            pnlStokKart.PerformLayout();
            pnlKritikKart.ResumeLayout(false);
            pnlKritikKart.PerformLayout();
            pnlUrunForm.ResumeLayout(false);
            pnlUrunForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUrunler).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel pnlMenu;
        private Button btnSatis;
        private Button btnUrunler;
        private Button btnAnaSayfa;
        private Button btnLogo;
        private Button btnRapor;
        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Panel pnlUrunKart;
        private Label label1;
        private Panel pnlStokKart;
        private Label label2;
        private Panel pnlKritikKart;
        private Label label3;
        private Panel pnlUrunForm;
        private Label lblFormBaslik;
        private ComboBox cmbKategori;
        private Label lblKategori;
        private TextBox txtUrunAdi;
        private Label lblUrunAdi;
        private Label lblMarka;
        private TextBox txtMarka;
        private NumericUpDown nudAdet;
        private Label lblAdet;
        private Label lblFiyat;
        private NumericUpDown nudFiyat;
        private Button btnTemizle;
        private Button btnKaydet;
        private DataGridView dgvUrunler;
        private Label lblListeBaslik;
        private Button btnYeniUrun;
        private Button btnGuncelle;
        private Button btnSil;
        private DataGridView dataGridViewUrunler;
        private Panel panel1;
        private Label label4;
        private TextBox txtArama;
        private Button btnAra;
        private Button button1;
    }
}
