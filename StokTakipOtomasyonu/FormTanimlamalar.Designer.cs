namespace StokTakipOtomasyonu
{
    partial class FormTanimlamalar
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel tlpAna;
        private System.Windows.Forms.Panel pnlKatDis;
        private System.Windows.Forms.Panel pnlKatKart;
        private System.Windows.Forms.Panel pnlKatUst;
        private System.Windows.Forms.Label lblKatBaslik;
        private System.Windows.Forms.Label lblKatAd;
        private System.Windows.Forms.TextBox txtKategoriAd;
        private System.Windows.Forms.Label lblKatAciklama;
        private System.Windows.Forms.TextBox txtKategoriAciklama;
        private System.Windows.Forms.FlowLayoutPanel flpKatButonlar;
        private System.Windows.Forms.Button btnKatKaydet;
        private System.Windows.Forms.Button btnKatGuncelle;
        private System.Windows.Forms.Button btnKatSil;
        private System.Windows.Forms.Button btnKatTemizle;
        private System.Windows.Forms.DataGridView dgvKategoriler;
        private System.Windows.Forms.Panel pnlMarkaDis;
        private System.Windows.Forms.Panel pnlMarkaKart;
        private System.Windows.Forms.Panel pnlMarkaUst;
        private System.Windows.Forms.Label lblMarkaBaslik;
        private System.Windows.Forms.Label lblMarkaAd;
        private System.Windows.Forms.TextBox txtMarkaAd;
        private System.Windows.Forms.Label lblMarkaUlke;
        private System.Windows.Forms.TextBox txtMarkaUlke;
        private System.Windows.Forms.FlowLayoutPanel flpMarkaButonlar;
        private System.Windows.Forms.Button btnMarkaKaydet;
        private System.Windows.Forms.Button btnMarkaGuncelle;
        private System.Windows.Forms.Button btnMarkaSil;
        private System.Windows.Forms.Button btnMarkaTemizle;
        private System.Windows.Forms.DataGridView dgvMarkalar;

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
            System.Windows.Forms.DataGridViewCellStyle katHeader = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle katCell = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle katAlt = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle markaHeader = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle markaCell = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle markaAlt = new System.Windows.Forms.DataGridViewCellStyle();
            this.components = new System.ComponentModel.Container();
            this.tlpAna = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKatDis = new System.Windows.Forms.Panel();
            this.pnlKatKart = new System.Windows.Forms.Panel();
            this.dgvKategoriler = new System.Windows.Forms.DataGridView();
            this.pnlKatUst = new System.Windows.Forms.Panel();
            this.flpKatButonlar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnKatKaydet = new System.Windows.Forms.Button();
            this.btnKatGuncelle = new System.Windows.Forms.Button();
            this.btnKatSil = new System.Windows.Forms.Button();
            this.btnKatTemizle = new System.Windows.Forms.Button();
            this.txtKategoriAciklama = new System.Windows.Forms.TextBox();
            this.lblKatAciklama = new System.Windows.Forms.Label();
            this.txtKategoriAd = new System.Windows.Forms.TextBox();
            this.lblKatAd = new System.Windows.Forms.Label();
            this.lblKatBaslik = new System.Windows.Forms.Label();
            this.pnlMarkaDis = new System.Windows.Forms.Panel();
            this.pnlMarkaKart = new System.Windows.Forms.Panel();
            this.dgvMarkalar = new System.Windows.Forms.DataGridView();
            this.pnlMarkaUst = new System.Windows.Forms.Panel();
            this.flpMarkaButonlar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnMarkaKaydet = new System.Windows.Forms.Button();
            this.btnMarkaGuncelle = new System.Windows.Forms.Button();
            this.btnMarkaSil = new System.Windows.Forms.Button();
            this.btnMarkaTemizle = new System.Windows.Forms.Button();
            this.txtMarkaUlke = new System.Windows.Forms.TextBox();
            this.lblMarkaUlke = new System.Windows.Forms.Label();
            this.txtMarkaAd = new System.Windows.Forms.TextBox();
            this.lblMarkaAd = new System.Windows.Forms.Label();
            this.lblMarkaBaslik = new System.Windows.Forms.Label();
            this.tlpAna.SuspendLayout();
            this.pnlKatDis.SuspendLayout();
            this.pnlKatKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).BeginInit();
            this.pnlKatUst.SuspendLayout();
            this.flpKatButonlar.SuspendLayout();
            this.pnlMarkaDis.SuspendLayout();
            this.pnlMarkaKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarkalar)).BeginInit();
            this.pnlMarkaUst.SuspendLayout();
            this.flpMarkaButonlar.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpAna
            // 
            this.tlpAna.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.tlpAna.ColumnCount = 2;
            this.tlpAna.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAna.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAna.Controls.Add(this.pnlKatDis, 0, 0);
            this.tlpAna.Controls.Add(this.pnlMarkaDis, 1, 0);
            this.tlpAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAna.Location = new System.Drawing.Point(0, 0);
            this.tlpAna.Name = "tlpAna";
            this.tlpAna.Padding = new System.Windows.Forms.Padding(18);
            this.tlpAna.RowCount = 1;
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAna.Size = new System.Drawing.Size(1092, 728);
            this.tlpAna.TabIndex = 0;
            // 
            // pnlKatDis
            // 
            this.pnlKatDis.Controls.Add(this.pnlKatKart);
            this.pnlKatDis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKatDis.Location = new System.Drawing.Point(21, 21);
            this.pnlKatDis.Name = "pnlKatDis";
            this.pnlKatDis.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlKatDis.Size = new System.Drawing.Size(522, 686);
            this.pnlKatDis.TabIndex = 0;
            // 
            // pnlKatKart
            // 
            this.pnlKatKart.BackColor = System.Drawing.Color.White;
            this.pnlKatKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKatKart.Controls.Add(this.dgvKategoriler);
            this.pnlKatKart.Controls.Add(this.pnlKatUst);
            this.pnlKatKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKatKart.Location = new System.Drawing.Point(0, 0);
            this.pnlKatKart.Name = "pnlKatKart";
            this.pnlKatKart.Padding = new System.Windows.Forms.Padding(16);
            this.pnlKatKart.Size = new System.Drawing.Size(512, 686);
            this.pnlKatKart.TabIndex = 0;
            // 
            // pnlKatUst
            // 
            this.pnlKatUst.Controls.Add(this.flpKatButonlar);
            this.pnlKatUst.Controls.Add(this.txtKategoriAciklama);
            this.pnlKatUst.Controls.Add(this.lblKatAciklama);
            this.pnlKatUst.Controls.Add(this.txtKategoriAd);
            this.pnlKatUst.Controls.Add(this.lblKatAd);
            this.pnlKatUst.Controls.Add(this.lblKatBaslik);
            this.pnlKatUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKatUst.Location = new System.Drawing.Point(16, 16);
            this.pnlKatUst.Name = "pnlKatUst";
            this.pnlKatUst.Size = new System.Drawing.Size(478, 195);
            this.pnlKatUst.TabIndex = 0;
            // 
            // lblKatBaslik
            // 
            this.lblKatBaslik.AutoSize = true;
            this.lblKatBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKatBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblKatBaslik.Location = new System.Drawing.Point(2, 2);
            this.lblKatBaslik.Name = "lblKatBaslik";
            this.lblKatBaslik.Size = new System.Drawing.Size(134, 20);
            this.lblKatBaslik.TabIndex = 0;
            this.lblKatBaslik.Text = "Kategori İşlemleri";
            // 
            // lblKatAd
            // 
            this.lblKatAd.AutoSize = true;
            this.lblKatAd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKatAd.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblKatAd.Location = new System.Drawing.Point(2, 34);
            this.lblKatAd.Name = "lblKatAd";
            this.lblKatAd.Size = new System.Drawing.Size(91, 15);
            this.lblKatAd.TabIndex = 1;
            this.lblKatAd.Text = "Kategori Adı *";
            // 
            // txtKategoriAd
            // 
            this.txtKategoriAd.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKategoriAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKategoriAd.Location = new System.Drawing.Point(2, 54);
            this.txtKategoriAd.Name = "txtKategoriAd";
            this.txtKategoriAd.Size = new System.Drawing.Size(472, 24);
            this.txtKategoriAd.TabIndex = 2;
            // 
            // lblKatAciklama
            // 
            this.lblKatAciklama.AutoSize = true;
            this.lblKatAciklama.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKatAciklama.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblKatAciklama.Location = new System.Drawing.Point(2, 86);
            this.lblKatAciklama.Name = "lblKatAciklama";
            this.lblKatAciklama.Size = new System.Drawing.Size(60, 15);
            this.lblKatAciklama.TabIndex = 3;
            this.lblKatAciklama.Text = "Açıklama";
            // 
            // txtKategoriAciklama
            // 
            this.txtKategoriAciklama.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKategoriAciklama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKategoriAciklama.Location = new System.Drawing.Point(2, 106);
            this.txtKategoriAciklama.Name = "txtKategoriAciklama";
            this.txtKategoriAciklama.Size = new System.Drawing.Size(472, 24);
            this.txtKategoriAciklama.TabIndex = 4;
            // 
            // flpKatButonlar
            // 
            this.flpKatButonlar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flpKatButonlar.Controls.Add(this.btnKatKaydet);
            this.flpKatButonlar.Controls.Add(this.btnKatGuncelle);
            this.flpKatButonlar.Controls.Add(this.btnKatSil);
            this.flpKatButonlar.Controls.Add(this.btnKatTemizle);
            this.flpKatButonlar.Location = new System.Drawing.Point(0, 144);
            this.flpKatButonlar.Name = "flpKatButonlar";
            this.flpKatButonlar.Size = new System.Drawing.Size(476, 42);
            this.flpKatButonlar.TabIndex = 5;
            this.flpKatButonlar.WrapContents = false;
            // 
            // btnKatKaydet
            // 
            this.btnKatKaydet.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnKatKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKatKaydet.FlatAppearance.BorderSize = 0;
            this.btnKatKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKatKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKatKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKatKaydet.Location = new System.Drawing.Point(3, 3);
            this.btnKatKaydet.Name = "btnKatKaydet";
            this.btnKatKaydet.Size = new System.Drawing.Size(90, 34);
            this.btnKatKaydet.TabIndex = 0;
            this.btnKatKaydet.Text = "Kaydet";
            this.btnKatKaydet.UseVisualStyleBackColor = false;
            this.btnKatKaydet.Click += new System.EventHandler(this.BtnKategoriKaydet_Click);
            // 
            // btnKatGuncelle
            // 
            this.btnKatGuncelle.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnKatGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKatGuncelle.FlatAppearance.BorderSize = 0;
            this.btnKatGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKatGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKatGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnKatGuncelle.Location = new System.Drawing.Point(99, 3);
            this.btnKatGuncelle.Name = "btnKatGuncelle";
            this.btnKatGuncelle.Size = new System.Drawing.Size(90, 34);
            this.btnKatGuncelle.TabIndex = 1;
            this.btnKatGuncelle.Text = "Güncelle";
            this.btnKatGuncelle.UseVisualStyleBackColor = false;
            this.btnKatGuncelle.Click += new System.EventHandler(this.BtnKategoriGuncelle_Click);
            // 
            // btnKatSil
            // 
            this.btnKatSil.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnKatSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKatSil.FlatAppearance.BorderSize = 0;
            this.btnKatSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKatSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKatSil.ForeColor = System.Drawing.Color.White;
            this.btnKatSil.Location = new System.Drawing.Point(195, 3);
            this.btnKatSil.Name = "btnKatSil";
            this.btnKatSil.Size = new System.Drawing.Size(80, 34);
            this.btnKatSil.TabIndex = 2;
            this.btnKatSil.Text = "Sil";
            this.btnKatSil.UseVisualStyleBackColor = false;
            this.btnKatSil.Click += new System.EventHandler(this.BtnKategoriSil_Click);
            // 
            // btnKatTemizle
            // 
            this.btnKatTemizle.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnKatTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKatTemizle.FlatAppearance.BorderSize = 0;
            this.btnKatTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKatTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKatTemizle.ForeColor = System.Drawing.Color.White;
            this.btnKatTemizle.Location = new System.Drawing.Point(281, 3);
            this.btnKatTemizle.Name = "btnKatTemizle";
            this.btnKatTemizle.Size = new System.Drawing.Size(85, 34);
            this.btnKatTemizle.TabIndex = 3;
            this.btnKatTemizle.Text = "Temizle";
            this.btnKatTemizle.UseVisualStyleBackColor = false;
            this.btnKatTemizle.Click += new System.EventHandler(this.BtnKatTemizle_Click);
            // 
            // dgvKategoriler
            // 
            this.dgvKategoriler.AllowUserToAddRows = false;
            this.dgvKategoriler.AllowUserToDeleteRows = false;
            this.dgvKategoriler.AllowUserToResizeRows = false;
            katAlt.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            katAlt.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            katAlt.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            katAlt.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.dgvKategoriler.AlternatingRowsDefaultCellStyle = katAlt;
            this.dgvKategoriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKategoriler.BackgroundColor = System.Drawing.Color.White;
            this.dgvKategoriler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvKategoriler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvKategoriler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            katHeader.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            katHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            katHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            katHeader.ForeColor = System.Drawing.Color.White;
            this.dgvKategoriler.ColumnHeadersDefaultCellStyle = katHeader;
            this.dgvKategoriler.ColumnHeadersHeight = 36;
            this.dgvKategoriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            katCell.BackColor = System.Drawing.Color.White;
            katCell.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            katCell.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            katCell.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.dgvKategoriler.DefaultCellStyle = katCell;
            this.dgvKategoriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKategoriler.EnableHeadersVisualStyles = false;
            this.dgvKategoriler.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvKategoriler.Location = new System.Drawing.Point(16, 211);
            this.dgvKategoriler.MultiSelect = false;
            this.dgvKategoriler.Name = "dgvKategoriler";
            this.dgvKategoriler.ReadOnly = true;
            this.dgvKategoriler.RowHeadersVisible = false;
            this.dgvKategoriler.RowTemplate.Height = 32;
            this.dgvKategoriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKategoriler.Size = new System.Drawing.Size(478, 457);
            this.dgvKategoriler.TabIndex = 1;
            this.dgvKategoriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvKategoriler_CellClick);
            // 
            // pnlMarkaDis
            // 
            this.pnlMarkaDis.Controls.Add(this.pnlMarkaKart);
            this.pnlMarkaDis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMarkaDis.Location = new System.Drawing.Point(549, 21);
            this.pnlMarkaDis.Name = "pnlMarkaDis";
            this.pnlMarkaDis.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlMarkaDis.Size = new System.Drawing.Size(522, 686);
            this.pnlMarkaDis.TabIndex = 1;
            // 
            // pnlMarkaKart
            // 
            this.pnlMarkaKart.BackColor = System.Drawing.Color.White;
            this.pnlMarkaKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMarkaKart.Controls.Add(this.dgvMarkalar);
            this.pnlMarkaKart.Controls.Add(this.pnlMarkaUst);
            this.pnlMarkaKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMarkaKart.Location = new System.Drawing.Point(10, 0);
            this.pnlMarkaKart.Name = "pnlMarkaKart";
            this.pnlMarkaKart.Padding = new System.Windows.Forms.Padding(16);
            this.pnlMarkaKart.Size = new System.Drawing.Size(512, 686);
            this.pnlMarkaKart.TabIndex = 0;
            // 
            // pnlMarkaUst
            // 
            this.pnlMarkaUst.Controls.Add(this.flpMarkaButonlar);
            this.pnlMarkaUst.Controls.Add(this.txtMarkaUlke);
            this.pnlMarkaUst.Controls.Add(this.lblMarkaUlke);
            this.pnlMarkaUst.Controls.Add(this.txtMarkaAd);
            this.pnlMarkaUst.Controls.Add(this.lblMarkaAd);
            this.pnlMarkaUst.Controls.Add(this.lblMarkaBaslik);
            this.pnlMarkaUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMarkaUst.Location = new System.Drawing.Point(16, 16);
            this.pnlMarkaUst.Name = "pnlMarkaUst";
            this.pnlMarkaUst.Size = new System.Drawing.Size(478, 195);
            this.pnlMarkaUst.TabIndex = 0;
            // 
            // lblMarkaBaslik
            // 
            this.lblMarkaBaslik.AutoSize = true;
            this.lblMarkaBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMarkaBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblMarkaBaslik.Location = new System.Drawing.Point(2, 2);
            this.lblMarkaBaslik.Name = "lblMarkaBaslik";
            this.lblMarkaBaslik.Size = new System.Drawing.Size(119, 20);
            this.lblMarkaBaslik.TabIndex = 0;
            this.lblMarkaBaslik.Text = "Marka İşlemleri";
            // 
            // lblMarkaAd
            // 
            this.lblMarkaAd.AutoSize = true;
            this.lblMarkaAd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMarkaAd.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblMarkaAd.Location = new System.Drawing.Point(2, 34);
            this.lblMarkaAd.Name = "lblMarkaAd";
            this.lblMarkaAd.Size = new System.Drawing.Size(79, 15);
            this.lblMarkaAd.TabIndex = 1;
            this.lblMarkaAd.Text = "Marka Adı *";
            // 
            // txtMarkaAd
            // 
            this.txtMarkaAd.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMarkaAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMarkaAd.Location = new System.Drawing.Point(2, 54);
            this.txtMarkaAd.Name = "txtMarkaAd";
            this.txtMarkaAd.Size = new System.Drawing.Size(472, 24);
            this.txtMarkaAd.TabIndex = 2;
            // 
            // lblMarkaUlke
            // 
            this.lblMarkaUlke.AutoSize = true;
            this.lblMarkaUlke.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMarkaUlke.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblMarkaUlke.Location = new System.Drawing.Point(2, 86);
            this.lblMarkaUlke.Name = "lblMarkaUlke";
            this.lblMarkaUlke.Size = new System.Drawing.Size(34, 15);
            this.lblMarkaUlke.TabIndex = 3;
            this.lblMarkaUlke.Text = "Ülke";
            // 
            // txtMarkaUlke
            // 
            this.txtMarkaUlke.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMarkaUlke.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMarkaUlke.Location = new System.Drawing.Point(2, 106);
            this.txtMarkaUlke.Name = "txtMarkaUlke";
            this.txtMarkaUlke.Size = new System.Drawing.Size(472, 24);
            this.txtMarkaUlke.TabIndex = 4;
            // 
            // flpMarkaButonlar
            // 
            this.flpMarkaButonlar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flpMarkaButonlar.Controls.Add(this.btnMarkaKaydet);
            this.flpMarkaButonlar.Controls.Add(this.btnMarkaGuncelle);
            this.flpMarkaButonlar.Controls.Add(this.btnMarkaSil);
            this.flpMarkaButonlar.Controls.Add(this.btnMarkaTemizle);
            this.flpMarkaButonlar.Location = new System.Drawing.Point(0, 144);
            this.flpMarkaButonlar.Name = "flpMarkaButonlar";
            this.flpMarkaButonlar.Size = new System.Drawing.Size(476, 42);
            this.flpMarkaButonlar.TabIndex = 5;
            this.flpMarkaButonlar.WrapContents = false;
            // 
            // btnMarkaKaydet
            // 
            this.btnMarkaKaydet.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnMarkaKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkaKaydet.FlatAppearance.BorderSize = 0;
            this.btnMarkaKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkaKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMarkaKaydet.ForeColor = System.Drawing.Color.White;
            this.btnMarkaKaydet.Location = new System.Drawing.Point(3, 3);
            this.btnMarkaKaydet.Name = "btnMarkaKaydet";
            this.btnMarkaKaydet.Size = new System.Drawing.Size(90, 34);
            this.btnMarkaKaydet.TabIndex = 0;
            this.btnMarkaKaydet.Text = "Kaydet";
            this.btnMarkaKaydet.UseVisualStyleBackColor = false;
            this.btnMarkaKaydet.Click += new System.EventHandler(this.BtnMarkaKaydet_Click);
            // 
            // btnMarkaGuncelle
            // 
            this.btnMarkaGuncelle.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnMarkaGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkaGuncelle.FlatAppearance.BorderSize = 0;
            this.btnMarkaGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkaGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMarkaGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnMarkaGuncelle.Location = new System.Drawing.Point(99, 3);
            this.btnMarkaGuncelle.Name = "btnMarkaGuncelle";
            this.btnMarkaGuncelle.Size = new System.Drawing.Size(90, 34);
            this.btnMarkaGuncelle.TabIndex = 1;
            this.btnMarkaGuncelle.Text = "Güncelle";
            this.btnMarkaGuncelle.UseVisualStyleBackColor = false;
            this.btnMarkaGuncelle.Click += new System.EventHandler(this.BtnMarkaGuncelle_Click);
            // 
            // btnMarkaSil
            // 
            this.btnMarkaSil.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnMarkaSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkaSil.FlatAppearance.BorderSize = 0;
            this.btnMarkaSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkaSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMarkaSil.ForeColor = System.Drawing.Color.White;
            this.btnMarkaSil.Location = new System.Drawing.Point(195, 3);
            this.btnMarkaSil.Name = "btnMarkaSil";
            this.btnMarkaSil.Size = new System.Drawing.Size(80, 34);
            this.btnMarkaSil.TabIndex = 2;
            this.btnMarkaSil.Text = "Sil";
            this.btnMarkaSil.UseVisualStyleBackColor = false;
            this.btnMarkaSil.Click += new System.EventHandler(this.BtnMarkaSil_Click);
            // 
            // btnMarkaTemizle
            // 
            this.btnMarkaTemizle.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnMarkaTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkaTemizle.FlatAppearance.BorderSize = 0;
            this.btnMarkaTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkaTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMarkaTemizle.ForeColor = System.Drawing.Color.White;
            this.btnMarkaTemizle.Location = new System.Drawing.Point(281, 3);
            this.btnMarkaTemizle.Name = "btnMarkaTemizle";
            this.btnMarkaTemizle.Size = new System.Drawing.Size(85, 34);
            this.btnMarkaTemizle.TabIndex = 3;
            this.btnMarkaTemizle.Text = "Temizle";
            this.btnMarkaTemizle.UseVisualStyleBackColor = false;
            this.btnMarkaTemizle.Click += new System.EventHandler(this.BtnMarkaTemizle_Click);
            // 
            // dgvMarkalar
            // 
            this.dgvMarkalar.AllowUserToAddRows = false;
            this.dgvMarkalar.AllowUserToDeleteRows = false;
            this.dgvMarkalar.AllowUserToResizeRows = false;
            markaAlt.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            markaAlt.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            markaAlt.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            markaAlt.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.dgvMarkalar.AlternatingRowsDefaultCellStyle = markaAlt;
            this.dgvMarkalar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMarkalar.BackgroundColor = System.Drawing.Color.White;
            this.dgvMarkalar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMarkalar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvMarkalar.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            markaHeader.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            markaHeader.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            markaHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            markaHeader.ForeColor = System.Drawing.Color.White;
            this.dgvMarkalar.ColumnHeadersDefaultCellStyle = markaHeader;
            this.dgvMarkalar.ColumnHeadersHeight = 36;
            this.dgvMarkalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            markaCell.BackColor = System.Drawing.Color.White;
            markaCell.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            markaCell.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            markaCell.SelectionForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.dgvMarkalar.DefaultCellStyle = markaCell;
            this.dgvMarkalar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMarkalar.EnableHeadersVisualStyles = false;
            this.dgvMarkalar.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvMarkalar.Location = new System.Drawing.Point(16, 211);
            this.dgvMarkalar.MultiSelect = false;
            this.dgvMarkalar.Name = "dgvMarkalar";
            this.dgvMarkalar.ReadOnly = true;
            this.dgvMarkalar.RowHeadersVisible = false;
            this.dgvMarkalar.RowTemplate.Height = 32;
            this.dgvMarkalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMarkalar.Size = new System.Drawing.Size(478, 457);
            this.dgvMarkalar.TabIndex = 1;
            this.dgvMarkalar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvMarkalar_CellClick);
            // 
            // FormTanimlamalar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1092, 728);
            this.Controls.Add(this.tlpAna);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.Name = "FormTanimlamalar";
            this.Text = "Kategori ve Marka Yönetimi";
            this.Load += new System.EventHandler(this.FormTanimlamalar_Load);
            this.tlpAna.ResumeLayout(false);
            this.pnlKatDis.ResumeLayout(false);
            this.pnlKatKart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).EndInit();
            this.pnlKatUst.ResumeLayout(false);
            this.pnlKatUst.PerformLayout();
            this.flpKatButonlar.ResumeLayout(false);
            this.pnlMarkaDis.ResumeLayout(false);
            this.pnlMarkaKart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMarkalar)).EndInit();
            this.pnlMarkaUst.ResumeLayout(false);
            this.pnlMarkaUst.PerformLayout();
            this.flpMarkaButonlar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
