using System.Drawing.Drawing2D;

namespace AluminyumTesisi.Helpers
{
    // Uygulamanın tüm renkleri ve fontu tek yerde.
    // Rengi/fontu değiştirmek isterseniz sadece burayı değiştirmeniz yeterli.
    public static class Theme
    {
        // --- Renk paleti (açık / beyaz tema) ---
        public static readonly Color Background   = Color.FromArgb(245, 247, 250); // sayfa arka planı
        public static readonly Color Surface      = Color.White;                   // kartlar, menü, üst bar
        public static readonly Color Border       = Color.FromArgb(226, 232, 240);
        public static readonly Color Text         = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted    = Color.FromArgb(100, 116, 139);
        public static readonly Color Primary      = Color.FromArgb(37, 99, 235);   // mavi
        public static readonly Color PrimaryHover = Color.FromArgb(29, 78, 216);
        public static readonly Color PrimaryLight = Color.FromArgb(235, 242, 255);
        public static readonly Color Hover        = Color.FromArgb(241, 245, 249);
        public static readonly Color Danger       = Color.FromArgb(220, 38, 38);
        public static readonly Color DangerLight  = Color.FromArgb(254, 242, 242);
        public static readonly Color Success      = Color.FromArgb(22, 163, 74);
        public static readonly Color Warning      = Color.FromArgb(217, 119, 6);

        // --- Font: Bahnschrift (Windows 10/11 ile gelir), köşeli ve keskin bir yazı tipi ---
        public const string FontName = "Bahnschrift";

        public static Font GetFont(float size, FontStyle style = FontStyle.Regular)
            => new Font(FontName, size, style);

        // Bir kontrolün istenen kenarlarına 1 piksellik ince çizgi çizer.
        public static void AddBorder(Control c, bool top = true, bool right = true, bool bottom = true, bool left = true)
        {
            c.Paint += (s, e) =>
            {
                using var pen = new Pen(Border);
                int w = c.Width - 1, h = c.Height - 1;
                if (top) e.Graphics.DrawLine(pen, 0, 0, w, 0);
                if (right) e.Graphics.DrawLine(pen, w, 0, w, h);
                if (bottom) e.Graphics.DrawLine(pen, 0, h, w, h);
                if (left) e.Graphics.DrawLine(pen, 0, 0, 0, h);
            };
            c.Resize += (s, e) => c.Invalidate();
        }

        public static void MakeCircle(Control c)
        {
            var path = new GraphicsPath();
            path.AddEllipse(0, 0, c.Width, c.Height);
            c.Region = new Region(path);
        }

        public static void StylePrimaryButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = PrimaryHover;
            b.BackColor = Primary;
            b.ForeColor = Color.White;
            b.Font = GetFont(10.5F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
        }

        public static void StyleDangerButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Danger;
            b.FlatAppearance.MouseOverBackColor = DangerLight;
            b.BackColor = Surface;
            b.ForeColor = Danger;
            b.Font = GetFont(10.5F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Surface;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Border;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            g.ColumnHeadersDefaultCellStyle.BackColor = Hover;
            g.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Hover;
            g.ColumnHeadersDefaultCellStyle.Font = GetFont(9.5F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.DefaultCellStyle.Font = GetFont(10F);
            g.DefaultCellStyle.ForeColor = Text;
            g.DefaultCellStyle.BackColor = Surface;
            g.DefaultCellStyle.SelectionBackColor = PrimaryLight;
            g.DefaultCellStyle.SelectionForeColor = Text;
            g.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.RowTemplate.Height = 40;
        }
    }
}
