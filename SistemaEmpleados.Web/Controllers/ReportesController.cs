using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using SistemaEmpleados.Web.Data;
using SistemaEmpleados.Web.Models;

namespace SistemaEmpleados.Web.Controllers;

public class ReportesController(
    IReporteRepository reportes,
    ICatalogoRepository catalogos) : Controller
{
  
    public async Task<IActionResult> Index(ReporteFiltro filtro)
    {
        ValidarFechas(filtro);

        var vm = new ReporteViewModel
        {
            Filtro = filtro,
            Departamentos = await catalogos.ListarDepartamentosAsync(),
            Puestos = await catalogos.ListarPuestosAsync(),
            Resumen = await reportes.ResumenPorDepartamentoAsync()
        };

        if (ModelState.IsValid)
            vm.Detalle = await reportes.DetalleAsync(filtro);

        return View(vm);
    }

    
    public async Task<IActionResult> ExportarCsv(ReporteFiltro filtro)
    {
        ValidarFechas(filtro);
        if (!ModelState.IsValid)
            return RedirectToAction(nameof(Index));

        var datos = await reportes.DetalleAsync(filtro);
        var inv = CultureInfo.InvariantCulture;

        var csv = new StringBuilder();
        csv.AppendLine("No. empleado,Nombre,Departamento,Puesto,Correo,Fecha ingreso,Antigüedad (años),Salario,Estatus,Fecha baja");
        foreach (var d in datos)
        {
            csv.AppendLine(string.Join(",",
                Csv(d.NumeroEmpleado),
                Csv(d.NombreCompleto),
                Csv(d.Departamento),
                Csv(d.Puesto),
                Csv(d.Correo),
                d.FechaIngreso.ToString("yyyy-MM-dd", inv),
                d.AntiguedadAnios.ToString(inv),
                d.Salario.ToString("0.00", inv),
                Csv(d.Estatus),
                d.FechaBaja?.ToString("yyyy-MM-dd", inv) ?? ""));
        }

        
        byte[] contenido = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
        string archivo = $"ReporteEmpleados_{DateTime.Now:yyyyMMdd_HHmm}.csv";
        return File(contenido, "text/csv", archivo);
    }

    // ---------------------------------------------------------------------

    private void ValidarFechas(ReporteFiltro filtro)
    {
        if (filtro.FechaDesde.HasValue && filtro.FechaHasta.HasValue
            && filtro.FechaDesde > filtro.FechaHasta)
        {
            ModelState.AddModelError(string.Empty,
                "La fecha \"Ingreso desde\" no puede ser mayor que \"Ingreso hasta\".");
        }
    }

  
    private static string Csv(string? valor) =>
        "\"" + (valor ?? string.Empty).Replace("\"", "\"\"") + "\"";
}
