using BibliotecaApi.Modelos;

namespace BibliotecaApi.Repositorio.IRepositorio
{
    public interface ILibroRepositorio
    {
        ICollection<Libro> GetLibros();
        ICollection<Libro> GetLibrosPorAutor(int autorId);
        ICollection<Libro> BuscarLibros(string titulo);
        Libro GetLibro(int id);
        bool ExisteLibro(int id);
        bool ExisteIsbn(string isbn);
        bool ExistenEjemplares(int id);
        bool TienePrestamos(int libroId);
        bool CrearLibro(Libro libro);
        bool ActualizarLibro(Libro libro);
        bool BorrarLibro(Libro libro);
    }
}
