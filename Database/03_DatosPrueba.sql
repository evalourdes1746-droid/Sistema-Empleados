/* ==========================================================================
   Proyecto : Sistema ABC de Empleados
   Script   : 03 - Datos de prueba
   Nota     : Ejecutar justo después del script 01 (tablas vacías).
              Todos los nombres y correos son ficticios.
   ========================================================================== */

USE EmpleadosDB;
GO

/* ---------------- Departamentos (Id 1 al 5) ---------------- */
INSERT INTO dbo.Departamentos (Nombre) VALUES
    (N'Recursos Humanos'),   -- 1
    (N'Sistemas'),           -- 2
    (N'Contabilidad'),       -- 3
    (N'Operaciones'),        -- 4
    (N'Ventas');             -- 5
GO

/* ---------------- Puestos (Id 1 al 6) ---------------- */
INSERT INTO dbo.Puestos (Nombre, SalarioBase) VALUES
    (N'Gerente',                 45000.00),  -- 1
    (N'Programador Analista',    25000.00),  -- 2
    (N'Analista',                22000.00),  -- 3
    (N'Supervisor',              20000.00),  -- 4
    (N'Auxiliar Administrativo', 12000.00),  -- 5
    (N'Operador',                11000.00);  -- 6
GO

/* ---------------- Empleados ---------------- */
INSERT INTO dbo.Empleados
    (Nombre, ApellidoPaterno, ApellidoMaterno, Correo, Telefono,
     FechaIngreso, Salario, IdDepartamento, IdPuesto)
VALUES
    (N'Laura',     N'Gómez',     N'Ríos',      N'laura.gomez@empresa.com',     '6671000001', '2018-03-15', 46000.00, 1, 1),
    (N'Carlos',    N'Ramírez',   N'López',     N'carlos.ramirez@empresa.com',  '6671000002', '2021-07-01', 12500.00, 1, 5),
    (N'Ana',       N'Torres',    N'Medina',    N'ana.torres@empresa.com',      '6671000003', '2017-01-09', 48000.00, 2, 1),
    (N'Jorge',     N'Hernández', N'Castro',    N'jorge.hernandez@empresa.com', '6671000004', '2022-02-14', 26000.00, 2, 2),
    (N'Mariana',   N'Félix',     NULL,         N'mariana.felix@empresa.com',   '6671000005', '2023-09-04', 24500.00, 2, 2),
    (N'Ricardo',   N'Soto',      N'Valdez',    N'ricardo.soto@empresa.com',    NULL,         '2020-05-18', 22000.00, 3, 3),
    (N'Daniela',   N'Ruiz',      N'Ochoa',     N'daniela.ruiz@empresa.com',    '6671000007', '2024-01-08', 12000.00, 3, 5),
    (N'Miguel',    N'Castro',    N'Inzunza',   N'miguel.castro@empresa.com',   '6671000008', '2019-11-11', 21000.00, 4, 4),
    (N'José',      N'Leyva',     N'Armenta',   N'jose.leyva@empresa.com',      '6671000009', '2021-03-22', 11500.00, 4, 6),
    (N'Fernando',  N'Quintero',  N'Beltrán',   N'fernando.quintero@empresa.com','6671000010','2022-08-29', 11000.00, 4, 6),
    (N'Sofía',     N'Valenzuela',N'García',    N'sofia.valenzuela@empresa.com','6671000011', '2020-10-05', 23000.00, 5, 3),
    (N'Luis',      N'Aguilar',   N'Peña',      N'luis.aguilar@empresa.com',    '6671000012', '2023-04-17', 20000.00, 5, 4);
GO

/* Dos empleados dados de baja, para que el reporte muestre ambos estatus */
UPDATE dbo.Empleados
SET Activo = 0, FechaBaja = '2025-06-30'
WHERE Correo IN (N'carlos.ramirez@empresa.com', N'fernando.quintero@empresa.com');
GO

PRINT 'Datos de prueba insertados correctamente.';
GO
