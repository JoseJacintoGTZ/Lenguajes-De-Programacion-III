USE Zapateria;
GO

DROP TABLE IF EXISTS Compra;
DROP TABLE IF EXISTS Producto;
DROP TABLE IF EXISTS Cliente;
DROP TABLE IF EXISTS Proveedor;
GO

CREATE TABLE Proveedor (
    idProveedor INT IDENTITY(1,1) PRIMARY KEY,
    nif         VARCHAR(20)  NOT NULL UNIQUE,
    nombre      VARCHAR(100) NOT NULL,
    direccion   VARCHAR(150)
);

CREATE TABLE Cliente (
    idCliente INT IDENTITY(1,1) PRIMARY KEY,
    dni       VARCHAR(20)  NOT NULL UNIQUE,
    nombre    VARCHAR(100) NOT NULL,
    apellidos VARCHAR(100) NOT NULL,
    fechaNac  DATE,
    telefono  VARCHAR(20),
    email     VARCHAR(100)
);

CREATE TABLE Producto (
    idProducto  INT IDENTITY(1,1) PRIMARY KEY,
    codigo      VARCHAR(20)   NOT NULL UNIQUE,
    nombre      VARCHAR(100)  NOT NULL,
    precio      DECIMAL(10,2) NOT NULL,
    idProveedor INT NOT NULL REFERENCES Proveedor(idProveedor)
);

CREATE TABLE Compra (
    idCompra   INT IDENTITY(1,1) PRIMARY KEY,
    idCliente  INT NOT NULL REFERENCES Cliente(idCliente),
    idProducto INT NOT NULL REFERENCES Producto(idProducto),
    fecha      DATETIME DEFAULT GETDATE()
);
GO