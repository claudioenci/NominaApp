using System.Collections.Generic;
using NominaApp.Modelos;

namespace NominaApp.Repositorios
{
    public interface IEmpleadoRepositorio
    {
        void Agregar(Empleado empleado);
        void Actualizar(Empleado empleado);
        void Eliminar(int id);
        Empleado ObtenerPorId(int id);
        List<Empleado> ObtenerTodos();
    }
}
