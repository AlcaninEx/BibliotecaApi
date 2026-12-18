using BibliotecaApi.Data;
using BibliotecaApi.Modelos;
using BibliotecaApi.Repositorio.IRepositorio;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Repositorio
{
    public class LibroRepositorio : ILibroRepositorio
    {
        private readonly ApplicationDbContext _bd;

        public LibroRepositorio(ApplicationDbContext bd)
        {
            _bd = bd;
        }

        public ICollection<Libro> GetLibros()
        {
            return _bd.Libro.Include(l => l.Autor).OrderBy(l => l.Titulo).ToList();
        }

        public ICollection<Libro> GetLibrosPorAutor(int autorId)
        {
            return _bd.Libro
                .Include(l => l.Autor)
                .Where(l => l.AutorId == autorId)
                .OrderBy(l => l.Titulo)
                .ToList();
        }

        // Búsqueda parcial: EF lo traduce a LIKE '%titulo%'
        public ICollection<Libro> BuscarLibros(string titulo)
        {
            return _bd.Libro
                .Include(l => l.Autor)
                .Where(l => l.Titulo.Contains(titulo))
                .OrderBy(l => l.Titulo)
                .ToList();
        }

        public Libro GetLibro(int id)
        {
            return _bd.Libro.Include(l => l.Autor).FirstOrDefault(l => l.Id == id);
        }

        public bool ExisteLibro(int id)
        {
            return _bd.Libro.Any(l => l.Id == id);
        }

        public bool ExisteIsbn(string isbn)
        {
            return _bd.Libro.Any(l => l.Isbn == isbn);
        }

        public bool ExistenEjemplares(int id)
        {
            return _bd.Libro.Any(l => l.Id == id && l.EjemplaresDisponibles > 0);
        }

        // Cuenta todos los préstamos, también los devueltos: siguen apuntando al libro
        public bool TienePrestamos(int libroId)
        {
            return _bd.Prestamo.Any(p => p.LibroId == libroId);
        }

        public bool CrearLibro(Libro libro)
        {
            _bd.Libro.Add(libro);
            return Guardar();
        }

        public bool ActualizarLibro(Libro libro)
        {
            _bd.Libro.Update(libro);
            return Guardar();
        }

        public bool BorrarLibro(Libro libro)
        {
            _bd.Libro.Remove(libro);
            return Guardar();
        }

        private bool Guardar()
        {
            return _bd.SaveChanges() > 0;
        }
    }
}
