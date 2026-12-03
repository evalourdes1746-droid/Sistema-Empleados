IF DB_ID('EmpleadosDB') IS NULL
    CREATE DATABASE EmpleadosDB
GO

USE EmpleadosDB
GO

/* --------------------------------------------------------------------------
   Borrar tablas si ya existen
   -------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Empleados', 'U')     IS NOT NULL DROP TABLE dbo.Empleados
IF OBJECT_ID('dbo.Puestos', 'U')       IS NOT NULL DROP TABLE dbo.Puestos
IF OBJECT_ID('dbo.Departamentos', 'U') IS NOT NULL DROP TABLE dbo.Departamentos
GO

/* --------------------------------------------------------------------------
   Tabla Departamentos
   -------------------------------------------------------------------------- */
CREATE TABLE dbo.Departamentos
(
    IdDepartamento  INT            IDENTITY(1,1) NOT NULL,
    Nombre          NVARCHAR(100)  NOT NULL,
    Activo          BIT            NOT NULL CONSTRAINT DF_Departamentos_Activo DEFAULT (1),

    CONSTRAINT PK_Departamentos        PRIMARY KEY (IdDepartamento),
    CONSTRAINT UQ_Departamentos_Nombre UNIQUE (Nombre)
)
GO

/* --------------------------------------------------------------------------
  Tabla Puestos
   -------------------------------------------------------------------------- */
CREATE TABLE dbo.Puestos
(
    IdPuesto        INT            IDENTITY(1,1) NOT NULL,
    Nombre          NVARCHAR(100)  NOT NULL,
    SalarioBase     DECIMAL(10,2)  NOT NULL,
    Activo          BIT            NOT NULL CONSTRAINT DF_Puestos_Activo DEFAULT (1),

    CONSTRAINT PK_Puestos             PRIMARY KEY (IdPuesto),
    CONSTRAINT UQ_Puestos_Nombre      UNIQUE (Nombre),
    CONSTRAINT CK_Puestos_SalarioBase CHECK (SalarioBase > 0)
)
GO

/* --------------------------------------------------------------------------
   Tabla principal Empleados
   -------------------------------------------------------------------------- */
CREATE TABLE dbo.Empleados
(
    IdEmpleado          INT            IDENTITY(1,1) NOT NULL,
    NumeroEmpleado      AS ('EMP-' + RIGHT('00000' + CAST(IdEmpleado AS VARCHAR(5)), 5)) PERSISTED,
    Nombre              NVARCHAR(60)   NOT NULL,
    ApellidoPaterno     NVARCHAR(60)   NOT NULL,
    ApellidoMaterno     NVARCHAR(60)   NULL,
    Correo              NVARCHAR(120)  NOT NULL,
    Telefono            VARCHAR(15)    NULL,
    FechaIngreso        DATE           NOT NULL,
    Salario             DECIMAL(10,2)  NOT NULL,
    IdDepartamento      INT            NOT NULL,
    IdPuesto            INT            NOT NULL,
    Activo              BIT            NOT NULL CONSTRAINT DF_Empleados_Activo DEFAULT (1),
    FechaRegistro       DATETIME2(0)   NOT NULL CONSTRAINT DF_Empleados_FechaRegistro DEFAULT (SYSDATETIME()),
    FechaModificacion   DATETIME2(0)   NULL,
    FechaBaja           DATETIME2(0)   NULL,

    CONSTRAINT PK_Empleados               PRIMARY KEY (IdEmpleado),
    CONSTRAINT UQ_Empleados_Correo        UNIQUE (Correo),
    CONSTRAINT CK_Empleados_Salario       CHECK (Salario > 0),
    CONSTRAINT FK_Empleados_Departamentos FOREIGN KEY (IdDepartamento)
        REFERENCES dbo.Departamentos (IdDepartamento),
    CONSTRAINT FK_Empleados_Puestos       FOREIGN KEY (IdPuesto)
        REFERENCES dbo.Puestos (IdPuesto)
)
Go


CREATE INDEX IX_Empleados_IdDepartamento ON dbo.Empleados (IdDepartamento)
CREATE INDEX IX_Empleados_IdPuesto       ON dbo.Empleados (IdPuesto)
CREATE INDEX IX_Empleados_Activo         ON dbo.Empleados (Activo)
GO

PRINT 'Base de datos EmpleadosDB y tablas creadas correctamente.'
GO
