
using System.Data.SQLite;

namespace NominaApp
{
    public static class DatabaseInitializer
    {
        public static void CrearTablas(SQLiteConnection conexion)
        {
            string sqlEmpleados = @"
                CREATE TABLE IF NOT EXISTS empleados (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    codigo TEXT NOT NULL UNIQUE,
                    nombre TEXT NOT NULL,
                    departamento TEXT NOT NULL,
                    salarioBase REAL NOT NULL
                );
            ";

            string sqlNominas = @"
                CREATE TABLE IF NOT EXISTS nominas (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    empleadoId INTEGER NOT NULL,
                    salarioBruto REAL NOT NULL,
                    afp REAL NOT NULL,
                    ars REAL NOT NULL,
                    isr REAL NOT NULL,
                    salarioNeto REAL NOT NULL,
                    fecha TEXT NOT NULL,
                    FOREIGN KEY (empleadoId) REFERENCES empleados(id)
                );
            ";

            using (var cmd = new SQLiteCommand(sqlEmpleados, conexion))
            {
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new SQLiteCommand(sqlNominas, conexion))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}