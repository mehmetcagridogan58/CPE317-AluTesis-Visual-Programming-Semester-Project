using AluminyumTesisi.Helpers;
using AluminyumTesisi.Models;
using Microsoft.Data.Sqlite;

namespace AluminyumTesisi.Data
{
    // Users tablosu için CRUD işlemleri.
    // BaseRepository'den türer (kalıtım): Count() ve OpenConnection() oradan miras alınır.
    public class UserRepository : BaseRepository
    {
        // Count() bu tabloyu saysın diye tablo adını veriyoruz (abstract özelliğin override'ı).
        protected override string TableName => "Users";

        public List<User> GetAll()
        {
            var list = new List<User>();
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                "SELECT Id, Username, FullName, Role, IsActive FROM Users ORDER BY Role, FullName", con))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                    list.Add(Read(r));
            }
            return list;
        }

        public User GetFirstAdmin()
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                "SELECT Id, Username, FullName, Role, IsActive FROM Users WHERE Role = 'Admin' ORDER BY Id LIMIT 1", con))
            using (var r = cmd.ExecuteReader())
            {
                return r.Read() ? Read(r) : null;
            }
        }


        public bool UsernameExists(string username, int excludeId = 0)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                "SELECT COUNT(*) FROM Users WHERE Username = $u AND Id != $id", con))
            {
                cmd.Parameters.AddWithValue("$u", username);
                cmd.Parameters.AddWithValue("$id", excludeId);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int Add(User user, string password)
        {
            string salt = PasswordHelper.CreateSalt();
            string hash = PasswordHelper.HashPassword(password, salt);

            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                @"INSERT INTO Users (Username, FullName, PasswordHash, Salt, Role, IsActive)
                  VALUES ($u, $f, $h, $s, $r, $a)", con))
            {
                cmd.Parameters.AddWithValue("$u", user.Username);
                cmd.Parameters.AddWithValue("$f", user.FullName);
                cmd.Parameters.AddWithValue("$h", hash);
                cmd.Parameters.AddWithValue("$s", salt);
                cmd.Parameters.AddWithValue("$r", user.Role);
                cmd.Parameters.AddWithValue("$a", user.IsActive ? 1 : 0);
                return cmd.ExecuteNonQuery();
            }
        }

        public int Delete(int id)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand("DELETE FROM Users WHERE Id = $id", con))
            {
                cmd.Parameters.AddWithValue("$id", id);
                return cmd.ExecuteNonQuery();
            }
        }

        public User Authenticate(string username, string password)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                @"SELECT Id, Username, FullName, Role, IsActive, PasswordHash, Salt
                  FROM Users
                  WHERE Username = $u AND IsActive = 1", con))
            {
                cmd.Parameters.AddWithValue("$u", username);
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;

                    string storedHash = r.GetString(5);
                    string salt = r.GetString(6);

                    if (!PasswordHelper.VerifyPassword(password, salt, storedHash))
                        return null;

                    return Read(r);
                }
            }
        }

        public int Update(User user)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                @"UPDATE Users
                  SET Username = $u, FullName = $f, Role = $r, IsActive = $a
                  WHERE Id = $id", con))
            {
                cmd.Parameters.AddWithValue("$u", user.Username);
                cmd.Parameters.AddWithValue("$f", user.FullName);
                cmd.Parameters.AddWithValue("$r", user.Role);
                cmd.Parameters.AddWithValue("$a", user.IsActive ? 1 : 0);
                cmd.Parameters.AddWithValue("$id", user.Id);
                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdatePassword(int userId, string newPassword)
        {
            string salt = PasswordHelper.CreateSalt();
            string hash = PasswordHelper.HashPassword(newPassword, salt);

            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                "UPDATE Users SET PasswordHash = $h, Salt = $s WHERE Id = $id", con))
            {
                cmd.Parameters.AddWithValue("$h", hash);
                cmd.Parameters.AddWithValue("$s", salt);
                cmd.Parameters.AddWithValue("$id", userId);
                return cmd.ExecuteNonQuery();
            }
        }

        private static User Read(SqliteDataReader r) => new User
        {
            Id = r.GetInt32(0),
            Username = r.GetString(1),
            FullName = r.GetString(2),
            Role = r.GetString(3),
            IsActive = r.GetInt32(4) == 1
        };
    }
}
