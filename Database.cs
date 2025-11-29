using System.Data.SQLite;
using System.IO;

namespace NominaApp
{
    public static class Database
    {
        private static string dbPath = "nomina.db";

        public static SQLiteConnection GetConnection()
        {
            if (!File.Exists(dbPath))
                CrearBaseDeDatos();

            return new SQLiteConnection($"Data Source={dbPath}");
        }

        private static void CrearBaseDeDatos()
        {
            SQLiteConnection.CreateFile(dbPath);

            using var con = new SQLiteConnection($"Data Source={dbPath}");
            con.Open();

            string empleados = @"
                CREATE TABLE empleados (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Codigo TEXT NOT NULL,
                    Nombre TEXT NOT NULL,
                    Departamento TEXT NOT NULL,
                    SalarioBase DECIMAL NOT NULL
                );";

            string nomina = @"
                CREATE TABLE nomina (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmpleadoId INTEGER NOT NULL,
                    HorasTrabajadas INTEGER DEFAULT 160,
                    SalarioBruto DECIMAL,
                    AFP DECIMAL,
                    ARS DECIMAL,
                    SalarioNeto DECIMAL,
                    FOREIGN KEY (EmpleadoId) REFERENCES empleados(Id)
                );";

            using (var cmd = new SQLiteCommand(empleados, con))
                cmd.ExecuteNonQuery();

            using (var cmd = new SQLiteCommand(nomina, con))
                cmd.ExecuteNonQuery();
        }
    }
}
