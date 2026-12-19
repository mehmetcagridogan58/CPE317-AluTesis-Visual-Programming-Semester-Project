using Microsoft.Data.Sqlite;

namespace AluminyumTesisi.Data
{
    // ============================================================================
    //  KALITIM (INHERITANCE) ÖRNEĞİ
    // ----------------------------------------------------------------------------
    //  Projedeki 4 repository sınıfı (UserRepository, MachineRepository,
    //  PermissionRepository, MachineLogRepository) bu sınıftan türer.
    //
    //  Neden?
    //   1) Tekrarı önlemek (DRY): Önceden her repository'de neredeyse aynı
    //      Count() metodu ayrı ayrı yazılıydı. Artık tek bir yerde yazılı,
    //      bütün alt sınıflar onu miras alıyor.
    //   2) Ortak davranışı tek yerde toplamak: Veritabanı bağlantısı açma
    //      (OpenConnection) da burada. Bağlantı şekli değişirse sadece bu
    //      dosya değişir.
    //   3) Soyutlama (abstraction): Bu sınıf "abstract" olduğu için tek başına
    //      new BaseRepository() ile oluşturulamaz; sadece bir kalıp/şablondur.
    //   4) Çok biçimlilik (polymorphism): TableName "abstract" bir özelliktir.
    //      Her alt sınıf onu "override" ederek kendi tablo adını verir.
    //      Count() aynı kodla çalıştığı halde, hangi nesne üzerinden
    //      çağrılırsa o nesnenin tablosunu sayar.
    //
    //  Örnek:
    //      BaseRepository repo = new MachineRepository();
    //      repo.Count();   // "SELECT COUNT(*) FROM Machines" çalışır
    //      repo = new UserRepository();
    //      repo.Count();   // "SELECT COUNT(*) FROM Users" çalışır
    // ============================================================================
    public abstract class BaseRepository
    {
        // Her alt sınıf kendi tablo adını vermek ZORUNDA (abstract).
        protected abstract string TableName { get; }

        // Alt sınıfların kullandığı ortak bağlantı metodu.
        // "protected": sadece bu sınıf ve ondan türeyen sınıflar erişebilir (kapsülleme).
        protected SqliteConnection OpenConnection()
        {
            return Database.GetConnection();
        }

        // Tablodaki toplam kayıt sayısı. Bütün repository'ler bu metodu miras alır.
        // "virtual": bir alt sınıf isterse farklı bir sayım için override edebilir.
        public virtual int Count()
        {
            using (var con = OpenConnection())
            using (var cmd = new SqliteCommand($"SELECT COUNT(*) FROM {TableName}", con))
                return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
