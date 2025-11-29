using System;
using NominaApp.Repositorios;
using NominaApp.Modelos;

namespace NominaApp
{
    class Program
    {
        static void Main()
        {
            Console.Title = "Sistema de Nómina - Servicios Corporativos Caribe SRL";
            var empleadoRepo = new EmpleadoRepositorio();
            var nominaRepo = new NominaRepositorio();

            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("      SISTEMA DE NÓMINA - CARIBE SRL");
                Console.WriteLine("==============================================");
                Console.WriteLine("1. Registrar empleado");
                Console.WriteLine("2. Listar empleados");
                Console.WriteLine("3. Editar empleado");
                Console.WriteLine("4. Eliminar empleado");
                Console.WriteLine("5. Registrar horas trabajadas");
                Console.WriteLine("6. Calcular nómina mensual");
                Console.WriteLine("7. Generar reporte mensual");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = int.Parse(Console.ReadLine() ?? "0");

                switch (opcion)
                {
                    case 1:
                        RegistrarEmpleado(empleadoRepo);
                        break;
                    case 2:
                        ListarEmpleados(empleadoRepo);
                        break;
                    case 3:
                        EditarEmpleado(empleadoRepo);
                        break;
                    case 4:
                        EliminarEmpleado(empleadoRepo);
                        break;
                    case 5:
                        RegistrarHoras(empleadoRepo, nominaRepo);
                        break;
                    case 6:
                        CalcularNomina(empleadoRepo, nominaRepo);
                        break;
                    case 7:
                        GenerarReporte(nominaRepo);
                        break;
                }

                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 0);
        }

        // ==========================
        // FUNCIONES DEL MENÚ
        // ==========================

        static void RegistrarEmpleado(EmpleadoRepositorio repo)
        {
            Console.Clear();
            Console.WriteLine("=== Registrar Empleado ===");

            Console.Write("Código: ");
            string codigo = Console.ReadLine();

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Departamento: ");
            string depto = Console.ReadLine();

            Console.Write("Salario Base: ");
            decimal salario = decimal.Parse(Console.ReadLine());

            var empleado = new Empleado
            {
                Codigo = codigo,
                Nombre = nombre,
                Departamento = depto,
                SalarioBase = salario
            };

            repo.Agregar(empleado);
            Console.WriteLine("Empleado registrado correctamente.");
        }

        static void ListarEmpleados(EmpleadoRepositorio repo)
        {
            Console.Clear();
            Console.WriteLine("=== Lista de Empleados ===");

            var empleados = repo.ObtenerTodos();

            foreach (var e in empleados)
            {
                Console.WriteLine($"ID: {e.Id} | {e.Codigo} | {e.Nombre} | {e.Departamento} | RD${e.SalarioBase}");
            }
        }

        static void EditarEmpleado(EmpleadoRepositorio repo)
        {
            Console.Clear();
            Console.WriteLine("=== Editar Empleado ===");

            Console.Write("ID del empleado: ");
            int id = int.Parse(Console.ReadLine());

            var e = repo.ObtenerPorId(id);

            if (e == null)
            {
                Console.WriteLine("Empleado no encontrado.");
                return;
            }

            Console.Write($"Nuevo nombre ({e.Nombre}): ");
            e.Nombre = Console.ReadLine();

            Console.Write($"Nuevo departamento ({e.Departamento}): ");
            e.Departamento = Console.ReadLine();

            Console.Write($"Nuevo salario ({e.SalarioBase}): ");
            e.SalarioBase = decimal.Parse(Console.ReadLine());

            repo.Actualizar(e);
            Console.WriteLine("Empleado actualizado.");
        }

        static void EliminarEmpleado(EmpleadoRepositorio repo)
        {
            Console.Clear();
            Console.WriteLine("=== Eliminar Empleado ===");

            Console.Write("ID del empleado: ");
            int id = int.Parse(Console.ReadLine());

            repo.Eliminar(id);
            Console.WriteLine("Empleado eliminado.");
        }

        static void RegistrarHoras(EmpleadoRepositorio repo, NominaRepositorio nominaRepo)
        {
            Console.Clear();
            Console.WriteLine("=== Registrar Horas Trabajadas ===");

            Console.Write("ID del empleado: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Horas trabajadas en el mes: ");
            int horas = int.Parse(Console.ReadLine());

            nominaRepo.RegistrarHoras(id, horas);
            Console.WriteLine("Horas registradas.");
        }

        static void CalcularNomina(EmpleadoRepositorio repo, NominaRepositorio nominaRepo)
        {
            Console.Clear();
            Console.WriteLine("=== Cálculo de Nómina ===");

            var empleados = repo.ObtenerTodos();

            foreach (var e in empleados)
            {
                nominaRepo.CalcularNomina(e);
            }

            Console.WriteLine("Nómina mensual calculada.");
        }

        static void GenerarReporte(NominaRepositorio repo)
        {
            Console.Clear();
            Console.WriteLine("=== Reporte Mensual ===");

            var reporte = repo.ObtenerReporte();

            decimal total = 0;

            foreach (var n in reporte)
            {
                Console.WriteLine($"{n.NombreEmpleado} | Bruto: {n.SalarioBruto} | AFP: {n.AFP} | ARS: {n.ARS} | Neto: {n.SalarioNeto}");
                total += n.SalarioNeto;
            }

            Console.WriteLine($"\nTotal pagado por la empresa: RD${total}");
        }
    }
}
