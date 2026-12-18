/* =====================================================================
   BibliotecaDb — Creación de la base de datos y las tablas
   Ejecutar en SQL Server Management Studio (SSMS).
   ===================================================================== */

IF DB_ID(N'BibliotecaDb') IS NULL
    CREATE DATABASE BibliotecaDb;
GO

USE BibliotecaDb;
GO

-- Tabla de Autores
CREATE TABLE Autor (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Nacionalidad NVARCHAR(50),
    FechaNacimiento DATE
);

-- Tabla de Libros
CREATE TABLE Libro (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Titulo NVARCHAR(200) NOT NULL,
    ISBN NVARCHAR(20) NOT NULL,
    AñoPublicacion INT,
    AutorId INT NOT NULL,
    EjemplaresTotales INT NOT NULL,
    EjemplaresDisponibles INT NOT NULL,
    FOREIGN KEY (AutorId) REFERENCES Autor(Id)
);

-- Tabla de Usuarios
CREATE TABLE Usuario (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL
);

-- Tabla de Préstamos
CREATE TABLE Prestamo (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UsuarioId INT NOT NULL,
    LibroId INT NOT NULL,
    FechaPrestamo DATE NOT NULL,
    FechaDevolucion DATE,
    Estado NVARCHAR(20) NOT NULL CHECK (Estado IN ('Prestado', 'Devuelto', 'Retrasado')),
    FOREIGN KEY (UsuarioId) REFERENCES Usuario(Id),
    FOREIGN KEY (LibroId) REFERENCES Libro(Id)
);
GO
