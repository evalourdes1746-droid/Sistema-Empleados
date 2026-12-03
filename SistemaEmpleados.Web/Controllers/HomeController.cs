using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SistemaEmpleados.Web.Models;

namespace SistemaEmpleados.Web.Controllers;

public class HomeController : Controller
{
  
    public IActionResult Index() => RedirectToAction("Index", "Empleados");

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
