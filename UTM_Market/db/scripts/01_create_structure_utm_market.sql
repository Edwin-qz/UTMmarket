/*
 * Script: 01_create_structure_utm_market.sql
 * Desc: DDL para las tablas Producto, Venta y Detalle de Venta de UTM Market.
 * Arquitecto: Senior Database Architect (Gemini CLI)
 * DB Engine: Microsoft SQL Server 2022 Express
 * Database: desarrollador_utm_ascp
 */

SET NOCOUNT ON;
SET XACT_ABORT ON;

USE developer_utm_EEQZ;
GO

-- 1. Tabla: Producto
-- Almacena la información de los productos disponibles en el sistema.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre] NVARCHAR(100) NOT NULL,
        [SKU] VARCHAR(20) NOT NULL,
        [Marca] NVARCHAR(50) NULL,
        [Precio] DECIMAL(19,4) NOT NULL,
        [Stock] INT NOT NULL,
        
        -- Primary Key
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID] ASC),
        
        -- Unique SKU
        CONSTRAINT [UQ_Producto_SKU] UNIQUE ([SKU]),
        
        -- Constraints: No negativos
        CONSTRAINT [CK_Producto_Precio] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock] CHECK ([Stock] >= 0)
    );
    PRINT 'Tabla [Producto] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Producto] ya existe.';
END
GO

-- 2. Tabla: Venta
-- Registra las transacciones de venta generales.
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta] (
        [VentaID] INT IDENTITY(1,1) NOT NULL,
        [Folio] VARCHAR(20) NOT NULL,
        [FechaVenta] DATETIME NOT NULL DEFAULT (GETDATE()),
        [TotalArticulos] INT NOT NULL,
        [TotalVenta] DECIMAL(19,4) NOT NULL,
        [Estatus] TINYINT NOT NULL, -- 1: Pendiente, 2: Completada, 3: Cancelada
        
        -- Primary Key
        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID] ASC),
        
        -- Unique Folio
        CONSTRAINT [UQ_Venta_Folio] UNIQUE ([Folio]),
        
        -- Constraints
        CONSTRAINT [CK_Venta_Estatus] CHECK ([Estatus] IN (1, 2, 3)),
        CONSTRAINT [CK_Venta_TotalVenta] CHECK ([TotalVenta] >= 0),
        CONSTRAINT [CK_Venta_TotalArticulos] CHECK ([TotalArticulos] >= 0)
    );
    PRINT 'Tabla [Venta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Venta] ya existe.';
END
GO

-- 3. Tabla: DetalleVenta
-- Relaciona productos con ventas (Relación N:N implementada con tabla intermedia).
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetalleVenta] (
        [DetalleID] INT IDENTITY(1,1) NOT NULL,
        [VentaID] INT NOT NULL,
        [ProductoID] INT NOT NULL,
        [PrecioUnitario] DECIMAL(19,4) NOT NULL,
        [Cantidad] INT NOT NULL,
        [TotalDetalle] DECIMAL(19,4) NOT NULL,
        
        -- Primary Key
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID] ASC),
        
        -- Foreign Keys
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY ([VentaID]) REFERENCES [dbo].[Venta] ([VentaID]),
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY ([ProductoID]) REFERENCES [dbo].[Producto] ([ProductoID]),
        
        -- Constraints
        CONSTRAINT [CK_DetalleVenta_PrecioUnitario] CHECK ([PrecioUnitario] >= 0),
        CONSTRAINT [CK_DetalleVenta_Cantidad] CHECK ([Cantidad] > 0),
        CONSTRAINT [CK_DetalleVenta_TotalDetalle] CHECK ([TotalDetalle] >= 0)
    );
    PRINT 'Tabla [DetalleVenta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [DetalleVenta] ya existe.';
END
GO
