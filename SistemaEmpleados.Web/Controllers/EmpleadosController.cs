using Microsoft.AspNetCore.Mvc;
using SistemaEmpleados.Web.Data;
using SistemaEmpleados.Web.Models;

namespace SistemaEmpleados.Web.Controllers;

/// <summary>
/// ABC de empleados: Altas (Crear), Bajas (Baja) y Cambios (Editar).
/// </summary>
public class EmpleadosController(
    IEmpleadoRepository empleados,
    ICatalogoRepository catalogos) : Controller
{
    // GET: /Empleados?busqueda=ana&mostrarBajas=true
    public async Task<IActionResult> Index(string? busqueda, bool mostrarBajas = false)
    {
        ViewBag.Busqueda = busqueda;
        ViewBag.MostrarBajas = mostrarBajas;

        var lista = await empleados.ListarAsync(soloActivos: !mostrarBajas, busqueda);
        return View(lista);
    }

    // GET: /Empleados/Detalle/5
    public async Task<IActionResult> Detalle(int id)
    {
        var empleado = await empleados.ObtenerPorIdAsync(id);
        return empleado is null ? NotFound() : View(empleado);
    }

    // ===================== A = ALTA =====================

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        await CargarCatalogosAsync();
        return View(new Empleado { FechaIngreso = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Empleado empleado)
    {
        if (ModelState.IsValid)
        {
            try
            {
                int idNuevo = await empleados.InsertarAsync(empleado);
                TempData["Exito"] = $"Se registró a {empleado.NombreCompleto} correctamente.";
                return RedirectToAction(nameof(Detalle), new { id = idNuevo });
            }
            catch (ReglaNegocioException ex)
            {
                // Mensaje del stored procedure, por ejemplo: correo duplicado
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CargarCatalogosAsync();
        return View(empleado);
    }

    // ===================== C = CAMBIO =====================

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var empleado = await empleados.ObtenerPorIdAsync(id);
        if (empleado is null)
            return NotFound();

        if (!empleado.Activo)
        {
            TempData["Error"] = "No se puede editar a un empleado dado de baja. Reactívalo primero.";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        await CargarCatalogosAsync();
        return View(empleado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Empleado empleado)
    {
        if (id != empleado.IdEmpleado)
            return BadRequest();

        if (ModelState.IsValid)
        {
            try
            {
                await empleados.ActualizarAsync(empleado);
                TempData["Exito"] = $"Se actualizaron los datos de {empleado.NombreCompleto}.";
                return RedirectToAction(nameof(Detalle), new { id });
            }
            catch (ReglaNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CargarCatalogosAsync();
        return View(empleado);
    }

    // ===================== B = BAJA =====================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Baja(int id)
    {
        try
        {
            await empleados.DarDeBajaAsync(id);
            TempData["Exito"] = "El empleado se dio de baja correctamente.";
        }
        catch (ReglaNegocioException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivar(int id)
    {
        try
        {
            await empleados.ReactivarAsync(id);
            TempData["Exito"] = "El empleado se reactivó correctamente.";
        }
        catch (ReglaNegocioException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Detalle), new { id });
    }

    // ---------------------------------------------------------------------

    ///catálogos para las listas desplegables del formulario. </summary>
    private async Task CargarCatalogosAsync()
    {
        ViewBag.Departamentos = await catalogos.ListarDepartamentosAsync();
        ViewBag.Puestos = await catalogos.ListarPuestosAsync();
    }
}
