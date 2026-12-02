-- ==========================================================
-- Ejecuta este script SOLO si ya creaste FerreteriaDB antes
-- Actualiza columnas y trigger sin borrar tus datos actuales
-- ==========================================================
USE FerreteriaDB;
GO

IF COL_LENGTH('Productos', 'PDDescripcion') IS NULL
BEGIN
    ALTER TABLE Productos ADD PDDescripcion VARCHAR(500) NULL;
END
GO

ALTER TABLE Productos ALTER COLUMN PDCategoria VARCHAR(50) NOT NULL;
GO

IF OBJECT_ID('TR_CalcularGanancia', 'TR') IS NOT NULL
    DROP TRIGGER TR_CalcularGanancia;
GO

IF OBJECT_ID('TR_CalcularGananciaYStock', 'TR') IS NOT NULL
    DROP TRIGGER TR_CalcularGananciaYStock;
GO

CREATE TRIGGER TR_CalcularGananciaYStock
ON Ventas
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE V
    SET V.VTGanancia = I.VTCantidad * P.PDPrecio
    FROM Ventas V
    INNER JOIN inserted I ON V.IdVentas = I.IdVentas
    INNER JOIN Productos P ON I.IdProductos = P.IdProductos;

    UPDATE P
    SET P.PDCntInventario = P.PDCntInventario - I.VTCantidad
    FROM Productos P
    INNER JOIN inserted I ON P.IdProductos = I.IdProductos;
END
GO

USE FerreteriaDB;
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Usuarios' AND xtype='U')
BEGIN
    CREATE TABLE Usuarios (
        IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
        Usuario VARCHAR(50) NOT NULL UNIQUE,
        Contrasena VARCHAR(100) NOT NULL,
        NombreCompleto VARCHAR(100) NOT NULL,
        Rol VARCHAR(30) NOT NULL DEFAULT 'Empleado'
    );
END
GO

-- Usuarios de prueba (solo se insertan si no existen)
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Usuario = 'admin')
BEGIN
    INSERT INTO Usuarios (Usuario, Contrasena, NombreCompleto, Rol)
    VALUES ('admin', '1234', 'Administrador General', 'Administrador');
END
GO

IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Usuario = 'vendedor')
BEGIN
    INSERT INTO Usuarios (Usuario, Contrasena, NombreCompleto, Rol)
    VALUES ('vendedor', '1234', 'Vendedor Ferretería', 'Vendedor');
END
GO