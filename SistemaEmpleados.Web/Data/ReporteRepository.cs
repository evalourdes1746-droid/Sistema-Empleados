using SistemaEmpleados.Web.Models;

namespace SistemaEmpleados.Web.Data;

public interface IReporteRepository
{
    Task<List<ReporteDetalleItem>> DetalleAsync(ReporteFiltro filtro);
    Task<List<ReporteResumenItem>> ResumenPorDepartamentoAsync();
}

public class ReporteRepository(ConexionBD db) : IReporteRepository
{
    /// <summary>Reporte 1: detalle de empleados</summary>
    public async Task<List<ReporteDetalleItem>> DetalleAsync(ReporteFiltro filtro)
    {
        await using var cn = db.Crear();
        await using var cmd = cn.CrearProcedimiento("dbo.sp_Reporte_EmpleadosDetalle");
        cmd.AgregarParametro("@IdDepartamento", filtro.IdDepartamento);
        cmd.AgregarParametro("@IdPuesto", filtro.IdPuesto);
        cmd.AgregarParametro("@Activo", filtro.Activo);
        cmd.AgregarParametro("@FechaDesde", filtro.FechaDesde?.Date);
        cmd.AgregarParametro("@FechaHasta", filtro.FechaHasta?.Date);
        await cn.OpenAsync();

        var lista = new List<ReporteDetalleItem>();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync())
        {
            lista.Add(new ReporteDetalleItem
            {
                NumeroEmpleado = dr.Texto("NumeroEmpleado"),
                NombreCompleto = dr.Texto("NombreCompleto"),
                Departamento = dr.Texto("Departamento"),
                Puesto = dr.Texto("Puesto"),
                Correo = dr.Texto("Correo"),
                FechaIngreso = dr.Fecha("FechaIngreso"),
                AntiguedadAnios = dr.Entero("AntiguedadAnios"),
                Salario = dr.Decimal("Salario"),
                Estatus = dr.Texto("Estatus"),
                FechaBaja = dr.FechaNula("FechaBaja")
            });
        }
        return lista;
    }

    /// <summary>Reporte 2: resumen agrupado por departamento.</summary>
    public async Task<List<ReporteResumenItem>> ResumenPorDepartamentoAsync()
    {
        await using var cn = db.Crear();
        await using var cmd = cn.CrearProcedimiento("dbo.sp_Reporte_ResumenPorDepartamento");
        await cn.OpenAsync();

        var lista = new List<ReporteResumenItem>();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync())
        {
            lista.Add(new ReporteResumenItem
            {
                IdDepartamento = dr.Entero("IdDepartamento"),
                Departamento = dr.Texto("Departamento"),
                EmpleadosActivos = dr.Entero("EmpleadosActivos"),
                EmpleadosBaja = dr.Entero("EmpleadosBaja"),
                NominaMensual = dr.Decimal("NominaMensual"),
                SalarioPromedio = dr.Decimal("SalarioPromedio")
            });
        }
        return lista;
    }
}
