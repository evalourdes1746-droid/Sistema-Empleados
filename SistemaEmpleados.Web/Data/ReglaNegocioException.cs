namespace SistemaEmpleados.Web.Data;

public class ReglaNegocioException(string mensaje, Exception? interna = null)
    : Exception(mensaje, interna);
