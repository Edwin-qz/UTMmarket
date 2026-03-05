/*
================================================================================
Script: 04_seed_data_customer.sql
Description: Seed de datos aleatorios para la tabla Customer.
Database: developer_utm_MICP
Motor: Microsoft SQL Server 2022 Express
================================================================================
*/

USE developer_utm_EEQZ;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

PRINT 'Iniciando carga de datos iniciales para [Customer]...';

BEGIN TRANSACTION;
BEGIN TRY
    -- Tabla temporal para preparación de datos
    DECLARE @CustomerData TABLE (
        FullName NVARCHAR(150),
        Email NVARCHAR(150)
    );

    -- Inserción de 20 registros de ejemplo
    INSERT INTO @CustomerData (FullName, Email)
    VALUES 
    (N'Juan Pérez', N'juan.perez@example.com'),
    (N'María García', N'm.garcia@outlook.com'),
    (N'Carlos Rodríguez', N'carlos.rod@gmail.com'),
    (N'Ana Martínez', N'ana.mtz@univer.edu'),
    (N'Luis Hernández', N'lhernandez@proyect.org'),
    (N'Elena López', N'elena.lopez@empresa.mx'),
    (N'Diego González', N'dgonzalez@tech.com'),
    (N'Sofía Wilson', N'sofia.w@global.net'),
    (N'Miguel Ángel Ruiz', N'mruiz@servicios.com'),
    (N'Lucía Fernández', N'lucia.f@webmail.es'),
    (N'Javier Sánchez', N'j.sanchez@industria.cl'),
    (N'Carmen Romero', N'carmen.romero@estudio.it'),
    (N'Pedro Navarro', N'pnavarro@retail.com'),
    (N'Isabel Torres', N'isabel.t@asistencia.org'),
    (N'Fernando Gutiérrez', N'f.gutierrez@logistica.net'),
    (N'Rosa Jiménez', N'rjimenez@marketing.mx'),
    (N'Alberto Blanco', N'alberto.b@finanzas.com'),
    (N'Patricia Castro', N'p.castro@salud.com'),
    (N'Ricardo Ortega', N'rortega@construccion.es'),
    (N'Beatriz Silva', N'beatriz.silva@diseno.com');

    -- Inserción idempotente: Solo inserta si el correo no existe
    INSERT INTO dbo.Customer (FullName, Email, IsActive)
    SELECT src.FullName, src.Email, 1
    FROM @CustomerData src
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Customer target 
        WHERE target.Email = src.Email
    );

    DECLARE @Inserted INT = @@ROWCOUNT;
    
    COMMIT TRANSACTION;
    PRINT 'Carga completada. Registros nuevos insertados: ' + CAST(@Inserted AS VARCHAR(10));
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'ERROR: Fallo al insertar datos en [Customer]. Detalle: ' + ERROR_MESSAGE();
END CATCH
GO
no