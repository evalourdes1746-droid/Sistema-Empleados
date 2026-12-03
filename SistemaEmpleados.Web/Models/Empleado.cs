using System.ComponentModel.DataAnnotations;

namespace SistemaEmpleados.Web.Models;

public class Empleado
{
    public int IdEmpleado { get; set; }

    [Display(Name = "No. empleado")]
    public string? NumeroEmpleado { get; set; }

    [Display(Name = "Nombre(s)")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(60, ErrorMessage = "Máximo {1} caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Apellido paterno")]
    [Required(ErrorMessage = "El apellido paterno es obligatorio.")]
    [StringLength(60, ErrorMessage = "Máximo {1} caracteres.")]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [Display(Name = "Apellido materno")]
    [StringLength(60, ErrorMessage = "Máximo {1} caracteres.")]
    public string? ApellidoMaterno { get; set; }

    [Display(Name = "Correo electrónico")]
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Escribe un correo válido.")]
    [StringLength(120, ErrorMessage = "Máximo {1} caracteres.")]
    public string Correo { get; set; } = string.Empty;

    [Display(Name = "Teléfono")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "El teléfono debe tener 10 dígitos, sin espacios.")]
    public string? Telefono { get; set; }

    [Display(Name = "Fecha de ingreso")]
    [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
    [DataType(DataType.Date)]
    public DateTime? FechaIngreso { get; set; }

    [Display(Name = "Salario mensual")]
    [Required(ErrorMessage = "El salario es obligatorio.")]
    [Range(typeof(decimal), "0.01", "9999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "El salario debe ser mayor a cero.")]
    public decimal? Salario { get; set; }

    [Display(Name = "Departamento")]
    [Required(ErrorMessage = "Selecciona un departamento.")]
    public int? IdDepartamento { get; set; }

    [Display(Name = "Puesto")]
    [Required(ErrorMessage = "Selecciona un puesto.")]
    public int? IdPuesto { get; set; }

    
    public string? Departamento { get; set; }
    public string? Puesto { get; set; }

    public bool Activo { get; set; } = true;

    // Auditoría
    public DateTime? FechaRegistro { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public DateTime? FechaBaja { get; set; }

    public string NombreCompleto =>
        string.Join(" ", new[] { Nombre, ApellidoPaterno, ApellidoMaterno }
            .Where(s => !string.IsNullOrWhiteSpace(s)));
}
