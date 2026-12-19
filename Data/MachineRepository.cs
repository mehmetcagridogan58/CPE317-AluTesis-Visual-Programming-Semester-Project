using AluminyumTesisi.Models;
using Microsoft.Data.Sqlite;

namespace AluminyumTesisi.Data
{
    // Machines tablosu için CRUD işlemleri.
    // BaseRepository'den türer (kalıtım): Count() ve OpenConnection() oradan miras alınır.
    public class MachineRepository : BaseRepository
    {
        // Count() bu tabloyu saysın diye tablo adını veriyoruz (abstract özelliğin override'ı).
        protected override string TableName => "Machines";

        public List<Machine> GetAll()
        {
            var list = new List<Machine>();
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                "SELECT Id, Code, Name, MachineType, MaxTemp, Status FROM Machines ORDER BY Code", con))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new Machine
                    {
                        Id = r.GetInt32(0),
                        Code = r.GetString(1),
                        Name = r.GetString(2),
                        MachineType = r.GetString(3),
                        MaxTemp = r.GetDouble(4),
                        Status = r.GetString(5)
                    });
                }
            }
            return list;
        }

        public bool CodeExists(string code, int excludeId = 0)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                "SELECT COUNT(*) FROM Machines WHERE Code = $c AND Id != $id", con))
            {
                cmd.Parameters.AddWithValue("$c", code);
                cmd.Parameters.AddWithValue("$id", excludeId);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int Add(Machine m)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                @"INSERT INTO Machines (Code, Name, MachineType, MaxTemp, Status)
                  VALUES ($c, $n, $t, $mx, $s)", con))
            {
                cmd.Parameters.AddWithValue("$c", m.Code);
                cmd.Parameters.AddWithValue("$n", m.Name);
                cmd.Parameters.AddWithValue("$t", m.MachineType);
                cmd.Parameters.AddWithValue("$mx", m.MaxTemp);
                cmd.Parameters.AddWithValue("$s", m.Status);
                return cmd.ExecuteNonQuery();
            }
        }

        // Makine silinince ona ait yetkiler ve loglar da CASCADE ile silinir.
        public int Delete(int id)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand("DELETE FROM Machines WHERE Id = $id", con))
            {
                cmd.Parameters.AddWithValue("$id", id);
                return cmd.ExecuteNonQuery();
            }
        }


        public int Update(Machine m)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                @"UPDATE Machines
                  SET Code = $c, Name = $n, MachineType = $t, MaxTemp = $mx, Status = $s
                  WHERE Id = $id", con))
            {
                cmd.Parameters.AddWithValue("$c", m.Code);
                cmd.Parameters.AddWithValue("$n", m.Name);
                cmd.Parameters.AddWithValue("$t", m.MachineType);
                cmd.Parameters.AddWithValue("$mx", m.MaxTemp);
                cmd.Parameters.AddWithValue("$s", m.Status);
                cmd.Parameters.AddWithValue("$id", m.Id);
                return cmd.ExecuteNonQuery();
            }
        }

        public int UpdateStatus(int id, string status)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                "UPDATE Machines SET Status = $s WHERE Id = $id", con))
            {
                cmd.Parameters.AddWithValue("$s", status);
                cmd.Parameters.AddWithValue("$id", id);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
