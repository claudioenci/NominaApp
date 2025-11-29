namespace NominaApp.Modelos
{
    public class Nomina
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public int HorasTrabajadas { get; set; }

        public decimal SalarioBruto { get; set; }
        public decimal AFP { get; set; }
        public decimal ARS { get; set; }
        public decimal SalarioNeto { get; set; }

        public string NombreEmpleado { get; set; }
    }
}