using AluminyumTesisi.Data;
using AluminyumTesisi.Forms;
using AluminyumTesisi.Models;

namespace AluminyumTesisi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Arayüz dili İngilizce: tarih/sayı biçimleri de İngilizce olsun
            // (örn. "312.5" ve "Saturday, December 19, 2026").
            // Bu sadece biçimlendirmeyi etkiler; Türkçe karakterler (ç, ğ, ı, İ, ö, ş, ü)
            // TextBox'lara yazılabilir ve SQLite'a UTF-8 olarak aynen kaydedilir.
            var english = System.Globalization.CultureInfo.GetCultureInfo("en-US");
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = english;
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = english;
            Thread.CurrentThread.CurrentCulture = english;
            Thread.CurrentThread.CurrentUICulture = english;

            // Hiçbir yerde yakalanmamış bir hata olursa program çökmesin,
            // kullanıcıya mesaj gösterilsin.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => ShowFatalError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowFatalError(e.ExceptionObject as Exception);

            try
            {
                Database.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the database:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Login -> Ana ekran döngüsü:
            // Ana ekranda "Çıkış Yap" denirse tekrar login açılır,
            // pencere kapatılırsa ya da login'de Exit denirse program biter.
            while (true)
            {
                User user;
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                    user = login.LoggedInUser;
                }

                var main = new MainForm(user);
                Application.Run(main);

                if (!main.LoggedOut)
                    return;
            }
        }

        private static void ShowFatalError(Exception ex)
        {
            MessageBox.Show("An unexpected error occurred:\n" + (ex?.Message ?? "Unknown error"),
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
