/* =====================================================================
   BibliotecaDb — Datos de ejemplo
   Ejecutar en SSMS después de 01_modelo_biblioteca.sql.

   - Las fechas de los préstamos son relativas a HOY, así que los
     "retrasados" siguen siendo retrasados el día que lo ejecutes.
   - Al final se recalculan los EjemplaresDisponibles para que cuadren
     con los préstamos activos.
   - Ejecútalo UNA sola vez (si lo repites, se para porque los emails ya existen).
   ===================================================================== */

USE BibliotecaDb;
GO

/* ---------------------------------------------------------------------
   OPCIONAL: vaciar las tablas y reiniciar los Id a 1.
   Quita los comentarios de este bloque solo si quieres empezar de cero.
   ¡Borra TODOS los datos que haya!
   --------------------------------------------------------------------- */
/*
DELETE FROM Prestamo;
DELETE FROM Libro;
DELETE FROM Usuario;
DELETE FROM Autor;
DBCC CHECKIDENT ('Prestamo', RESEED, 0);
DBCC CHECKIDENT ('Libro',    RESEED, 0);
DBCC CHECKIDENT ('Usuario',  RESEED, 0);
DBCC CHECKIDENT ('Autor',    RESEED, 0);
*/

IF EXISTS (SELECT 1 FROM Usuario WHERE Email = N'ana.garcia@correo.es')
BEGIN
    RAISERROR (N'Los datos de ejemplo ya estaban cargados. No se ha insertado nada.', 16, 1);
    RETURN;
END

BEGIN TRANSACTION;

-- Aquí se guardan los Id de lo que insertamos, para enlazar solo con estos
-- registros aunque ya existan otros autores o libros con el mismo nombre.
DECLARE @Autores TABLE (Id INT, Nombre NVARCHAR(100));
DECLARE @Libros  TABLE (Id INT, Isbn   NVARCHAR(20));

/* ---------------------------- AUTORES ---------------------------- */
INSERT INTO Autor (Nombre, Nacionalidad, FechaNacimiento)
OUTPUT inserted.Id, inserted.Nombre INTO @Autores
VALUES
 (N'Miguel de Cervantes',     N'Española',       '1547-09-29'),
 (N'Gabriel García Márquez',  N'Colombiana',     '1927-03-06'),
 (N'Isabel Allende',          N'Chilena',        '1942-08-02'),
 (N'Carlos Ruiz Zafón',       N'Española',       '1964-09-25'),
 (N'J. K. Rowling',           N'Británica',      '1965-07-31'),
 (N'George R. R. Martin',     N'Estadounidense', '1948-09-20'),
 (N'Agatha Christie',         N'Británica',      '1890-09-15'),
 (N'Rosalía de Castro',       N'Española',       '1837-02-24'),   -- sin libros: para probar el DELETE de autor
 (N'Autor Desconocido',       NULL,              NULL);           -- sin nacionalidad ni fecha: campos opcionales

/* ----------------------------- LIBROS ----------------------------
   EjemplaresDisponibles se pone igual a Totales y se recalcula al final. */
INSERT INTO Libro (Titulo, ISBN, [AñoPublicacion], AutorId, EjemplaresTotales, EjemplaresDisponibles)
OUTPUT inserted.Id, inserted.ISBN INTO @Libros
SELECT v.Titulo, v.Isbn, v.Anio, a.Id, v.Total, v.Total
FROM (VALUES
 (1,  N'Don Quijote de la Mancha',             N'978-84-0001-001', 1605, N'Miguel de Cervantes',    3),
 (2,  N'Novelas ejemplares',                   N'978-84-0001-002', 1613, N'Miguel de Cervantes',    1),
 (3,  N'Cien años de soledad',                 N'978-84-0002-001', 1967, N'Gabriel García Márquez', 4),
 (4,  N'Crónica de una muerte anunciada',      N'978-84-0002-002', 1981, N'Gabriel García Márquez', 2),
 (5,  N'La casa de los espíritus',             N'978-84-0003-001', 1982, N'Isabel Allende',         2),
 (6,  N'La sombra del viento',                 N'978-84-0004-001', 2001, N'Carlos Ruiz Zafón',      3),
 (7,  N'Harry Potter y la piedra filosofal',   N'978-84-0005-001', 1997, N'J. K. Rowling',          5),
 (8,  N'Juego de tronos',                      N'978-84-0006-001', 1996, N'George R. R. Martin',    2),
 (9,  N'Choque de reyes',                      N'978-84-0006-002', 1998, N'George R. R. Martin',    1),  -- quedará sin ejemplares
 (10, N'Asesinato en el Orient Express',       N'978-84-0007-001', 1934, N'Agatha Christie',        2),
 (11, N'Muerte en el Nilo',                    N'978-84-0007-002', 1937, N'Agatha Christie',        2),  -- sin préstamos: para el DELETE de libro
 (12, N'Relatos sin firma',                    N'978-84-0009-001', NULL, N'Autor Desconocido',      1)   -- sin año: campo opcional
) AS v (Orden, Titulo, Isbn, Anio, Autor, Total)
JOIN @Autores a ON a.Nombre = v.Autor
ORDER BY v.Orden;

/* ---------------------------- USUARIOS --------------------------- */
INSERT INTO Usuario (Nombre, Email) VALUES
 (N'Ana García',      N'ana.garcia@correo.es'),
 (N'Luis Martínez',   N'luis.martinez@correo.es'),
 (N'Marta López',     N'marta.lopez@correo.es'),
 (N'Carlos Sánchez',  N'carlos.sanchez@correo.es'),
 (N'Lucía Fernández', N'lucia.fernandez@correo.es'),
 (N'Javier Ruiz',     N'javier.ruiz@correo.es');   -- sin préstamos: para el DELETE de usuario

/* ---------------------------- PRÉSTAMOS --------------------------
   DiasPrestamo  = hace cuántos días se prestó
   DiasDevuelto  = hace cuántos días se devolvió (NULL = no devuelto)
   Con el plazo de 15 días, los "Prestado" de más de 15 días salen como "Retrasado". */
INSERT INTO Prestamo (UsuarioId, LibroId, FechaPrestamo, FechaDevolucion, Estado)
SELECT u.Id, l.Id,
       CAST(DATEADD(DAY, -v.DiasPrestamo, GETDATE()) AS date),
       CASE WHEN v.DiasDevuelto IS NULL THEN NULL
            ELSE CAST(DATEADD(DAY, -v.DiasDevuelto, GETDATE()) AS date) END,
       v.Estado
FROM (VALUES
 -- Activos en plazo
 (1, N'ana.garcia@correo.es',      N'978-84-0002-001',  3, NULL, N'Prestado'),   -- Cien años de soledad
 (2, N'luis.martinez@correo.es',   N'978-84-0005-001',  5, NULL, N'Prestado'),   -- Harry Potter
 (3, N'carlos.sanchez@correo.es',  N'978-84-0007-001', 10, NULL, N'Prestado'),   -- Orient Express
 (4, N'lucia.fernandez@correo.es', N'978-84-0005-001',  1, NULL, N'Prestado'),   -- Harry Potter
 -- Activos RETRASADOS (más de 15 días)
 (5, N'luis.martinez@correo.es',   N'978-84-0006-002', 25, NULL, N'Prestado'),   -- Choque de reyes (deja el libro a 0)
 (6, N'marta.lopez@correo.es',     N'978-84-0004-001', 20, NULL, N'Prestado'),   -- La sombra del viento
 -- Ya devueltos (historial)
 (7, N'ana.garcia@correo.es',      N'978-84-0001-001', 40,   30, N'Devuelto'),   -- Don Quijote
 (8, N'marta.lopez@correo.es',     N'978-84-0006-001', 60,   50, N'Devuelto'),   -- Juego de tronos
 (9, N'lucia.fernandez@correo.es', N'978-84-0003-001', 18,    4, N'Devuelto')    -- La casa de los espíritus
) AS v (Orden, Email, Isbn, DiasPrestamo, DiasDevuelto, Estado)
JOIN Usuario u ON u.Email = v.Email
JOIN @Libros l ON l.Isbn  = v.Isbn
ORDER BY v.Orden;

/* ------- Ajustar EjemplaresDisponibles a los préstamos activos ------- */
UPDATE l
SET EjemplaresDisponibles = l.EjemplaresTotales
    - (SELECT COUNT(*) FROM Prestamo p
       WHERE p.LibroId = l.Id AND p.Estado <> N'Devuelto')
FROM Libro l;

COMMIT TRANSACTION;
GO

/* ---------------------------- COMPROBACIÓN ---------------------------- */
SELECT 'Autores' AS Tabla, COUNT(*) AS Filas FROM Autor
UNION ALL SELECT 'Libros',    COUNT(*) FROM Libro
UNION ALL SELECT 'Usuarios',  COUNT(*) FROM Usuario
UNION ALL SELECT 'Prestamos', COUNT(*) FROM Prestamo;

SELECT Id, Nombre FROM Autor ORDER BY Id;
SELECT Id, Titulo, EjemplaresTotales, EjemplaresDisponibles FROM Libro ORDER BY Id;
SELECT Id, Nombre, Email FROM Usuario ORDER BY Id;
SELECT p.Id, u.Nombre AS Usuario, l.Titulo AS Libro, p.FechaPrestamo, p.FechaDevolucion, p.Estado
FROM Prestamo p
JOIN Usuario u ON u.Id = p.UsuarioId
JOIN Libro   l ON l.Id = p.LibroId
ORDER BY p.Id;
