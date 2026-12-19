using AluminyumTesisi.Models;
using Microsoft.Data.Sqlite;

namespace AluminyumTesisi.Data
{
    // BaseRepository'den türer (kalıtım): Count() ve OpenConnection() oradan miras alınır.
    public class PermissionRepository : BaseRepository
    {
        // Count() bu tabloyu saysın diye tablo adını veriyoruz (abstract özelliğin override'ı).
        protected override string TableName => "UserMachinePermissions";


        // Admin ekranı: Tüm makineleri ve seçili işçinin erişim/chart yetkisini getirir
        public List<MachinePermission> GetAllWithUserStatus(int userId)
        {
            var list = new List<MachinePermission>();
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                @"SELECT m.Id, m.Code, m.Name, m.Status,
                         CASE WHEN p.Id IS NOT NULL THEN 1 ELSE 0 END AS HasAccess,
                         COALESCE(p.CanViewChart, 0) AS CanViewChart
                  FROM Machines m
                  LEFT JOIN UserMachinePermissions p
                         ON p.MachineId = m.Id AND p.UserId = $uid
                  ORDER BY m.Code", con))
            {
                cmd.Parameters.AddWithValue("$uid", userId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new MachinePermission
                        {
                            MachineId = r.GetInt32(0),
                            MachineCode = r.GetString(1),
                            MachineName = r.GetString(2),
                            MachineStatus = r.GetString(3),
                            HasAccess = r.GetInt32(4) == 1,
                            CanViewChart = r.GetInt32(5) == 1
                        });
                    }
                }
            }
            return list;
        }

        // İşçi ekranı: Sadece işçinin yetkili olduğu makineleri getirir
        public List<Machine> GetAuthorizedMachines(int userId)
        {
            var list = new List<Machine>();
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                @"SELECT m.Id, m.Code, m.Name, m.MachineType, m.MaxTemp, m.Status
                  FROM Machines m
                  INNER JOIN UserMachinePermissions p ON p.MachineId = m.Id
                  WHERE p.UserId = $uid
                  ORDER BY m.Code", con))
            {
                cmd.Parameters.AddWithValue("$uid", userId);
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
            }
            return list;
        }

        // Belirli işçinin belirli makinede Chart butonunu açma yetkisi var mı?
        public bool CanViewChart(int userId, int machineId)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                @"SELECT COUNT(*) FROM UserMachinePermissions
                  WHERE UserId = $uid AND MachineId = $mid AND CanViewChart = 1", con))
            {
                cmd.Parameters.AddWithValue("$uid", userId);
                cmd.Parameters.AddWithValue("$mid", machineId);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // TRANSACTION: İşçinin eski yetkilerini silip yenilerini tek blokta kaydeder
        public void SaveUserPermissions(int userId, List<(int MachineId, bool CanViewChart)> permissions)
        {
            using (var con = OpenConnection())
            using (var tx = con.BeginTransaction())
            {
                try
                {
                    using (var delCmd = con.CreateCommand())
                    {
                        delCmd.Transaction = tx;
                        delCmd.CommandText = "DELETE FROM UserMachinePermissions WHERE UserId = $uid";
                        delCmd.Parameters.AddWithValue("$uid", userId);
                        delCmd.ExecuteNonQuery();
                    }

                    foreach (var item in permissions)
                    {
                        using (var insCmd = con.CreateCommand())
                        {
                            insCmd.Transaction = tx;
                            insCmd.CommandText =
                                @"INSERT INTO UserMachinePermissions (UserId, MachineId, CanViewChart)
                                  VALUES ($uid, $mid, $chart)";
                            insCmd.Parameters.AddWithValue("$uid", userId);
                            insCmd.Parameters.AddWithValue("$mid", item.MachineId);
                            insCmd.Parameters.AddWithValue("$chart", item.CanViewChart ? 1 : 0);
                            insCmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}