using System.Collections.Generic;
using System.Data.SQLite;
using NominaApp.Modelos;

namespace NominaApp.Repositorios
{
    public class NominaRepositorio
    {
        public void RegistrarHoras(int empleadoId, int horas)
        {
            using var con = Database.GetConnection();
            con.Open();

            string sql = "INSERT INTO nomina (EmpleadoId, HorasTrabajadas) VALUES (@id,@h)";
            var cmd = new SQLiteCommand(sql, con);

            cmd.Parameters.AddWithValue("@id", empleadoId);
            cmd.Parameters.AddWithValue("@h", horas);

            cmd.ExecuteNonQuery();
        }

        public void CalcularNomina(Empleado empleado)
        {
            using var con = Database.GetConnection();
            con.Open();

            string sqlHoras = "SELECT HorasTrabajadas FROM nomina WHERE EmpleadoId=@id ORDER BY Id DESC LIMIT 1";
            var cmdHoras = new SQLiteCommand(sqlHoras, con);
            cmdHoras.Parameters.AddWithValue("@id", empleado.Id);

            int horas = int.Parse(cmdHoras.ExecuteScalar()?.ToString() ?? "160");

            decimal salarioBruto = empleado.SalarioBase;
            decimal afp = salarioBruto * 0.0287m;
            decimal ars = salarioBruto * 0.0304m;

            decimal neto = salarioBruto - afp - ars;

            string sql = @"UPDATE nomina SET 
                            SalarioBruto=@b, AFP=@afp, ARS=@ars, SalarioNeto=@n 
                           WHERE EmpleadoId=@id 
                           ORDER BY Id DESC LIMIT 1";

            var cmd = new SQLiteCommand(sql, con);

            cmd.Parameters.AddWithValue("@b", salarioBruto);
            cmd.Parameters.AddWithValue("@afp", afp);
            cmd.Parameters.AddWithValue("@ars", ars);
            cmd.Parameters.AddWithValue("@n", neto);
            cmd.Parameters.AddWithValue("@id", empleado.Id);

            cmd.ExecuteNonQuery();
        }

        public List<Nomina> ObtenerReporte()
        {
            var lista = new List<Nomina>();

            using var con = Database.GetConnection();
            con.Open();

            string sql = @"SELECT n.Id, e.Nombre, n.SalarioBruto, n.AFP, n.ARS, n.SalarioNeto
                           FROM nomina n
                           INNER JOIN empleados e ON n.EmpleadoId = e.Id";

            var cmd = new SQLiteCommand(sql, con);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Nomina
                {
                    Id = reader.GetInt32(0),
                    NombreEmpleado = reader.GetString(1),
                    SalarioBruto = reader.GetDecimal(2),
                    AFP = reader.GetDecimal(3),
                    ARS = reader.GetDecimal(4),
                    SalarioNeto = reader.GetDecimal(5)
                });
            }

            return lista;
        }
    }
}