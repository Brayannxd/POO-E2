CREATE DATABASE Facturacion;
GO

USE Facturacion;
GO

CREATE TABLE Clientes (
    ClienteId INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(100) NOT NULL,
    Cedula VARCHAR(15) NOT NULL,
    Correo VARCHAR(100)
);

CREATE TABLE Productos (
    ProductoId INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(100) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL
);

CREATE TABLE Facturas (
    FacturaId INT PRIMARY KEY IDENTITY(1,1),
    ClienteId INT REFERENCES Clientes(ClienteId),
    Fecha DATETIME DEFAULT GETDATE(),
    Total DECIMAL(10,2) DEFAULT 0
);

CREATE TABLE DetallesFactura (
    DetalleId INT PRIMARY KEY IDENTITY(1,1),
    FacturaId INT REFERENCES Facturas(FacturaId),
    ProductoId INT REFERENCES Productos(ProductoId),
    Cantidad INT NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL
);
GO

INSERT INTO Clientes (Nombre, Cedula, Correo) VALUES
('Juan Perez', '1001234567', 'juan@email.com'),
('Maria Lopez', '1009876543', 'maria@email.com'),
('Carlos Rios', '1005555555', 'carlos@email.com');

INSERT INTO Productos (Nombre, Precio) VALUES
('Consulta General', 25.00),
('Medicamento A', 12.50),
('Examen de Sangre', 35.00);
GO
