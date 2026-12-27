using System.Reflection;

namespace StokTakipOtomasyonu.Helpers
{
    public static class UIHelper
    {
        public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);
        public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);
        public static readonly Color SidebarActive = Color.FromArgb(37, 99, 235);
        public static readonly Color CanvasBg = Color.FromArgb(241, 245, 249);
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);
        public static readonly Color AccentBlue = Color.FromArgb(37, 99, 235);
        public static readonly Color SuccessGreen = Color.FromArgb(5, 150, 105);
        public static readonly Color DangerRed = Color.FromArgb(220, 38, 38);
        public static readonly Color NeutralSlate = Color.FromArgb(100, 116, 139);
        public static readonly Color WarningBg = Color.FromArgb(254, 242, 242);
        public static readonly Color WarningText = Color.FromArgb(185, 28, 28);
        public static readonly Color Amber = Color.FromArgb(217, 119, 6);

        public static Font TitleFont => new("Segoe UI", 16f, FontStyle.Bold);
        public static Font SubtitleFont => new("Segoe UI", 9.5f, FontStyle.Regular);
        public static Font SectionFont => new("Segoe UI", 11f, FontStyle.Bold);
        public static Font LabelFont => new("Segoe UI", 9f, FontStyle.Bold);
        public static Font InputFont => new("Segoe UI", 9.5f, FontStyle.Regular);
        public static Font ButtonFont => new("Segoe UI", 9.5f, FontStyle.Bold);

        public static Panel KartOlustur(Padding padding)
        {
            var panel = new Panel
            {
                BackColor = CardBg,
                Padding = padding
            };
            panel.Paint += (s, e) =>
            {
                using var pen = new Pen(BorderColor, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
            return panel;
        }

        public static Button ButonOlustur(string yazi, Color arkaPlan, int genislik = 115, int yukseklik = 36)
        {
            var btn = new Button
            {
                Text = yazi,
                Width = genislik,
                Height = yukseklik,
                BackColor = arkaPlan,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = ButtonFont,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(arkaPlan, 0.08f);
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(arkaPlan, 0.16f);
            return btn;
        }

        public static Label EtiketOlustur(string yazi, bool kalin = true)
        {
            return new Label
            {
                Text = yazi,
                AutoSize = true,
                Font = kalin ? LabelFont : InputFont,
                ForeColor = kalin ? TextSecondary : TextPrimary,
                Margin = new Padding(0, 4, 0, 2)
            };
        }

        public static TextBox MetinKutusuOlustur(int genislik = 220, bool cokSatirli = false, int yukseklik = 28)
        {
            return new TextBox
            {
                Width = genislik,
                Height = yukseklik,
                Multiline = cokSatirli,
                Font = InputFont,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = cokSatirli ? ScrollBars.Vertical : ScrollBars.None
            };
        }

        public static void GridStille(DataGridView grid)
        {
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                grid,
                new object[] { true });

            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 32;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(6, 0, 6, 0)
            };

            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 58, 138),
                Padding = new Padding(6, 0, 6, 0)
            };

            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = TextPrimary,
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 58, 138),
                Padding = new Padding(6, 0, 6, 0)
            };
        }

        public static void UyariGoster(string mesaj, string baslik = "Doğrulama Uyarısı")
            => MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void HataGoster(string mesaj, string baslik = "Hata")
            => MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static void BilgiGoster(string mesaj, string baslik = "Bilgi")
            => MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static bool OnayAl(string mesaj, string baslik = "Silme Onayı")
            => MessageBox.Show(mesaj, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        public static void KolonAyarla(DataGridView grid, string kolonAdi, string baslik, string? format = null, DataGridViewContentAlignment? hiza = null, float? agirlik = null)
        {
            if (!grid.Columns.Contains(kolonAdi)) return;
            var col = grid.Columns[kolonAdi];
            col.HeaderText = baslik;
            if (!string.IsNullOrEmpty(format)) col.DefaultCellStyle.Format = format;
            if (hiza.HasValue) col.DefaultCellStyle.Alignment = hiza.Value;
            if (agirlik.HasValue) col.FillWeight = agirlik.Value;
        }

        public static void KolonGizle(DataGridView grid, params string[] kolonAdlari)
        {
            foreach (var ad in kolonAdlari)
            {
                if (grid.Columns.Contains(ad))
                    grid.Columns[ad].Visible = false;
            }
        }
    }
}
