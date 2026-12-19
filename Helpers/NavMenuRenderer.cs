namespace AluminyumTesisi.Helpers
{
    // Sol menüdeki MenuStrip'in nasıl çizileceğini belirler.
    //
    // KALITIM ÖRNEĞİ (2): .NET'in hazır ToolStripProfessionalRenderer sınıfından
    // türetip sadece değiştirmek istediğimiz çizim metotlarını "override" ediyoruz.
    // Böylece MenuStrip'in bütün davranışı (tıklama, klavye, hover) aynen kalıyor,
    // sadece görünüm temamıza uyuyor.
    public class NavMenuRenderer : ToolStripProfessionalRenderer
    {
        private static readonly Color NavText = Color.FromArgb(71, 85, 105);

        // Şu an açık olan sayfanın menü öğesi (mavi gösterilir)
        public ToolStripItem ActiveItem { get; set; }

        // Menünün arka planı: düz beyaz
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using var brush = new SolidBrush(Theme.Surface);
            e.Graphics.FillRectangle(brush, e.AffectedBounds);
        }

        // Varsayılan çerçeveyi çizme
        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) { }

        // Öğe arka planı: aktif = açık mavi + solda mavi çizgi, üzerine gelince = açık gri
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            var rect = new Rectangle(Point.Empty, e.Item.Size);
            bool active = e.Item == ActiveItem;
            Color back = active ? Theme.PrimaryLight : e.Item.Selected ? Theme.Hover : Theme.Surface;

            using (var brush = new SolidBrush(back))
                e.Graphics.FillRectangle(brush, rect);

            if (active)
            {
                using var accent = new SolidBrush(Theme.Primary);
                e.Graphics.FillRectangle(accent, 0, 6, 3, rect.Height - 12);
            }
        }

        // Yazı rengi: aktif = mavi, diğerleri = koyu gri
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item == ActiveItem ? Theme.Primary : NavText;
            base.OnRenderItemText(e);
        }
    }
}
