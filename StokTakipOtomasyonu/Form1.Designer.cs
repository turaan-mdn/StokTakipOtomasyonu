namespace StokTakipOtomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblLogoUst;
        private System.Windows.Forms.Label lblLogoAlt;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Button btnMenuRapor;
        private System.Windows.Forms.Button btnMenuUrun;
        private System.Windows.Forms.Button btnMenuTanim;
        private System.Windows.Forms.Button btnMenuMusteri;
        private System.Windows.Forms.Button btnMenuSatis;
        private System.Windows.Forms.Panel pnlAltDurum;
        private System.Windows.Forms.Label lblDbDurum;
        private System.Windows.Forms.Button btnMysqlAyarlari;
        private System.Windows.Forms.Panel pnlSagAlan;
        private System.Windows.Forms.Panel pnlUstBar;
        private System.Windows.Forms.Label lblSayfaBaslik;
        private System.Windows.Forms.Label lblSayfaAlt;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Panel pnlBaglantiUyari;
        private System.Windows.Forms.Label lblBaglantiUyari;
        private System.Windows.Forms.Button btnBannerAyar;
        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.Label lblIcerikBilgi;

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
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnMenuSatis = new System.Windows.Forms.Button();
            this.btnMenuMusteri = new System.Windows.Forms.Button();
            this.btnMenuTanim = new System.Windows.Forms.Button();
            this.btnMenuUrun = new System.Windows.Forms.Button();
            this.btnMenuRapor = new System.Windows.Forms.Button();
            this.pnlAltDurum = new System.Windows.Forms.Panel();
            this.btnMysqlAyarlari = new System.Windows.Forms.Button();
            this.lblDbDurum = new System.Windows.Forms.Label();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblLogoAlt = new System.Windows.Forms.Label();
            this.lblLogoUst = new System.Windows.Forms.Label();
            this.pnlSagAlan = new System.Windows.Forms.Panel();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.lblIcerikBilgi = new System.Windows.Forms.Label();
            this.pnlBaglantiUyari = new System.Windows.Forms.Panel();
            this.btnBannerAyar = new System.Windows.Forms.Button();
            this.lblBaglantiUyari = new System.Windows.Forms.Label();
            this.pnlUstBar = new System.Windows.Forms.Panel();
            this.btnYenile = new System.Windows.Forms.Button();
            this.lblSayfaAlt = new System.Windows.Forms.Label();
            this.lblSayfaBaslik = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.pnlAltDurum.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlSagAlan.SuspendLayout();
            this.pnlIcerik.SuspendLayout();
            this.pnlBaglantiUyari.SuspendLayout();
            this.pnlUstBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlSidebar.Controls.Add(this.pnlMenu);
            this.pnlSidebar.Controls.Add(this.pnlAltDurum);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(248, 800);
            this.pnlSidebar.TabIndex = 0;
            // 
            // pnlMenu
            // 
            this.pnlMenu.Controls.Add(this.btnMenuSatis);
            this.pnlMenu.Controls.Add(this.btnMenuMusteri);
            this.pnlMenu.Controls.Add(this.btnMenuTanim);
            this.pnlMenu.Controls.Add(this.btnMenuUrun);
            this.pnlMenu.Controls.Add(this.btnMenuRapor);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenu.Location = new System.Drawing.Point(0, 96);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Padding = new System.Windows.Forms.Padding(12, 18, 12, 12);
            this.pnlMenu.Size = new System.Drawing.Size(248, 608);
            this.pnlMenu.TabIndex = 1;
            // 
            // btnMenuRapor
            // 
            this.btnMenuRapor.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnMenuRapor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuRapor.FlatAppearance.BorderSize = 0;
            this.btnMenuRapor.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuRapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuRapor.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnMenuRapor.ForeColor = System.Drawing.Color.White;
            this.btnMenuRapor.Location = new System.Drawing.Point(12, 18);
            this.btnMenuRapor.Name = "btnMenuRapor";
            this.btnMenuRapor.Size = new System.Drawing.Size(224, 42);
            this.btnMenuRapor.TabIndex = 0;
            this.btnMenuRapor.Text = "  Gösterge Paneli";
            this.btnMenuRapor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuRapor.UseVisualStyleBackColor = false;
            this.btnMenuRapor.Click += new System.EventHandler(this.BtnMenuRapor_Click);
            // 
            // btnMenuUrun
            // 
            this.btnMenuUrun.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnMenuUrun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuUrun.FlatAppearance.BorderSize = 0;
            this.btnMenuUrun.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuUrun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuUrun.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnMenuUrun.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnMenuUrun.Location = new System.Drawing.Point(12, 68);
            this.btnMenuUrun.Name = "btnMenuUrun";
            this.btnMenuUrun.Size = new System.Drawing.Size(224, 42);
            this.btnMenuUrun.TabIndex = 1;
            this.btnMenuUrun.Text = "  Ürün & Stok Yönetimi";
            this.btnMenuUrun.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuUrun.UseVisualStyleBackColor = false;
            this.btnMenuUrun.Click += new System.EventHandler(this.BtnMenuUrun_Click);
            // 
            // btnMenuTanim
            // 
            this.btnMenuTanim.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnMenuTanim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuTanim.FlatAppearance.BorderSize = 0;
            this.btnMenuTanim.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuTanim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuTanim.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnMenuTanim.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnMenuTanim.Location = new System.Drawing.Point(12, 118);
            this.btnMenuTanim.Name = "btnMenuTanim";
            this.btnMenuTanim.Size = new System.Drawing.Size(224, 42);
            this.btnMenuTanim.TabIndex = 2;
            this.btnMenuTanim.Text = "  Kategori & Marka";
            this.btnMenuTanim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuTanim.UseVisualStyleBackColor = false;
            this.btnMenuTanim.Click += new System.EventHandler(this.BtnMenuTanim_Click);
            // 
            // btnMenuMusteri
            // 
            this.btnMenuMusteri.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnMenuMusteri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuMusteri.FlatAppearance.BorderSize = 0;
            this.btnMenuMusteri.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuMusteri.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnMenuMusteri.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnMenuMusteri.Location = new System.Drawing.Point(12, 168);
            this.btnMenuMusteri.Name = "btnMenuMusteri";
            this.btnMenuMusteri.Size = new System.Drawing.Size(224, 42);
            this.btnMenuMusteri.TabIndex = 3;
            this.btnMenuMusteri.Text = "  Müşteri Yönetimi";
            this.btnMenuMusteri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuMusteri.UseVisualStyleBackColor = false;
            this.btnMenuMusteri.Click += new System.EventHandler(this.BtnMenuMusteri_Click);
            // 
            // btnMenuSatis
            // 
            this.btnMenuSatis.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnMenuSatis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuSatis.FlatAppearance.BorderSize = 0;
            this.btnMenuSatis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMenuSatis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuSatis.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnMenuSatis.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnMenuSatis.Location = new System.Drawing.Point(12, 218);
            this.btnMenuSatis.Name = "btnMenuSatis";
            this.btnMenuSatis.Size = new System.Drawing.Size(224, 42);
            this.btnMenuSatis.TabIndex = 4;
            this.btnMenuSatis.Text = "  Satış İşlemleri";
            this.btnMenuSatis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuSatis.UseVisualStyleBackColor = false;
            this.btnMenuSatis.Click += new System.EventHandler(this.BtnMenuSatis_Click);
            // 
            // pnlAltDurum
            // 
            this.pnlAltDurum.BackColor = System.Drawing.Color.FromArgb(10, 17, 34);
            this.pnlAltDurum.Controls.Add(this.btnMysqlAyarlari);
            this.pnlAltDurum.Controls.Add(this.lblDbDurum);
            this.pnlAltDurum.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAltDurum.Location = new System.Drawing.Point(0, 704);
            this.pnlAltDurum.Name = "pnlAltDurum";
            this.pnlAltDurum.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlAltDurum.Size = new System.Drawing.Size(248, 96);
            this.pnlAltDurum.TabIndex = 2;
            // 
            // lblDbDurum
            // 
            this.lblDbDurum.AutoSize = true;
            this.lblDbDurum.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblDbDurum.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
            this.lblDbDurum.Location = new System.Drawing.Point(16, 14);
            this.lblDbDurum.Name = "lblDbDurum";
            this.lblDbDurum.Size = new System.Drawing.Size(134, 15);
            this.lblDbDurum.TabIndex = 0;
            this.lblDbDurum.Text = "● Kontrol ediliyor...";
            // 
            // btnMysqlAyarlari
            // 
            this.btnMysqlAyarlari.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMysqlAyarlari.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMysqlAyarlari.FlatAppearance.BorderSize = 0;
            this.btnMysqlAyarlari.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMysqlAyarlari.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMysqlAyarlari.ForeColor = System.Drawing.Color.White;
            this.btnMysqlAyarlari.Location = new System.Drawing.Point(16, 44);
            this.btnMysqlAyarlari.Name = "btnMysqlAyarlari";
            this.btnMysqlAyarlari.Size = new System.Drawing.Size(214, 34);
            this.btnMysqlAyarlari.TabIndex = 1;
            this.btnMysqlAyarlari.Text = "MySQL Ayarları";
            this.btnMysqlAyarlari.UseVisualStyleBackColor = false;
            this.btnMysqlAyarlari.Click += new System.EventHandler(this.BtnMysqlAyarlari_Click);
            // 
            // pnlLogo
            // 
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(10, 17, 34);
            this.pnlLogo.Controls.Add(this.lblLogoAlt);
            this.pnlLogo.Controls.Add(this.lblLogoUst);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Padding = new System.Windows.Forms.Padding(20, 22, 16, 12);
            this.pnlLogo.Size = new System.Drawing.Size(248, 96);
            this.pnlLogo.TabIndex = 0;
            // 
            // lblLogoUst
            // 
            this.lblLogoUst.AutoSize = true;
            this.lblLogoUst.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblLogoUst.ForeColor = System.Drawing.Color.White;
            this.lblLogoUst.Location = new System.Drawing.Point(20, 22);
            this.lblLogoUst.Name = "lblLogoUst";
            this.lblLogoUst.Size = new System.Drawing.Size(124, 25);
            this.lblLogoUst.TabIndex = 0;
            this.lblLogoUst.Text = "BEYAZ EŞYA";
            // 
            // lblLogoAlt
            // 
            this.lblLogoAlt.AutoSize = true;
            this.lblLogoAlt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblLogoAlt.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblLogoAlt.Location = new System.Drawing.Point(21, 50);
            this.lblLogoAlt.Name = "lblLogoAlt";
            this.lblLogoAlt.Size = new System.Drawing.Size(134, 15);
            this.lblLogoAlt.TabIndex = 1;
            this.lblLogoAlt.Text = "Stok Takip Otomasyonu";
            // 
            // pnlSagAlan
            // 
            this.pnlSagAlan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlSagAlan.Controls.Add(this.pnlIcerik);
            this.pnlSagAlan.Controls.Add(this.pnlBaglantiUyari);
            this.pnlSagAlan.Controls.Add(this.pnlUstBar);
            this.pnlSagAlan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSagAlan.Location = new System.Drawing.Point(248, 0);
            this.pnlSagAlan.Name = "pnlSagAlan";
            this.pnlSagAlan.Size = new System.Drawing.Size(1092, 800);
            this.pnlSagAlan.TabIndex = 1;
            // 
            // pnlIcerik
            // 
            this.pnlIcerik.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlIcerik.Controls.Add(this.lblIcerikBilgi);
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(0, 72);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new System.Drawing.Size(1092, 728);
            this.pnlIcerik.TabIndex = 2;
            // 
            // lblIcerikBilgi
            // 
            this.lblIcerikBilgi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIcerikBilgi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblIcerikBilgi.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblIcerikBilgi.Location = new System.Drawing.Point(0, 0);
            this.lblIcerikBilgi.Name = "lblIcerikBilgi";
            this.lblIcerikBilgi.Size = new System.Drawing.Size(1092, 728);
            this.lblIcerikBilgi.TabIndex = 0;
            this.lblIcerikBilgi.Text = "Alt formlar çalışma zamanında bu alanda açılır.\r\n(FormRaporlar, FormUrunler, FormTanimlamalar, FormMusteriler, FormSatis)";
            this.lblIcerikBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlBaglantiUyari
            // 
            this.pnlBaglantiUyari.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            this.pnlBaglantiUyari.Controls.Add(this.btnBannerAyar);
            this.pnlBaglantiUyari.Controls.Add(this.lblBaglantiUyari);
            this.pnlBaglantiUyari.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaglantiUyari.Location = new System.Drawing.Point(0, 72);
            this.pnlBaglantiUyari.Name = "pnlBaglantiUyari";
            this.pnlBaglantiUyari.Padding = new System.Windows.Forms.Padding(22, 10, 22, 10);
            this.pnlBaglantiUyari.Size = new System.Drawing.Size(1092, 52);
            this.pnlBaglantiUyari.TabIndex = 1;
            this.pnlBaglantiUyari.Visible = false;
            // 
            // lblBaglantiUyari
            // 
            this.lblBaglantiUyari.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBaglantiUyari.AutoEllipsis = true;
            this.lblBaglantiUyari.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblBaglantiUyari.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblBaglantiUyari.Location = new System.Drawing.Point(22, 16);
            this.lblBaglantiUyari.Name = "lblBaglantiUyari";
            this.lblBaglantiUyari.Size = new System.Drawing.Size(922, 22);
            this.lblBaglantiUyari.TabIndex = 0;
            this.lblBaglantiUyari.Text = "MySQL bağlantısı kurulamadı. Lütfen MySQL servisini başlatın veya bağlantı ayarlarını güncelleyin.";
            // 
            // btnBannerAyar
            // 
            this.btnBannerAyar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBannerAyar.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnBannerAyar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBannerAyar.FlatAppearance.BorderSize = 0;
            this.btnBannerAyar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBannerAyar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBannerAyar.ForeColor = System.Drawing.Color.White;
            this.btnBannerAyar.Location = new System.Drawing.Point(960, 11);
            this.btnBannerAyar.Name = "btnBannerAyar";
            this.btnBannerAyar.Size = new System.Drawing.Size(110, 30);
            this.btnBannerAyar.TabIndex = 1;
            this.btnBannerAyar.Text = "Ayarları Aç";
            this.btnBannerAyar.UseVisualStyleBackColor = false;
            this.btnBannerAyar.Click += new System.EventHandler(this.BtnBannerAyar_Click);
            // 
            // pnlUstBar
            // 
            this.pnlUstBar.BackColor = System.Drawing.Color.White;
            this.pnlUstBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUstBar.Controls.Add(this.btnYenile);
            this.pnlUstBar.Controls.Add(this.lblSayfaAlt);
            this.pnlUstBar.Controls.Add(this.lblSayfaBaslik);
            this.pnlUstBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstBar.Location = new System.Drawing.Point(0, 0);
            this.pnlUstBar.Name = "pnlUstBar";
            this.pnlUstBar.Padding = new System.Windows.Forms.Padding(22, 14, 22, 12);
            this.pnlUstBar.Size = new System.Drawing.Size(1092, 72);
            this.pnlUstBar.TabIndex = 0;
            // 
            // lblSayfaBaslik
            // 
            this.lblSayfaBaslik.AutoSize = true;
            this.lblSayfaBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblSayfaBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSayfaBaslik.Location = new System.Drawing.Point(22, 12);
            this.lblSayfaBaslik.Name = "lblSayfaBaslik";
            this.lblSayfaBaslik.Size = new System.Drawing.Size(173, 30);
            this.lblSayfaBaslik.TabIndex = 0;
            this.lblSayfaBaslik.Text = "Gösterge Paneli";
            // 
            // lblSayfaAlt
            // 
            this.lblSayfaAlt.AutoSize = true;
            this.lblSayfaAlt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblSayfaAlt.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSayfaAlt.Location = new System.Drawing.Point(24, 42);
            this.lblSayfaAlt.Name = "lblSayfaAlt";
            this.lblSayfaAlt.Size = new System.Drawing.Size(185, 17);
            this.lblSayfaAlt.TabIndex = 1;
            this.lblSayfaAlt.Text = "Stok, müşteri ve satış özetleri";
            // 
            // btnYenile
            // 
            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(970, 18);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(100, 34);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.BtnYenile_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1340, 800);
            this.Controls.Add(this.pnlSagAlan);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(1120, 680);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Beyaz Eşya Stok Takip Otomasyonu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            this.pnlAltDurum.ResumeLayout(false);
            this.pnlAltDurum.PerformLayout();
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            this.pnlSagAlan.ResumeLayout(false);
            this.pnlIcerik.ResumeLayout(false);
            this.pnlBaglantiUyari.ResumeLayout(false);
            this.pnlUstBar.ResumeLayout(false);
            this.pnlUstBar.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
