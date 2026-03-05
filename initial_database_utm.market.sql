USE [developer_utm_ascp];
GO

-- Tabla: productos
CREATE TABLE [productos] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [Nombre] NVARCHAR(150) NOT NULL,
    [Marca] NVARCHAR(100),
    [SKU] NVARCHAR(50) UNIQUE NOT NULL,
    [Precio] DECIMAL(18, 2) NOT NULL,
    [Stock] INT NOT NULL DEFAULT 0
);
GO

-- Tabla: ventas
CREATE TABLE [ventas] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [Folio] NVARCHAR(50) UNIQUE NOT NULL,
    [Fecha de venta] DATETIME2 NOT NULL DEFAULT GETDATE(),
    [Método de pago] NVARCHAR(50),
    [Total de productos vendidos] INT NOT NULL DEFAULT 0,
    [Total de la venta] DECIMAL(18, 2) NOT NULL DEFAULT 0
);
GO

-- Tabla: detalles de ventas
CREATE TABLE [detalles de ventas] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [VentaId] INT NOT NULL,
    [ProductoId] INT NOT NULL,
    -- 'Producto' como columna descriptiva solicitada, aunque la relación es por ID
    [Producto] NVARCHAR(150), 
    [Precio unitario] DECIMAL(18, 2) NOT NULL,
    [Cantidad de Productos] INT NOT NULL,
    [Total del detalle] DECIMAL(18, 2) NOT NULL,
    
    CONSTRAINT [FK_Detalles_Ventas] FOREIGN KEY ([VentaId]) 
        REFERENCES [ventas]([Id]),
    CONSTRAINT [FK_Detalles_Productos] FOREIGN KEY ([ProductoId]) 
        REFERENCES [productos]([Id])
);
GO