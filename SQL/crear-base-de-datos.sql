/* =====================================================================
   AD02 - CRUD de mantenimientos de vehículos
   Script: creación de base de datos, tablas, relaciones y datos iniciales
   Se puede ejecutar varias veces sin duplicar datos.
   ===================================================================== */

-- 1. Base de datos --------------------------------------------------------
IF DB_ID(N'MantenimientoAutomotrizDB') IS NULL
    CREATE DATABASE MantenimientoAutomotrizDB;
GO

USE MantenimientoAutomotrizDB;
GO

-- 2. Tablas ---------------------------------------------------------------

-- Vehículos: la placa es única.
IF OBJECT_ID(N'dbo.Vehiculos', N'U') IS NULL
CREATE TABLE dbo.Vehiculos
(
    Id          INT IDENTITY(1,1) NOT NULL,
    Placa       NVARCHAR(8)  NOT NULL,
    Marca       NVARCHAR(50) NOT NULL,
    Modelo      NVARCHAR(50) NOT NULL,
    Anio        INT          NOT NULL,
    Kilometraje INT          NOT NULL,
    CONSTRAINT PK_Vehiculos PRIMARY KEY (Id),
    CONSTRAINT UQ_Vehiculos_Placa UNIQUE (Placa),
    CONSTRAINT CK_Vehiculos_Anio CHECK (Anio BETWEEN 1980 AND 2100),
    CONSTRAINT CK_Vehiculos_Km CHECK (Kilometraje >= 0)
);
GO

-- Catálogo de tipos de mantenimiento.
IF OBJECT_ID(N'dbo.TiposMantenimiento', N'U') IS NULL
CREATE TABLE dbo.TiposMantenimiento
(
    Id          INT IDENTITY(1,1) NOT NULL,
    Nombre      NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NULL,
    CONSTRAINT PK_TiposMantenimiento PRIMARY KEY (Id),
    CONSTRAINT UQ_TiposMantenimiento_Nombre UNIQUE (Nombre)
);
GO

-- Mantenimientos: relación 1:N con Vehiculos y con TiposMantenimiento.
IF OBJECT_ID(N'dbo.Mantenimientos', N'U') IS NULL
CREATE TABLE dbo.Mantenimientos
(
    Id                  INT IDENTITY(1,1) NOT NULL,
    IdVehiculo          INT           NOT NULL,
    IdTipoMantenimiento INT           NOT NULL,
    Fecha               DATE          NOT NULL,
    Hora                TIME(0)       NOT NULL,
    Kilometraje         INT           NOT NULL,
    Estado              NVARCHAR(20)  NOT NULL CONSTRAINT DF_Mantenimientos_Estado DEFAULT N'Pendiente',
    Observaciones       NVARCHAR(300) NULL,
    CONSTRAINT PK_Mantenimientos PRIMARY KEY (Id),
    CONSTRAINT FK_Mantenimientos_Vehiculos FOREIGN KEY (IdVehiculo)
        REFERENCES dbo.Vehiculos (Id),
    CONSTRAINT FK_Mantenimientos_Tipos FOREIGN KEY (IdTipoMantenimiento)
        REFERENCES dbo.TiposMantenimiento (Id),
    CONSTRAINT CK_Mantenimientos_Km CHECK (Kilometraje >= 0),
    CONSTRAINT CK_Mantenimientos_Estado CHECK
        (Estado IN (N'Pendiente', N'En revisión', N'En proceso', N'Finalizado', N'Cancelado'))
);
GO

-- Índices en las claves foráneas (mejoran las consultas del listado).
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Mantenimientos_IdVehiculo')
    CREATE INDEX IX_Mantenimientos_IdVehiculo ON dbo.Mantenimientos (IdVehiculo);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Mantenimientos_IdTipo')
    CREATE INDEX IX_Mantenimientos_IdTipo ON dbo.Mantenimientos (IdTipoMantenimiento);
GO

-- 3. Datos iniciales ------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento)
INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion) VALUES
 (N'Cambio de aceite y filtros', N'Aceite del grado adecuado y reemplazo de filtros de aceite y aire.'),
 (N'Revisión de frenos',         N'Inspección de pastillas, discos y líquido de frenos.'),
 (N'Alineación y balanceo',      N'Mejora la estabilidad y prolonga la vida útil de las llantas.'),
 (N'Diagnóstico con escáner',    N'Lectura de códigos de falla electrónicos.'),
 (N'Suspensión y dirección',     N'Revisión de amortiguadores, rótulas y terminales.'),
 (N'Aire acondicionado',         N'Revisión del sistema, recarga de gas y limpieza de filtros de cabina.');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos)
INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES
 (N'ABC-1234', N'Chevrolet', N'Aveo',    2018, 45000),
 (N'PBA-2345', N'Kia',       N'Rio',     2020, 32000),
 (N'GSD-4521', N'Toyota',    N'Hilux',   2019, 78000),
 (N'IMB-789',  N'Mazda',     N'3',       2021, 21000),
 (N'TBC-3310', N'Hyundai',   N'Tucson',  2017, 91000),
 (N'PCE-6027', N'Nissan',    N'Sentra',  2022, 12000);
GO

-- 4. Comprobación ---------------------------------------------------------
SELECT
    (SELECT COUNT(*) FROM dbo.Vehiculos)          AS Vehiculos,
    (SELECT COUNT(*) FROM dbo.TiposMantenimiento) AS TiposMantenimiento,
    (SELECT COUNT(*) FROM dbo.Mantenimientos)     AS Mantenimientos;
GO