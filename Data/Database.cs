using Microsoft.Data.Sqlite;

namespace AluminyumTesisi.Data
{
    // Tüm veritabanı bağlantıları buradan açılır.
    // Veritabanı dosyası: arkadaşımızın hazırladığı aliminyum.db (proje klasöründe).
    // Derlemede bin klasörüne kopyalanır; CREATE IF NOT EXISTS tablolar varsa dokunmaz.
    public static class Database
    {
        public static string DbPath = Path.Combine(AppContext.BaseDirectory, "aliminyum.db");

        public static SqliteConnection GetConnection()
        {
            var con = new SqliteConnection("Data Source=" + DbPath);
            con.Open();
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "PRAGMA foreign_keys = ON;";
                cmd.ExecuteNonQuery();
            }
            return con;
        }

        public static void Initialize()
        {
            using (var con = GetConnection())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Users (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Username      TEXT NOT NULL UNIQUE,
    FullName      TEXT NOT NULL,
    PasswordHash  TEXT NOT NULL,
    Salt          TEXT NOT NULL,
    Role          TEXT NOT NULL CHECK (Role IN ('Admin', 'Worker')),
    IsActive      INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);
CREATE TABLE IF NOT EXISTS Machines (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Code          TEXT NOT NULL UNIQUE,
    Name          TEXT NOT NULL,
    MachineType   TEXT NOT NULL,
    MaxTemp       REAL NOT NULL CHECK (MaxTemp > 0),
    Status        TEXT NOT NULL DEFAULT 'Stopped'
                  CHECK (Status IN ('Running', 'Stopped', 'Maintenance', 'Fault'))
);
CREATE TABLE IF NOT EXISTS UserMachinePermissions (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId        INTEGER NOT NULL,
    MachineId     INTEGER NOT NULL,
    CanViewChart  INTEGER NOT NULL DEFAULT 0 CHECK (CanViewChart IN (0, 1)),
    UNIQUE (UserId, MachineId),
    FOREIGN KEY (UserId)    REFERENCES Users(Id)    ON DELETE CASCADE,
    FOREIGN KEY (MachineId) REFERENCES Machines(Id) ON DELETE CASCADE
);
CREATE TABLE IF NOT EXISTS MachineLogs (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    MachineId     INTEGER NOT NULL,
    Temperature   REAL NOT NULL,
    Efficiency    REAL NOT NULL CHECK (Efficiency >= 0 AND Efficiency <= 100),
    OutputQty     INTEGER NOT NULL CHECK (OutputQty >= 0),
    RecordedAt    TEXT NOT NULL,
    FOREIGN KEY (MachineId) REFERENCES Machines(Id) ON DELETE CASCADE
);";
                cmd.ExecuteNonQuery();
            }
            Seed();
        }

        // Örnek veri: SADECE ilk açılışta (hiç kullanıcı yokken) eklenir.
        // Böylece Admin sonradan bir makineyi/yetkiyi silerse, program
        // tekrar açıldığında o veri geri gelmez.
        private static void Seed()
        {
            var users = new UserRepository();
            if (users.Count() > 0) return;

            // --- Kullanıcılar ---
            // (Arayüz İngilizce ama kişi adları Türkçe karakterli kalabilir.)
            users.Add(new Models.User { Username = "admin",  FullName = "System Manager", Role = "Admin",  IsActive = true }, "admin123");
            users.Add(new Models.User { Username = "ahmet",  FullName = "Ahmet Yılmaz",      Role = "Worker", IsActive = true }, "123456");
            users.Add(new Models.User { Username = "mehmet", FullName = "Mehmet Kaya",       Role = "Worker", IsActive = true }, "123456");

            // --- Makineler ---
            var machines = new MachineRepository();
            machines.Add(new Models.Machine { Code = "FIR-01", Name = "Melting Furnace 1",  MachineType = "Furnace", MaxTemp = 750, Status = "Running" });
            machines.Add(new Models.Machine { Code = "DOK-01", Name = "Casting Unit 1",     MachineType = "Casting", MaxTemp = 680, Status = "Running" });
            machines.Add(new Models.Machine { Code = "PRS-01", Name = "Extrusion Press 1",  MachineType = "Press",   MaxTemp = 520, Status = "Stopped" });
            machines.Add(new Models.Machine { Code = "SGT-01", Name = "Cooling Line 1",     MachineType = "Cooling", MaxTemp = 120, Status = "Maintenance" });

            // GetAll() koda göre alfabetik sıralı döndüğü için index ([0], [1]) yerine
            // makineleri koduyla buluyoruz.
            var allUsers = users.GetAll();
            var allMachines = machines.GetAll();
            var ahmet  = allUsers.Find(u => u.Username == "ahmet");
            var mehmet = allUsers.Find(u => u.Username == "mehmet");
            var fir = allMachines.Find(m => m.Code == "FIR-01");
            var dok = allMachines.Find(m => m.Code == "DOK-01");
            var prs = allMachines.Find(m => m.Code == "PRS-01");

            // --- Yetkiler ---
            var perms = new PermissionRepository();
            if (ahmet != null && fir != null && dok != null)
            {
                perms.SaveUserPermissions(ahmet.Id, new List<(int, bool)>
                {
                    (fir.Id, true),    // Fırın: grafik yetkisi VAR
                    (dok.Id, false)    // Döküm: grafik yetkisi YOK
                });
            }
            if (mehmet != null && prs != null)
            {
                perms.SaveUserPermissions(mehmet.Id, new List<(int, bool)>
                {
                    (prs.Id, true)     // Pres: grafik yetkisi VAR
                });
            }

            // --- Ölçüm kayıtları (grafik verisi) ---
            // Sabit tohumlu Random: her ilk kurulumda aynı "rastgele" veri oluşur.
            // Son 24 saat, saatte bir kayıt.
            var rnd = new Random(42);
            var logs = new MachineLogRepository();
            var startTime = DateTime.Now.Date.AddHours(DateTime.Now.Hour).AddHours(-23);

            foreach (var m in allMachines)
            {
                for (int i = 0; i < 24; i++)
                {
                    double tempRatio = 0.75 + rnd.NextDouble() * 0.20;   // MaxTemp'in %75-95'i

                    // Demo için: Fırında 2 kez sıcaklık sınırı aşılsın (alarm/kırmızı gösterimi)
                    if (m.Code == "FIR-01" && (i == 9 || i == 17))
                        tempRatio = 1.03 + rnd.NextDouble() * 0.04;

                    logs.Add(new Models.MachineLog
                    {
                        MachineId   = m.Id,
                        Temperature = Math.Round(m.MaxTemp * tempRatio, 1),
                        Efficiency  = Math.Round(75 + rnd.NextDouble() * 20, 1),  // %75-95
                        OutputQty   = 100 + rnd.Next(0, 80),
                        RecordedAt  = startTime.AddHours(i).ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }
            }
        }
    }
}
