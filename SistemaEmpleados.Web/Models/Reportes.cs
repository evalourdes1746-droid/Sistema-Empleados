using System.ComponentModel.DataAnnotations;

namespace SistemaEmpleados.Web.Models;

/// <summary>Filtros opcionales del reporte de detalle.</summary>
public class ReporteFiltro
{
    [Display(Name = "Departamento")]
    public int? IdDepartamento { get; set; }

    [Display(Name = "Puesto")]
    public int? IdPuesto { get; set; }

    [Display(Name = "Estatus")]
    public bool? Activo { get; set; }

    [Display(Name = "Ingreso desde")]
    [DataType(DataType.Date)]
    public DateTime? FechaDesde { get; set; }

    [Display(Name = "Ingreso hasta")]
    [DataType(DataType.Date)]
    public DateTime? FechaHasta { get; set; }
}

/// <summary>Fila del reporte 1: detalle de empleados.</summary>
public class ReporteDetalleItem
{
    public string NumeroEmpleado { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Departamento { get; set; } = string.Empty;
    public string Puesto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; }
    public int AntiguedadAnios { get; set; }
    public decimal Salario { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public DateTime? FechaBaja { get; set; }
}

/// <summary>Fila del reporte 2: resumen por departamento.</summary>
public class ReporteResumenItem
{
    public int IdDepartamento { get; set; }
    public string Departamento { get; set; } = string.Empty;
    public int EmpleadosActivos { get; set; }
    public int EmpleadosBaja { get; set; }
    public decimal NominaMensual { get; set; }
    public decimal SalarioPromedio { get; set; }
}


public class ReporteViewModel
{
    public ReporteFiltro Filtro { get; set; } = new();
    public List<ReporteResumenItem> Resumen { get; set; } = [];
    public List<ReporteDetalleItem> Detalle { get; set; } = [];
    public List<Departamento> Departamentos { get; set; } = [];
    public List<Puesto> Puestos { get; set; } = [];

    // Totales del resumen
    public int TotalActivos => Resumen.Sum(r => r.EmpleadosActivos);
    public int TotalBajas => Resumen.Sum(r => r.EmpleadosBaja);
    public decimal TotalNomina => Resumen.Sum(r => r.NominaMensual);
    public decimal PromedioGeneral => TotalActivos == 0 ? 0 : TotalNomina / TotalActivos;
}
