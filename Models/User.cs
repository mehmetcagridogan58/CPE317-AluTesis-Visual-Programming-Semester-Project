using System.ComponentModel;

namespace AluminyumTesisi.Models
{
    // Users tablosundaki bir satır. Şifre hash/salt bilgisi bilerek burada yok,
    // sadece UserRepository içinde kullanılıyor (ekranda görünmesin diye).
    public class User
    {
        [DisplayName("No")]
        public int Id { get; set; }

        [DisplayName("Username")]
        public string Username { get; set; }

        [DisplayName("Full Name")]
        public string FullName { get; set; }

        [DisplayName("Role")]
        public string Role { get; set; }   // "Admin" veya "Worker"

        [DisplayName("Active")]
        public bool IsActive { get; set; }

        [Browsable(false)]
        public bool IsAdmin => Role == "Admin";

        [Browsable(false)]
        public string RoleDisplay => IsAdmin ? "Manager" : "Worker";
    }
}
