using SistemaEmpleados.Web.Models;

namespace SistemaEmpleados.Web.Data;

public interface ICatalogoRepository
{
    Task<List<Departamento>> ListarDepartamentosAsync();
    Task<List<Puesto>> ListarPuestosAsync();
}

public class CatalogoRepository(ConexionBD db) : ICatalogoRepository
{
    public async Task<List<Departamento>> ListarDepartamentosAsync()
    {
        await using var cn = db.Crear();
        await using var cmd = cn.CrearProcedimiento("dbo.sp_Departamentos_Listar");
        await cn.OpenAsync();

        var lista = new List<Departamento>();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync())
        {
            lista.Add(new Departamento
            {
                IdDepartamento = dr.Entero("IdDepartamento"),
                Nombre = dr.Texto("Nombre")
            });
        }
        return lista;
    }

    public async Task<List<Puesto>> ListarPuestosAsync()
    {
        await using var cn = db.Crear();
        await using var cmd = cn.CrearProcedimiento("dbo.sp_Puestos_Listar");
        await cn.OpenAsync();

        var lista = new List<Puesto>();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync())
        {
            lista.Add(new Puesto
            {
                IdPuesto = dr.Entero("IdPuesto"),
                Nombre = dr.Texto("Nombre"),
                SalarioBase = dr.Decimal("SalarioBase")
            });
        }
        return lista;
    }
}
