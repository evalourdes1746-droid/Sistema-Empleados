namespace SistemaEmpleados.Web.Models;

public class Departamento
{
    public int IdDepartamento { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class Puesto
{
    public int IdPuesto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal SalarioBase { get; set; }
}
