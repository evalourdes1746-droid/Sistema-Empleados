# Sistema ABC de Empleados

Aplicación web para **Altas, Bajas y Cambios** de empleados, con dos reportes.

**Tecnologías:** SQL Server · C# (.NET 10, ASP.NET Core MVC) · ADO.NET · HTML, Bootstrap 5 y JavaScript

## Funcionalidades

- **Alta** de empleados con validaciones en el navegador, en C# y en la base de datos.
- **Cambios** de los datos de un empleado.
- **Baja lógica**: el registro no se borra, se marca como inactivo y se guarda la fecha de baja. Se puede **reactivar**.
- Búsqueda por nombre, apellido, correo o número de empleado.
- Número de empleado automático (`EMP-00001`).
- **Reporte 1 · Detalle de empleados:** une Empleados, Departamentos y Puestos (`INNER JOIN`). Se filtra por departamento, puesto, estatus y rango de fecha de ingreso.
- **Reporte 2 · Resumen por departamento:** activos, bajas, nómina y salario promedio (`LEFT JOIN` + `GROUP BY`).
- Exportación del reporte a Excel (CSV) e impresión / PDF.

## Estructura

```
Database/
  01_CrearBaseDatos.sql       Base de datos, tablas, llaves foráneas, restricciones e índices
  02_StoredProcedures.sql     Procedimientos de ABC, catálogos y reportes
  03_DatosPrueba.sql          Datos de ejemplo
SistemaEmpleados.Web/
  Controllers/                EmpleadosController (ABC) y ReportesController
  Data/                       Acceso a datos con ADO.NET + stored procedures (patrón repositorio)
  Models/                     Empleado, catálogos y modelos de reportes
  Views/                      Pantallas (Razor + Bootstrap)
.devcontainer/                Entorno listo para GitHub Codespaces (.NET + SQL Server)
```

## Arquitectura

```
Navegador  →  Controller (C#)  →  Repository (ADO.NET)  →  Stored Procedure  →  Tablas
```

- La lógica de datos y las reglas de negocio viven en **stored procedures**. Por ejemplo, el correo no se puede repetir.
- Los errores de negocio se lanzan con `THROW 5000x` y se muestran al usuario tal cual.
- Todas las consultas usan **parámetros**, lo que protege contra SQL Injection.
- Los repositorios se registran con **inyección de dependencias** (`Program.cs`).

## Cómo ejecutarlo

### Opción A: GitHub Codespaces (sin instalar nada)

1. Botón **Code → Codespaces → Create codespace on main**.
2. En la extensión **SQL Server**, conectarse a `localhost,1433` con usuario `sa` y contraseña `Empleados#2026Dev`, marcando *Trust server certificate*.
3. Ejecutar en orden los scripts de `Database/` (01, 02, 03).
4. En la terminal:
   ```bash
   cd SistemaEmpleados.Web
   dotnet run
   ```
5. Abrir el puerto que ofrece Codespaces (**Open in Browser**).

### Opción B: Local con Windows

1. Requisitos: .NET 10 SDK y SQL Server (Express o LocalDB).
2. Ejecutar los scripts de `Database/` en orden.
3. Ajustar la cadena de conexión en `SistemaEmpleados.Web/appsettings.json`. Ejemplo con LocalDB:
   ```
   Server=(localdb)\\MSSQLLocalDB;Database=EmpleadosDB;Trusted_Connection=True;TrustServerCertificate=True;
   ```
4. `cd SistemaEmpleados.Web` y luego `dotnet run`.

> La contraseña incluida es solo para el entorno de desarrollo. En producción la cadena de conexión iría en variables de entorno o en un almacén de secretos.
