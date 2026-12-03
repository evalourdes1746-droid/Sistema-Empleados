using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace SistemaEmpleados.Web.Data;


public static class AdoNetExtensions
{
  
    private const int PrimerErrorDeUsuario = 50000;

    public static DbCommand CrearProcedimiento(this DbConnection conexion, string nombre)
    {
        var cmd = conexion.CreateCommand();
        cmd.CommandText = nombre;
        cmd.CommandType = CommandType.StoredProcedure;
        return cmd;
    }


    public static void AgregarParametro(this DbCommand cmd, string nombre, object? valor)
    {
        var parametro = cmd.CreateParameter();
        parametro.ParameterName = nombre;
        parametro.Value = valor ?? DBNull.Value;
        cmd.Parameters.Add(parametro);
    }

    public static async Task EjecutarAsync(this DbCommand cmd)
    {
        try
        {
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number >= PrimerErrorDeUsuario)
        {
            throw new ReglaNegocioException(ex.Message, ex);
        }
    }

   
    public static async Task<object?> EjecutarEscalarAsync(this DbCommand cmd)
    {
        try
        {
            return await cmd.ExecuteScalarAsync();
        }
        catch (SqlException ex) when (ex.Number >= PrimerErrorDeUsuario)
        {
            throw new ReglaNegocioException(ex.Message, ex);
        }
    }

    // ----- Lectura de columnas por nombre -----

    public static string Texto(this DbDataReader dr, string columna) =>
        dr.GetString(dr.GetOrdinal(columna));

    public static string? TextoNulo(this DbDataReader dr, string columna)
    {
        int i = dr.GetOrdinal(columna);
        return dr.IsDBNull(i) ? null : dr.GetString(i);
    }

    public static int Entero(this DbDataReader dr, string columna) =>
        Convert.ToInt32(dr.GetValue(dr.GetOrdinal(columna)));

    public static decimal Decimal(this DbDataReader dr, string columna) =>
        Convert.ToDecimal(dr.GetValue(dr.GetOrdinal(columna)));

    public static bool Booleano(this DbDataReader dr, string columna) =>
        dr.GetBoolean(dr.GetOrdinal(columna));

    public static DateTime Fecha(this DbDataReader dr, string columna) =>
        dr.GetDateTime(dr.GetOrdinal(columna));

    public static DateTime? FechaNula(this DbDataReader dr, string columna)
    {
        int i = dr.GetOrdinal(columna);
        return dr.IsDBNull(i) ? null : dr.GetDateTime(i);
    }

    public static bool TieneColumna(this DbDataReader dr, string columna)
    {
        for (int i = 0; i < dr.FieldCount; i++)
        {
            if (string.Equals(dr.GetName(i), columna, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }
}
