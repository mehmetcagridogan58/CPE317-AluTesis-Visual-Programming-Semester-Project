using System.Drawing.Drawing2D;

namespace AluminyumTesisi.Helpers
{
    // Profil fotoğrafları veritabanında değil, uygulama klasöründeki "Photos"
    // klasöründe <kullaniciadi>.png olarak tutulur (şemayı değiştirmemek için).
    public static class ProfilePhotoHelper
    {
        // İsimler Türkçe olabilir: "ismail" -> "İ" olsun diye baş harfler Türkçe kurala göre büyütülür.
        private static readonly System.Globalization.CultureInfo TurkishCulture = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");

        public static string PhotoFolder = Path.Combine(AppContext.BaseDirectory, "Photos");

        public static string GetPhotoPath(string username)
        {
            return Path.Combine(PhotoFolder, username + ".png");
        }

        // Fotoğraf varsa onu, yoksa baş harflerden oluşan bir avatar döner.
        public static Image LoadPhoto(string username, string fullName, int size)
        {
            string path = GetPhotoPath(username);
            if (File.Exists(path))
            {
                // Dosyayı kilitlememek için önce belleğe kopyalıyoruz.
                using (var fs = File.OpenRead(path))
                using (var img = Image.FromStream(fs))
                    return new Bitmap(img);
            }
            return CreateInitialsAvatar(fullName, size);
        }

        public static void SavePhoto(string username, string sourceFile)
        {
            Directory.CreateDirectory(PhotoFolder);
            using (var img = Image.FromFile(sourceFile))
            using (var bmp = new Bitmap(img))
                bmp.Save(GetPhotoPath(username), System.Drawing.Imaging.ImageFormat.Png);
        }

        private static Image CreateInitialsAvatar(string fullName, int size)
        {
            string initials = string.Concat(
                (fullName ?? "?").Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                 .Take(2).Select(p => char.ToUpper(p[0], TurkishCulture)));

            var bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var brush = new SolidBrush(Theme.Primary))
            using (var font = new Font(Theme.FontName, size / 3f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillRectangle(brush, 0, 0, size, size);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(initials, font, Brushes.White, new RectangleF(0, 0, size, size), sf);
            }
            return bmp;
        }
    }
}
