-- ==========================================================
-- Script completo para crear la base de datos desde cero
-- ==========================================================
CREATE DATABASE FerreteriaDB;
GO
USE FerreteriaDB;
GO

CREATE TABLE Proveedores(
    IdProveedores INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    PVNombre VARCHAR(255) NOT NULL UNIQUE
);
GO

CREATE TABLE Productos(
    IdProductos INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdProveedores INT NOT NULL FOREIGN KEY REFERENCES Proveedores(IdProveedores),
    PDNombre VARCHAR(255) NOT NULL,
    PDCategoria VARCHAR(50) NOT NULL,
    PDPrecio DECIMAL(10,2) NOT NULL CHECK (PDPrecio > 0),
    PDCntInventario INT NOT NULL CHECK (PDCntInventario >= 0),
    PDDescripcion VARCHAR(500) NULL,
    CONSTRAINT UQ_Producto_Proveedor UNIQUE (PDNombre, IdProveedores)
);
GO

CREATE TABLE Ventas(
    IdVentas INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdProductos INT NOT NULL FOREIGN KEY REFERENCES Productos(IdProductos),
    VTCantidad INT NOT NULL CHECK (VTCantidad > 0),
    VTGanancia DECIMAL(15,2) NOT NULL DEFAULT 0,
    VTFecha DATETIME DEFAULT(GETDATE()) NOT NULL
);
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

-- Datos de prueba iniciales
INSERT INTO Proveedores (PVNombre) VALUES ('Truper'), ('Stanley'), ('DeWalt');
GO

INSERT INTO Productos (IdProveedores, PDNombre, PDCategoria, PDPrecio, PDCntInventario, PDDescripcion)
VALUES 
(1, 'Martillo de uña 16 oz', 'Herramientas', 12.50, 25, 'Martillo con mango de fibra de vidrio'),
(2, 'Cinta métrica 5m', 'Medición', 8.00, 40, 'Cinta métrica retráctil con freno'),
(3, 'Taladro percutor 1/2', 'Eléctricas', 85.00, 10, 'Taladro eléctrico de velocidad variable');
GO

INSERT INTO Ventas (IdProductos, VTCantidad) VALUES (1, 5);
GO
