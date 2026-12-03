using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace SistemaEmpleados.Web.Data;


public class ConexionBD(IConfiguration configuracion)
{
    private readonly string _cadena = configuracion.GetConnectionString("EmpleadosDB")
        ?? throw new InvalidOperationException(
            "Falta la cadena de conexión 'EmpleadosDB' en appsettings.json.");

    public DbConnection Crear() => new SqlConnection(_cadena);
}
