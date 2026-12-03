/* ==========================================================================
   Proyecto : Sistema ABC de Empleados
   Script   : 02 - Procedimientos almacenados (ABC, catálogos y reportes)
   Motor    : SQL Server 2016 SP1 o superior (usa CREATE OR ALTER)
   ========================================================================== */

USE EmpleadosDB;
GO

/* ==========================================================================
   CATÁLOGOS (para llenar las listas desplegables de la página web)
   ========================================================================== */

CREATE OR ALTER PROCEDURE dbo.sp_Departamentos_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdDepartamento, Nombre
    FROM dbo.Departamentos
    WHERE Activo = 1
    ORDER BY Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Puestos_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdPuesto, Nombre, SalarioBase
    FROM dbo.Puestos
    WHERE Activo = 1
    ORDER BY Nombre;
END
GO

/* ==========================================================================
   CONSULTAS DE EMPLEADOS
   ========================================================================== */

/* Lista de empleados para la pantalla principal, con búsqueda opcional */
CREATE OR ALTER PROCEDURE dbo.sp_Empleados_Listar
    @SoloActivos BIT           = 1,
    @Busqueda    NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  e.IdEmpleado,
            e.NumeroEmpleado,
            e.Nombre,
            e.ApellidoPaterno,
            e.ApellidoMaterno,
            RTRIM(CONCAT(e.Nombre, ' ', e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno, ''))) AS NombreCompleto,
            e.Correo,
            e.Telefono,
            e.FechaIngreso,
            e.Salario,
            e.IdDepartamento,
            d.Nombre AS Departamento,
            e.IdPuesto,
            p.Nombre AS Puesto,
            e.Activo
    FROM dbo.Empleados e
    INNER JOIN dbo.Departamentos d ON d.IdDepartamento = e.IdDepartamento
    INNER JOIN dbo.Puestos       p ON p.IdPuesto       = e.IdPuesto
    WHERE (@SoloActivos = 0 OR e.Activo = 1)
      AND (   @Busqueda IS NULL
           OR e.NumeroEmpleado  LIKE '%' + @Busqueda + '%'
           OR e.Nombre          LIKE '%' + @Busqueda + '%'
           OR e.ApellidoPaterno LIKE '%' + @Busqueda + '%'
           OR e.ApellidoMaterno LIKE '%' + @Busqueda + '%'
           OR e.Correo          LIKE '%' + @Busqueda + '%')
    ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombre;
END
GO

/* Un solo empleado (para cargar el formulario de edición) */
CREATE OR ALTER PROCEDURE dbo.sp_Empleados_ObtenerPorId
    @IdEmpleado INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  e.IdEmpleado,
            e.NumeroEmpleado,
            e.Nombre,
            e.ApellidoPaterno,
            e.ApellidoMaterno,
            e.Correo,
            e.Telefono,
            e.FechaIngreso,
            e.Salario,
            e.IdDepartamento,
            d.Nombre AS Departamento,
            e.IdPuesto,
            p.Nombre AS Puesto,
            e.Activo,
            e.FechaRegistro,
            e.FechaModificacion,
            e.FechaBaja
    FROM dbo.Empleados e
    INNER JOIN dbo.Departamentos d ON d.IdDepartamento = e.IdDepartamento
    INNER JOIN dbo.Puestos       p ON p.IdPuesto       = e.IdPuesto
    WHERE e.IdEmpleado = @IdEmpleado;
END
GO

/* ==========================================================================
   A = ALTA (insertar)
   ========================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_Empleados_Insertar
    @Nombre          NVARCHAR(60),
    @ApellidoPaterno NVARCHAR(60),
    @ApellidoMaterno NVARCHAR(60)  = NULL,
    @Correo          NVARCHAR(120),
    @Telefono        VARCHAR(15)   = NULL,
    @FechaIngreso    DATE,
    @Salario         DECIMAL(10,2),
    @IdDepartamento  INT,
    @IdPuesto        INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;   -- si algo falla, se revierte todo

    /* Validaciones de negocio con mensajes claros para el usuario */
    IF EXISTS (SELECT 1 FROM dbo.Empleados WHERE Correo = @Correo)
        THROW 50001, N'Ya existe un empleado registrado con ese correo.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Departamentos WHERE IdDepartamento = @IdDepartamento AND Activo = 1)
        THROW 50002, N'El departamento seleccionado no existe o está inactivo.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Puestos WHERE IdPuesto = @IdPuesto AND Activo = 1)
        THROW 50003, N'El puesto seleccionado no existe o está inactivo.', 1;

    IF @Salario <= 0
        THROW 50004, N'El salario debe ser mayor a cero.', 1;

    IF @FechaIngreso > CAST(GETDATE() AS DATE)
        THROW 50005, N'La fecha de ingreso no puede ser futura.', 1;

    INSERT INTO dbo.Empleados
        (Nombre, ApellidoPaterno, ApellidoMaterno, Correo, Telefono,
         FechaIngreso, Salario, IdDepartamento, IdPuesto)
    VALUES
        (@Nombre, @ApellidoPaterno, @ApellidoMaterno, @Correo, @Telefono,
         @FechaIngreso, @Salario, @IdDepartamento, @IdPuesto);

    /* Regresa el Id generado para que la aplicación lo pueda usar */
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdEmpleado;
END
GO

/* ==========================================================================
   C = CAMBIO (actualizar)
   ========================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_Empleados_Actualizar
    @IdEmpleado      INT,
    @Nombre          NVARCHAR(60),
    @ApellidoPaterno NVARCHAR(60),
    @ApellidoMaterno NVARCHAR(60)  = NULL,
    @Correo          NVARCHAR(120),
    @Telefono        VARCHAR(15)   = NULL,
    @FechaIngreso    DATE,
    @Salario         DECIMAL(10,2),
    @IdDepartamento  INT,
    @IdPuesto        INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Empleados WHERE IdEmpleado = @IdEmpleado)
        THROW 50010, N'El empleado no existe.', 1;

    /* El correo no se puede repetir con OTRO empleado */
    IF EXISTS (SELECT 1 FROM dbo.Empleados WHERE Correo = @Correo AND IdEmpleado <> @IdEmpleado)
        THROW 50001, N'Ya existe otro empleado registrado con ese correo.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Departamentos WHERE IdDepartamento = @IdDepartamento AND Activo = 1)
        THROW 50002, N'El departamento seleccionado no existe o está inactivo.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Puestos WHERE IdPuesto = @IdPuesto AND Activo = 1)
        THROW 50003, N'El puesto seleccionado no existe o está inactivo.', 1;

    IF @Salario <= 0
        THROW 50004, N'El salario debe ser mayor a cero.', 1;

    IF @FechaIngreso > CAST(GETDATE() AS DATE)
        THROW 50005, N'La fecha de ingreso no puede ser futura.', 1;

    UPDATE dbo.Empleados
    SET Nombre            = @Nombre,
        ApellidoPaterno   = @ApellidoPaterno,
        ApellidoMaterno   = @ApellidoMaterno,
        Correo            = @Correo,
        Telefono          = @Telefono,
        FechaIngreso      = @FechaIngreso,
        Salario           = @Salario,
        IdDepartamento    = @IdDepartamento,
        IdPuesto          = @IdPuesto,
        FechaModificacion = SYSDATETIME()
    WHERE IdEmpleado = @IdEmpleado;
END
GO

/* ==========================================================================
   B = BAJA (lógica: no se borra, se marca como inactivo)
   ========================================================================== */
CREATE OR ALTER PROCEDURE dbo.sp_Empleados_Baja
    @IdEmpleado INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Empleados WHERE IdEmpleado = @IdEmpleado)
        THROW 50010, N'El empleado no existe.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Empleados WHERE IdEmpleado = @IdEmpleado AND Activo = 0)
        THROW 50011, N'El empleado ya se encuentra dado de baja.', 1;

    UPDATE dbo.Empleados
    SET Activo    = 0,
        FechaBaja = SYSDATETIME()
    WHERE IdEmpleado = @IdEmpleado;
END
GO

/* Reactivar a un empleado dado de baja (posible gracias a la baja lógica) */
CREATE OR ALTER PROCEDURE dbo.sp_Empleados_Reactivar
    @IdEmpleado INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Empleados WHERE IdEmpleado = @IdEmpleado)
        THROW 50010, N'El empleado no existe.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Empleados WHERE IdEmpleado = @IdEmpleado AND Activo = 1)
        THROW 50012, N'El empleado ya se encuentra activo.', 1;

    UPDATE dbo.Empleados
    SET Activo            = 1,
        FechaBaja         = NULL,
        FechaModificacion = SYSDATETIME()
    WHERE IdEmpleado = @IdEmpleado;
END
GO

/* ==========================================================================
   REPORTES
   ========================================================================== */

/* Reporte 1: detalle de empleados (JOIN de 3 tablas) con filtros opcionales */
CREATE OR ALTER PROCEDURE dbo.sp_Reporte_EmpleadosDetalle
    @IdDepartamento INT  = NULL,
    @IdPuesto       INT  = NULL,
    @Activo         BIT  = NULL,   -- NULL = todos, 1 = activos, 0 = bajas
    @FechaDesde     DATE = NULL,   -- rango de fecha de ingreso
    @FechaHasta     DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  e.NumeroEmpleado,
            RTRIM(CONCAT(e.Nombre, ' ', e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno, ''))) AS NombreCompleto,
            d.Nombre AS Departamento,
            p.Nombre AS Puesto,
            e.Correo,
            e.FechaIngreso,
            DATEDIFF(DAY, e.FechaIngreso, CAST(GETDATE() AS DATE)) / 365 AS AntiguedadAnios,
            e.Salario,
            CASE WHEN e.Activo = 1 THEN 'Activo' ELSE 'Baja' END AS Estatus,
            e.FechaBaja
    FROM dbo.Empleados e
    INNER JOIN dbo.Departamentos d ON d.IdDepartamento = e.IdDepartamento
    INNER JOIN dbo.Puestos       p ON p.IdPuesto       = e.IdPuesto
    WHERE (@IdDepartamento IS NULL OR e.IdDepartamento = @IdDepartamento)
      AND (@IdPuesto       IS NULL OR e.IdPuesto       = @IdPuesto)
      AND (@Activo         IS NULL OR e.Activo         = @Activo)
      AND (@FechaDesde     IS NULL OR e.FechaIngreso  >= @FechaDesde)
      AND (@FechaHasta     IS NULL OR e.FechaIngreso  <= @FechaHasta)
    ORDER BY d.Nombre, e.ApellidoPaterno, e.Nombre;
END
GO

/* Reporte 2: resumen por departamento (agrupado).
   LEFT JOIN para que aparezcan también los departamentos sin empleados. */
CREATE OR ALTER PROCEDURE dbo.sp_Reporte_ResumenPorDepartamento
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  d.IdDepartamento,
            d.Nombre AS Departamento,
            SUM(CASE WHEN e.Activo = 1 THEN 1 ELSE 0 END)              AS EmpleadosActivos,
            SUM(CASE WHEN e.Activo = 0 THEN 1 ELSE 0 END)              AS EmpleadosBaja,
            ISNULL(SUM(CASE WHEN e.Activo = 1 THEN e.Salario END), 0)  AS NominaMensual,
            ISNULL(AVG(CASE WHEN e.Activo = 1 THEN e.Salario END), 0)  AS SalarioPromedio
    FROM dbo.Departamentos d
    LEFT JOIN dbo.Empleados e ON e.IdDepartamento = d.IdDepartamento
    WHERE d.Activo = 1
    GROUP BY d.IdDepartamento, d.Nombre
    ORDER BY d.Nombre;
END
GO

PRINT 'Procedimientos almacenados creados correctamente.';
GO
