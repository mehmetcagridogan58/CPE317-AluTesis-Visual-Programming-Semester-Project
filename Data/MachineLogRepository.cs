using AluminyumTesisi.Models;
using Microsoft.Data.Sqlite;

namespace AluminyumTesisi.Data
{
    // BaseRepository'den türer (kalıtım): Count() ve OpenConnection() oradan miras alınır.
    public class MachineLogRepository : BaseRepository
    {
        // Count() bu tabloyu saysın diye tablo adını veriyoruz (abstract özelliğin override'ı).
        protected override string TableName => "MachineLogs";


        public List<MachineLog> GetByMachine(int machineId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var list = new List<MachineLog>();
            using (var con = OpenConnection())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText =
                    @"SELECT Id, MachineId, Temperature, Efficiency, OutputQty, RecordedAt
                      FROM MachineLogs
                      WHERE MachineId = $mid";
                cmd.Parameters.AddWithValue("$mid", machineId);

                if (fromDate.HasValue)
                {
                    cmd.CommandText += " AND RecordedAt >= $from";
                    cmd.Parameters.AddWithValue("$from", fromDate.Value.ToString("yyyy-MM-dd 00:00:00"));
                }

                if (toDate.HasValue)
                {
                    cmd.CommandText += " AND RecordedAt <= $to";
                    cmd.Parameters.AddWithValue("$to", toDate.Value.ToString("yyyy-MM-dd 23:59:59"));
                }

                cmd.CommandText += " ORDER BY RecordedAt ASC";

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new MachineLog
                        {
                            Id = r.GetInt32(0),
                            MachineId = r.GetInt32(1),
                            Temperature = r.GetDouble(2),
                            Efficiency = r.GetDouble(3),
                            OutputQty = r.GetInt32(4),
                            RecordedAt = r.GetString(5)
                        });
                    }
                }
            }
            return list;
        }

        public int Add(MachineLog log)
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand(
                @"INSERT INTO MachineLogs (MachineId, Temperature, Efficiency, OutputQty, RecordedAt)
                  VALUES ($mid, $temp, $eff, $qty, $rec)", con))
            {
                cmd.Parameters.AddWithValue("$mid", log.MachineId);
                cmd.Parameters.AddWithValue("$temp", log.Temperature);
                cmd.Parameters.AddWithValue("$eff", log.Efficiency);
                cmd.Parameters.AddWithValue("$qty", log.OutputQty);
                cmd.Parameters.AddWithValue("$rec", log.RecordedAt);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}