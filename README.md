# BibliotecaApi

API REST para gestionar una biblioteca: autores, libros, usuarios y préstamos. Controla los ejemplares disponibles de cada libro, registra préstamos y devoluciones y detecta automáticamente los préstamos retrasados.

Hecha con **ASP.NET Core (.NET 10)**, **Entity Framework Core** y **SQL Server**.

Autor: Alejandro Alcalá Romero

---

## Tecnologías

| | |
|---|---|
| Lenguaje y framework | C#, ASP.NET Core Web API (.NET 10) |
| Acceso a datos | Entity Framework Core 10 (SQL Server) |
| Base de datos | SQL Server / SQL Server Express |
| Mapeo de objetos | AutoMapper |
| Documentación y pruebas | Swagger (Swashbuckle) |

## Arquitectura

El proyecto está organizado en capas:

```
Petición HTTP
   │
   ▼
Controllers       Reciben la petición, validan y deciden la respuesta (200, 201, 204, 400, 404, 500)
   │
   ▼
Repositorio       Consultas a la base de datos con LINQ (Include, Where, Any...).
   │              Los controladores usan interfaces (IAutorRepositorio...) inyectadas por dependencia.
   ▼
ApplicationDbContext (EF Core)  →  SQL Server
```

- **Modelos**: las entidades que representan las tablas (`Autor`, `Libro`, `Usuario`, `Prestamo`).
- **DTOs**: lo que entra y sale de la API. Los de entrada (`Crear...`, `Actualizar...`) llevan las validaciones; los de salida solo los datos que se quieren mostrar. Así nunca se exponen las entidades ni se producen referencias circulares en el JSON.
- **Mapper**: perfil de AutoMapper. Aprovecha el *aplanamiento* por nombre: `UsuarioNombre` en `PrestamoDto` se rellena solo desde `Prestamo.Usuario.Nombre`.

```
BibliotecaApi/
├── Controllers/        AutoresController, LibrosController, UsuariosController, PrestamosController
├── Data/               ApplicationDbContext
├── Mapper/             BibliotecaMapper
├── Modelos/            Entidades
│   └── Dtos/           DTOs de entrada y salida
├── Repositorio/        Implementaciones
│   └── IRepositorio/   Interfaces
└── Program.cs          Configuración e inyección de dependencias
Database/
├── 01_modelo_biblioteca.sql   Crea la base de datos y las tablas
└── 02_datos_demo.sql          Datos de ejemplo
```

## Endpoints

### Autores — `api/Autores`
| Verbo | Ruta | Descripción |
|---|---|---|
| GET | `/api/Autores` | Lista de autores |
| GET | `/api/Autores/{id}` | Un autor |
| POST | `/api/Autores` | Crear autor |
| PUT | `/api/Autores/{id}` | Reemplazar los datos de un autor |
| PATCH | `/api/Autores/{id}` | Modificar solo algunos campos |
| DELETE | `/api/Autores/{id}` | Borrar (no se permite si tiene libros) |

### Libros — `api/Libros`
| Verbo | Ruta | Descripción |
|---|---|---|
| GET | `/api/Libros` | Lista de libros con el nombre del autor |
| GET | `/api/Libros/{id}` | Un libro |
| GET | `/api/Libros/autor/{autorId}` | Libros de un autor |
| GET | `/api/Libros/buscar?titulo=texto` | Búsqueda parcial por título |
| POST | `/api/Libros` | Crear libro (comprueba que el autor existe y que el ISBN no se repite) |
| PUT | `/api/Libros/{id}` | Reemplazar los datos de un libro |
| PATCH | `/api/Libros/{id}` | Modificar solo algunos campos |
| DELETE | `/api/Libros/{id}` | Borrar (no se permite si tiene préstamos) |

### Usuarios — `api/Usuarios`
| Verbo | Ruta | Descripción |
|---|---|---|
| GET | `/api/Usuarios` | Lista de usuarios |
| GET | `/api/Usuarios/{id}` | Un usuario |
| POST | `/api/Usuarios` | Crear usuario (email válido y no repetido) |
| PATCH | `/api/Usuarios/{id}` | Modificar nombre o email |
| DELETE | `/api/Usuarios/{id}` | Borrar (no se permite si tiene préstamos) |

### Préstamos — `api/Prestamos`
| Verbo | Ruta | Descripción |
|---|---|---|
| GET | `/api/Prestamos` | Todos los préstamos |
| GET | `/api/Prestamos/{id}` | Un préstamo |
| GET | `/api/Prestamos/usuario/{usuarioId}` | Historial de un usuario |
| GET | `/api/Prestamos/libro/{libroId}` | Historial de un libro |
| GET | `/api/Prestamos/activos` | Préstamos sin devolver |
| GET | `/api/Prestamos/retrasados` | Préstamos sin devolver fuera de plazo |
| POST | `/api/Prestamos` | Prestar un libro (solo se envían `usuarioId` y `libroId`) |
| PATCH | `/api/Prestamos/{id}/devolver` | Registrar la devolución |
| DELETE | `/api/Prestamos/{id}` | Borrar un préstamo ya devuelto |

## Reglas de negocio

- **Ejemplares**: al prestar un libro se resta un ejemplar disponible y al devolverlo se suma. Si no quedan ejemplares, el préstamo se rechaza con un 400. Los ejemplares no se editan a mano desde la API.
- **Una sola transacción**: el cambio en el préstamo y el cambio en los ejemplares del libro se guardan con un único `SaveChanges()`, así que nunca puede quedar uno guardado sin el otro.
- **Estado "Retrasado" calculado**: en la base de datos un préstamo está `Prestado` o `Devuelto`. Si lleva más de 15 días sin devolverse, la API lo muestra como `Retrasado` al responder. Así el estado siempre es exacto y los GET no modifican datos. El plazo está en una constante del controlador (`PlazoDevolucionDias`) y se pasa también al filtro de la consulta de retrasados, que se hace en la base de datos.
- **Integridad**: no se pueden borrar autores con libros, ni libros o usuarios con préstamos registrados (incluidos los devueltos, que forman parte del historial).
- **Validaciones**: campos obligatorios, longitudes, formato de email, ISBN y email únicos. Un `PATCH` con el propio email o ISBN del registro no se considera repetido.

## Cómo ejecutarlo

Requisitos: .NET 10 SDK, SQL Server (o SQL Server Express) y Visual Studio 2022/2026 o la CLI de .NET.

1. Ejecuta `Database/01_modelo_biblioteca.sql` en SQL Server Management Studio. Crea la base de datos `BibliotecaDb` y sus tablas.
2. Ejecuta `Database/02_datos_demo.sql` para cargar datos de ejemplo (autores, libros, usuarios y préstamos, algunos ya retrasados).
3. Si tu servidor no es `localhost\SQLEXPRESS`, cambia la cadena `ConexionSql` en `BibliotecaApi/appsettings.json`.
4. Arranca el proyecto:
   ```bash
   cd BibliotecaApi
   dotnet run --launch-profile https
   ```
   o pulsa F5 en Visual Studio. Se abre Swagger en `https://localhost:7005/swagger`.

El archivo `BibliotecaApi/BibliotecaApi.http` tiene peticiones de ejemplo listas para lanzar desde Visual Studio.

## Posibles mejoras

- Métodos asíncronos (`async/await`, `ToListAsync`, `SaveChangesAsync`) para atender más peticiones a la vez.
- Paginación en los listados.
- Baja lógica de usuarios (campo `Activo`) para poder darlos de baja sin perder su historial de préstamos.
- Tests unitarios y de integración.
- Autenticación (por ejemplo, JWT) para separar las acciones de bibliotecario y de lector.
