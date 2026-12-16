using System.Data;
using Microsoft.Data.Sqlite;

namespace HospitalSystem;

public static class Database
{
    private static readonly string ConnectionString =
        "Data Source=" + Path.Combine(AppContext.BaseDirectory, "hospital.db");

    private static SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var pragma = connection.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();
        return connection;
    }

    private static SqliteCommand CreateCommand(
        SqliteConnection connection,
        string sql,
        (string Name, object? Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }
        return command;
    }

    public static DataTable Query(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = OpenConnection();
        using var command = CreateCommand(connection, sql, parameters);
        using var reader = command.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    public static int Execute(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = OpenConnection();
        using var command = CreateCommand(connection, sql, parameters);
        return command.ExecuteNonQuery();
    }

    public static object? Scalar(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = OpenConnection();
        using var command = CreateCommand(connection, sql, parameters);
        return command.ExecuteScalar();
    }

    public static void Initialize()
    {
        CreateTables();
        if (Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Departments")) == 0)
        {
            SeedData();
        }
    }

    private static void CreateTables()
    {
        Execute("""
            CREATE TABLE IF NOT EXISTS Departments (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS Staff (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT NOT NULL,
                Position TEXT NOT NULL,
                DepartmentId INTEGER,
                Specialty TEXT,
                Phone TEXT,
                Email TEXT,
                HireDate TEXT NOT NULL,
                Salary REAL NOT NULL DEFAULT 0,
                FOREIGN KEY (DepartmentId) REFERENCES Departments(Id) ON DELETE SET NULL
            );

            CREATE TABLE IF NOT EXISTS Patients (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT NOT NULL,
                FinCode TEXT NOT NULL UNIQUE,
                BirthDate TEXT NOT NULL,
                Gender TEXT NOT NULL,
                Phone TEXT,
                Address TEXT,
                BloodType TEXT,
                RegistrationDate TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Visits (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PatientId INTEGER NOT NULL,
                DoctorId INTEGER,
                VisitDate TEXT NOT NULL,
                Complaint TEXT,
                Diagnosis TEXT,
                Treatment TEXT,
                FOREIGN KEY (PatientId) REFERENCES Patients(Id) ON DELETE CASCADE,
                FOREIGN KEY (DoctorId) REFERENCES Staff(Id) ON DELETE SET NULL
            );

            CREATE TABLE IF NOT EXISTS LabResults (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PatientId INTEGER NOT NULL,
                DoctorId INTEGER,
                TestName TEXT NOT NULL,
                Result TEXT NOT NULL,
                Unit TEXT,
                ReferenceRange TEXT,
                TestDate TEXT NOT NULL,
                Notes TEXT,
                FOREIGN KEY (PatientId) REFERENCES Patients(Id) ON DELETE CASCADE,
                FOREIGN KEY (DoctorId) REFERENCES Staff(Id) ON DELETE SET NULL
            );
            """);
    }

    private static void SeedData()
    {
        Execute("""
            INSERT INTO Departments (Name) VALUES
                ('Kardiologiya'),
                ('Nevrologiya'),
                ('Pediatriya'),
                ('Cərrahiyyə'),
                ('Laboratoriya'),
                ('Qəbul şöbəsi'),
                ('İnzibati şöbə');

            INSERT INTO Staff (FullName, Position, DepartmentId, Specialty, Phone, Email, HireDate, Salary) VALUES
                ('Elçin Məmmədov', 'Həkim', 1, 'Kardioloq', '050 111 22 33', 'elcin.mammadov@klinika.az', '2015-03-10', 2800),
                ('Nigar Hüseynova', 'Həkim', 2, 'Nevroloq', '051 222 33 44', 'nigar.huseynova@klinika.az', '2017-09-01', 2600),
                ('Rauf Əliyev', 'Həkim', 3, 'Pediatr', '055 333 44 55', 'rauf.aliyev@klinika.az', '2019-01-15', 2400),
                ('Səbinə Qasımova', 'Tibb bacısı', 4, '', '070 444 55 66', 'sabina.qasimova@klinika.az', '2020-06-20', 1200),
                ('Tural İsmayılov', 'Laborant', 5, '', '077 555 66 77', 'tural.ismayilov@klinika.az', '2021-02-08', 1300),
                ('Aytən Rzayeva', 'İnzibati işçi', 7, '', '050 666 77 88', 'ayten.rzayeva@klinika.az', '2018-11-12', 1100);

            INSERT INTO Patients (FullName, FinCode, BirthDate, Gender, Phone, Address, BloodType, RegistrationDate) VALUES
                ('Kamran Quliyev', '1AB2C3D', '1985-04-12', 'Kişi', '050 700 80 90', 'Bakı, Nərimanov rayonu', 'A+', '2026-01-10'),
                ('Leyla Həsənova', '2XY9K4M', '1992-08-30', 'Qadın', '055 710 20 30', 'Bakı, Yasamal rayonu', '0+', '2026-02-18'),
                ('Orxan Babayev', '3QW7E5R', '2018-05-21', 'Kişi', '070 720 30 40', 'Sumqayıt şəhəri', 'B+', '2026-03-05'),
                ('Günel Mirzəyeva', '4LM8N2P', '1978-12-02', 'Qadın', '077 730 40 50', 'Bakı, Xətai rayonu', 'AB-', '2026-04-22');

            INSERT INTO Visits (PatientId, DoctorId, VisitDate, Complaint, Diagnosis, Treatment) VALUES
                (1, 1, '2026-11-03 10:30', 'Sinə nahiyəsində ağrı', 'Arterial hipertenziya', 'Antihipertenziv dərman, 2 həftə sonra təkrar qəbul'),
                (2, 2, '2026-11-10 14:00', 'Baş ağrısı, başgicəllənmə', 'Miqren', 'Ağrıkəsici, rejim tövsiyələri'),
                (3, 3, '2026-12-01 09:15', 'Hərarət, öskürək', 'Kəskin respirator infeksiya', 'Simptomatik müalicə, istirahət'),
                (1, 1, '2026-12-10 11:00', 'Nəzarət müayinəsi', 'Arterial hipertenziya, kompensasiya', 'Müalicəyə davam');

            INSERT INTO LabResults (PatientId, DoctorId, TestName, Result, Unit, ReferenceRange, TestDate, Notes) VALUES
                (1, 1, 'Xolesterin (ümumi)', '5.9', 'mmol/L', '< 5.2', '2026-11-03', 'Bir qədər yüksəkdir'),
                (1, 1, 'Qlükoza', '5.1', 'mmol/L', '3.9 - 5.5', '2026-11-03', 'Normadadır'),
                (2, 2, 'Hemoqlobin', '128', 'q/L', '120 - 150', '2026-11-10', 'Normadadır'),
                (3, 3, 'Qan analizi (leykositlər)', '11.2', '10^9/L', '4.0 - 9.0', '2026-12-01', 'İltihab əlaməti'),
                (1, 1, 'Xolesterin (ümumi)', '5.4', 'mmol/L', '< 5.2', '2026-12-10', 'Yaxşılaşma var');
            """);
    }
}
