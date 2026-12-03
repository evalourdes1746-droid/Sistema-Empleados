using System.Data.Common;
using SistemaEmpleados.Web.Models;

namespace SistemaEmpleados.Web.Data;

public interface IEmpleadoRepository
{
    Task<List<Empleado>> ListarAsync(bool soloActivos, string? busqueda);
    Task<Empleado?> ObtenerPorIdAsync(int idEmpleado);
    Task<int> InsertarAsync(Empleado empleado);
    Task ActualizarAsync(Empleado empleado);
    Task DarDeBajaAsync(int idEmpleado);
    Task ReactivarAsync(int idEmpleado);
}


public class EmpleadoRepository(ConexionBD db) : IEmpleadoRepository
{
    public async Task<List<Empleado>> ListarAsync(bool soloActivos, string? busqueda)
    {
        await using var cn = db.Crear();
        await using var cmd = cn.CrearProcedimiento("dbo.sp_Empleados_Listar");
        cmd.AgregarParametro("@SoloActivos", soloActivos);
        cmd.AgregarParametro("@Busqueda", string.IsNullOrWhiteSpace(busqueda) ? null : busqueda.Trim());
        await cn.OpenAsync();

        var lista = new List<Empleado>();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync())
            lista.Add(Mapear(dr));
        return lista;
    }

    public async Task<Empleado?> ObtenerPorIdAsync(int idEmpleado)
    {
        await using var cn = db.Crear();
        await using var cmd = cn.CrearProcedimiento("dbo.sp_Empleados_ObtenerPorId");
        cmd.AgregarParametro("@IdEmpleado", idEmpleado);
        await cn.OpenAsync();

        await using var dr = await cmd.ExecuteReaderAsync();
        return await dr.ReadAsync() ? Mapear(dr) : null;
    }

    // A = Alta
    public async Task<int> InsertarAsync(Empleado empleado)
    {
        await using var cn = db.Crear();
        await using var cmd = cn.CrearProcedimiento("dbo.sp_Empleados_Insertar");
        AgregarParametrosDeCaptura(cmd, empleado);
        await cn.OpenAsync();

        var idNuevo = await cmd.EjecutarEscalarAsync();
        return Convert.ToInt32(idNuevo);
    }

    // C = Cambio
    public async Task ActualizarAsync(Empleado empleado)
    {
        await using var cn = db.Crear();
        await using var cmd = cn.CrearProcedimiento("dbo.sp_Empleados_Actualizar");
        cmd.AgregarParametro("@IdEmpleado", empleado.IdEmpleado);
        AgregarParametrosDeCaptura(cmd, empleado);
        await cn.OpenAsync();

        await cmd.EjecutarAsync();
    }

    // B = Baja (lógica)
    public async Task DarDeBajaAsync(int idEmpleado)
    {
        await using var cn = db.Crear();
        await using var cmd = cn.CrearProcedimiento("dbo.sp_Empleados_Baja");
        cmd.AgregarParametro("@IdEmpleado", idEmpleado);
        await cn.OpenAsync();

        await cmd.EjecutarAsync();
    }

    public async Task ReactivarAsync(int idEmpleado)
    {
        await using var cn = db.Crear();
        await using var cmd = cn.CrearProcedimiento("dbo.sp_Empleados_Reactivar");
        cmd.AgregarParametro("@IdEmpleado", idEmpleado);
        await cn.OpenAsync();

        await cmd.EjecutarAsync();
    }

    // ---------------------------------------------------------------------

    /// <summary>Parámetros que se capturan en el formulario (iguales en alta y cambio).</summary>
    private static void AgregarParametrosDeCaptura(DbCommand cmd, Empleado e)
    {
        cmd.AgregarParametro("@Nombre", e.Nombre.Trim());
        cmd.AgregarParametro("@ApellidoPaterno", e.ApellidoPaterno.Trim());
        cmd.AgregarParametro("@ApellidoMaterno", e.ApellidoMaterno?.Trim());
        cmd.AgregarParametro("@Correo", e.Correo.Trim().ToLowerInvariant());
        cmd.AgregarParametro("@Telefono", e.Telefono?.Trim());
        cmd.AgregarParametro("@FechaIngreso", e.FechaIngreso?.Date);
        cmd.AgregarParametro("@Salario", e.Salario);
        cmd.AgregarParametro("@IdDepartamento", e.IdDepartamento);
        cmd.AgregarParametro("@IdPuesto", e.IdPuesto);
    }

    /// <summary>Convierte una fila del resultado en un objeto Empleado.</summary>
    private static Empleado Mapear(DbDataReader dr)
    {
        var empleado = new Empleado
        {
            IdEmpleado = dr.Entero("IdEmpleado"),
            NumeroEmpleado = dr.Texto("NumeroEmpleado"),
            Nombre = dr.Texto("Nombre"),
            ApellidoPaterno = dr.Texto("ApellidoPaterno"),
            ApellidoMaterno = dr.TextoNulo("ApellidoMaterno"),
            Correo = dr.Texto("Correo"),
            Telefono = dr.TextoNulo("Telefono"),
            FechaIngreso = dr.Fecha("FechaIngreso"),
            Salario = dr.Decimal("Salario"),
            IdDepartamento = dr.Entero("IdDepartamento"),
            Departamento = dr.Texto("Departamento"),
            IdPuesto = dr.Entero("IdPuesto"),
            Puesto = dr.Texto("Puesto"),
            Activo = dr.Booleano("Activo")
        };

        // Los datos de auditoría solo vienen en la consulta de un empleado
        if (dr.TieneColumna("FechaRegistro"))
        {
            empleado.FechaRegistro = dr.FechaNula("FechaRegistro");
            empleado.FechaModificacion = dr.FechaNula("FechaModificacion");
            empleado.FechaBaja = dr.FechaNula("FechaBaja");
        }

        return empleado;
    }
}
