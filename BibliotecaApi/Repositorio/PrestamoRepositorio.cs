using BibliotecaApi.Data;
using BibliotecaApi.Modelos;
using BibliotecaApi.Repositorio.IRepositorio;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Repositorio
{
    public class PrestamoRepositorio : IPrestamoRepositorio
    {
        private readonly ApplicationDbContext _bd;

        public PrestamoRepositorio(ApplicationDbContext bd)
        {
            _bd = bd;
        }

        // Los Include traen el usuario y el libro de cada préstamo (JOIN en SQL)
        // para que AutoMapper pueda rellenar UsuarioNombre y LibroTitulo
        private IQueryable<Prestamo> PrestamosConDetalle()
        {
            return _bd.Prestamo
                .Include(p => p.Usuario)
                .Include(p => p.Libro);
        }

        public ICollection<Prestamo> GetPrestamos()
        {
            return PrestamosConDetalle().OrderByDescending(p => p.FechaPrestamo).ToList();
        }

        public Prestamo GetPrestamo(int id)
        {
            return PrestamosConDetalle().FirstOrDefault(p => p.Id == id);
        }

        public ICollection<Prestamo> GetPrestamosPorUsuario(int usuarioId)
        {
            return PrestamosConDetalle()
                .Where(p => p.UsuarioId == usuarioId)
                .OrderByDescending(p => p.FechaPrestamo)
                .ToList();
        }

        public ICollection<Prestamo> GetPrestamosPorLibro(int libroId)
        {
            return PrestamosConDetalle()
                .Where(p => p.LibroId == libroId)
                .OrderByDescending(p => p.FechaPrestamo)
                .ToList();
        }

        public ICollection<Prestamo> GetPrestamosActivos()
        {
            return PrestamosConDetalle()
                .Where(p => p.Estado == "Prestado")
                .OrderBy(p => p.FechaPrestamo)
                .ToList();
        }

        // El filtro lo hace la base de datos: solo viajan los préstamos retrasados
        public ICollection<Prestamo> GetPrestamosRetrasados(int plazoDias)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);
            var fechaLimite = hoy.AddDays(-plazoDias);

            return PrestamosConDetalle()
                .Where(p => p.Estado == "Prestado" && p.FechaPrestamo < fechaLimite)
                .OrderBy(p => p.FechaPrestamo)
                .ToList();
        }

        public bool ExistePrestamo(int id)
        {
            return _bd.Prestamo.Any(p => p.Id == id);
        }

        public bool PrestamoDevuelto(int id)
        {
            return _bd.Prestamo.Any(p => p.Id == id && p.Estado == "Devuelto");
        }

        public bool CrearPrestamo(Prestamo prestamo)
        {
            _bd.Prestamo.Add(prestamo);
            return Guardar();
        }

        public bool BorrarPrestamo(Prestamo prestamo)
        {
            _bd.Prestamo.Remove(prestamo);
            return Guardar();
        }

        // Un único SaveChanges guarda todos los cambios pendientes del DbContext
        // (por ejemplo, el préstamo nuevo y el ejemplar restado al libro) en una sola transacción
        public bool Guardar()
        {
            return _bd.SaveChanges() > 0;
        }
    }
}
