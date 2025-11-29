using System.Collections.Generic;
using System.Data.SQLite;
using NominaApp.Modelos;

namespace NominaApp.Repositorios
{
    public class EmpleadoRepositorio : IEmpleadoRepositorio
    {
        public void Agregar(Empleado empleado)
        {
            using var con = Database.GetConnection();
            con.Open();

            string sql = "INSERT INTO empleados (Codigo, Nombre, Departamento, SalarioBase) VALUES (@c,@n,@d,@s)";
            var cmd = new SQLiteCommand(sql, con);

            cmd.Parameters.AddWithValue("@c", empleado.Codigo);
            cmd.Parameters.AddWithValue("@n", empleado.Nombre);
            cmd.Parameters.AddWithValue("@d", empleado.Departamento);
            cmd.Parameters.AddWithValue("@s", empleado.SalarioBase);

            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Empleado empleado)
        {
            using var con = Database.GetConnection();
            con.Open();

            string sql = "UPDATE empleados SET Nombre=@n, Departamento=@d, SalarioBase=@s WHERE Id=@id";
            var cmd = new SQLiteCommand(sql, con);

            cmd.Parameters.AddWithValue("@n", empleado.Nombre);
            cmd.Parameters.AddWithValue("@d", empleado.Departamento);
            cmd.Parameters.AddWithValue("@s", empleado.SalarioBase);
            cmd.Parameters.AddWithValue("@id", empleado.Id);

            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var con = Database.GetConnection();
            con.Open();

            string sql = "DELETE FROM empleados WHERE Id=@id";
            var cmd = new SQLiteCommand(sql, con);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public Empleado ObtenerPorId(int id)
        {
            using var con = Database.GetConnection();
            con.Open();

            string sql = "SELECT * FROM empleados WHERE Id=@id";
            var cmd = new SQLiteCommand(sql, con);

            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new Empleado
            {
                Id = reader.GetInt32(0),
                Codigo = reader.GetString(1),
                Nombre = reader.GetString(2),
                Departamento = reader.GetString(3),
                SalarioBase = reader.GetDecimal(4)
            };
        }

        public List<Empleado> ObtenerTodos()
        {
            var lista = new List<Empleado>();

            using var con = Database.GetConnection();
            con.Open();

            string sql = "SELECT * FROM empleados";
            var cmd = new SQLiteCommand(sql, con);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Empleado
                {
                    Id = reader.GetInt32(0),
                    Codigo = reader.GetString(1),
                    Nombre = reader.GetString(2),
                    Departamento = reader.GetString(3),
                    SalarioBase = reader.GetDecimal(4)
                });
            }

            return lista;
        }
    }
}
