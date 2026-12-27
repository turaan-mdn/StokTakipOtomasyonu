namespace StokTakipOtomasyonu
{
    partial class FormMusteriler
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlAna;
        private System.Windows.Forms.Panel pnlFormKart;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Panel pnlListeKart;
        private System.Windows.Forms.Panel pnlUstBar;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.DataGridView dgvMusteriler;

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
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            this.pnlUstBar = new System.Windows.Forms.Panel();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.pnlFormKart = new System.Windows.Forms.Panel();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlAna.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.pnlListeKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            this.pnlUstBar.SuspendLayout();
            this.pnlFormKart.SuspendLayout();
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
            this.pnlFormKart.Controls.Add(this.btnTemizle);
            this.pnlFormKart.Controls.Add(this.btnSil);
            this.pnlFormKart.Controls.Add(this.btnGuncelle);
            this.pnlFormKart.Controls.Add(this.btnKaydet);
            this.pnlFormKart.Controls.Add(this.txtAdres);
            this.pnlFormKart.Controls.Add(this.lblAdres);
            this.pnlFormKart.Controls.Add(this.txtEmail);
            this.pnlFormKart.Controls.Add(this.lblEmail);
            this.pnlFormKart.Controls.Add(this.txtTelefon);
            this.pnlFormKart.Controls.Add(this.lblTelefon);
            this.pnlFormKart.Controls.Add(this.txtAdSoyad);
            this.pnlFormKart.Controls.Add(this.lblAdSoyad);
            this.pnlFormKart.Controls.Add(this.lblBaslik);
            this.pnlFormKart.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFormKart.Location = new System.Drawing.Point(18, 18);
            this.pnlFormKart.Name = "pnlFormKart";
            this.pnlFormKart.Padding = new System.Windows.Forms.Padding(16);
            this.pnlFormKart.Size = new System.Drawing.Size(340, 692);
            this.pnlFormKart.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblBaslik.Location = new System.Drawing.Point(18, 16);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(123, 20);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Müşteri Bilgileri";
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAdSoyad.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAdSoyad.Location = new System.Drawing.Point(18, 52);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(70, 15);
            this.lblAdSoyad.TabIndex = 1;
            this.lblAdSoyad.Text = "Ad Soyad *";
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdSoyad.Location = new System.Drawing.Point(18, 72);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(300, 24);
            this.txtAdSoyad.TabIndex = 2;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefon.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTelefon.Location = new System.Drawing.Point(18, 108);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(58, 15);
            this.lblTelefon.TabIndex = 3;
            this.lblTelefon.Text = "Telefon *";
            // 
            // txtTelefon
            // 
            this.txtTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefon.Location = new System.Drawing.Point(18, 128);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.PlaceholderText = "05XX XXX XX XX";
            this.txtTelefon.Size = new System.Drawing.Size(300, 24);
            this.txtTelefon.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEmail.Location = new System.Drawing.Point(18, 164);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(50, 15);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "E-posta";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Location = new System.Drawing.Point(18, 184);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "ornek@mail.com";
            this.txtEmail.Size = new System.Drawing.Size(300, 24);
            this.txtEmail.TabIndex = 6;
            // 
            // lblAdres
            // 
            this.lblAdres.AutoSize = true;
            this.lblAdres.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAdres.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAdres.Location = new System.Drawing.Point(18, 220);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(41, 15);
            this.lblAdres.TabIndex = 7;
            this.lblAdres.Text = "Adres";
            // 
            // txtAdres
            // 
            this.txtAdres.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdres.Location = new System.Drawing.Point(18, 240);
            this.txtAdres.Multiline = true;
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAdres.Size = new System.Drawing.Size(300, 80);
            this.txtAdres.TabIndex = 8;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(18, 336);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(145, 36);
            this.btnKaydet.TabIndex = 9;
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
            this.btnGuncelle.Location = new System.Drawing.Point(173, 336);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(145, 36);
            this.btnGuncelle.TabIndex = 10;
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
            this.btnSil.Location = new System.Drawing.Point(18, 380);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(145, 36);
            this.btnSil.TabIndex = 11;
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
            this.btnTemizle.Location = new System.Drawing.Point(173, 380);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(145, 36);
            this.btnTemizle.TabIndex = 12;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
            // 
            // pnlSag
            // 
            this.pnlSag.Controls.Add(this.pnlListeKart);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSag.Location = new System.Drawing.Point(358, 18);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.pnlSag.Size = new System.Drawing.Size(716, 692);
            this.pnlSag.TabIndex = 1;
            // 
            // pnlListeKart
            // 
            this.pnlListeKart.BackColor = System.Drawing.Color.White;
            this.pnlListeKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlListeKart.Controls.Add(this.dgvMusteriler);
            this.pnlListeKart.Controls.Add(this.pnlUstBar);
            this.pnlListeKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListeKart.Location = new System.Drawing.Point(14, 0);
            this.pnlListeKart.Name = "pnlListeKart";
            this.pnlListeKart.Padding = new System.Windows.Forms.Padding(14);
            this.pnlListeKart.Size = new System.Drawing.Size(702, 692);
            this.pnlListeKart.TabIndex = 0;
            // 
            // pnlUstBar
            // 
            this.pnlUstBar.Controls.Add(this.lblKayitSayisi);
            this.pnlUstBar.Controls.Add(this.txtAra);
            this.pnlUstBar.Controls.Add(this.lblAra);
            this.pnlUstBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstBar.Location = new System.Drawing.Point(14, 14);
            this.pnlUstBar.Name = "pnlUstBar";
            this.pnlUstBar.Size = new System.Drawing.Size(672, 56);
            this.pnlUstBar.TabIndex = 0;
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAra.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAra.Location = new System.Drawing.Point(0, 0);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(242, 15);
            this.lblAra.TabIndex = 0;
            this.lblAra.Text = "Ara (Ad Soyad / Telefon / E-posta / Adres)";
            // 
            // txtAra
            // 
            this.txtAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAra.Location = new System.Drawing.Point(0, 20);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(300, 24);
            this.txtAra.TabIndex = 1;
            this.txtAra.TextChanged += new System.EventHandler(this.TxtAra_TextChanged);
            // 
            // lblKayitSayisi
            // 
            this.lblKayitSayisi.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKayitSayisi.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblKayitSayisi.Location = new System.Drawing.Point(532, 0);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Padding = new System.Windows.Forms.Padding(0, 0, 4, 8);
            this.lblKayitSayisi.Size = new System.Drawing.Size(140, 56);
            this.lblKayitSayisi.TabIndex = 2;
            this.lblKayitSayisi.Text = "Toplam: 0 kayıt";
            this.lblKayitSayisi.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // dgvMusteriler
            // 
            this.dgvMusteriler.AllowUserToAddRows = false;
            this.dgvMusteriler.AllowUserToDeleteRows = false;
            this.dgvMusteriler.AllowUserToResizeRows = false;
            altCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            altCellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            altCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            altCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.dgvMusteriler.AlternatingRowsDefaultCellStyle = altCellStyle;
            this.dgvMusteriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMusteriler.BackgroundColor = System.Drawing.Color.White;
            this.dgvMusteriler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMusteriler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvMusteriler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvMusteriler.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvMusteriler.ColumnHeadersHeight = 36;
            this.dgvMusteriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.dgvMusteriler.DefaultCellStyle = cellStyle;
            this.dgvMusteriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMusteriler.EnableHeadersVisualStyles = false;
            this.dgvMusteriler.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvMusteriler.Location = new System.Drawing.Point(14, 70);
            this.dgvMusteriler.MultiSelect = false;
            this.dgvMusteriler.Name = "dgvMusteriler";
            this.dgvMusteriler.ReadOnly = true;
            this.dgvMusteriler.RowHeadersVisible = false;
            this.dgvMusteriler.RowTemplate.Height = 32;
            this.dgvMusteriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMusteriler.Size = new System.Drawing.Size(672, 606);
            this.dgvMusteriler.TabIndex = 1;
            this.dgvMusteriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvMusteriler_CellClick);
            // 
            // FormMusteriler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1092, 728);
            this.Controls.Add(this.pnlAna);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.Name = "FormMusteriler";
            this.Text = "Müşteri Yönetimi";
            this.Load += new System.EventHandler(this.FormMusteriler_Load);
            this.pnlAna.ResumeLayout(false);
            this.pnlSag.ResumeLayout(false);
            this.pnlListeKart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            this.pnlUstBar.ResumeLayout(false);
            this.pnlUstBar.PerformLayout();
            this.pnlFormKart.ResumeLayout(false);
            this.pnlFormKart.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
