using BibliotecaApi.Modelos;

namespace BibliotecaApi.Repositorio.IRepositorio
{
    public interface IAutorRepositorio
    {
        ICollection<Autor> GetAutores();
        Autor GetAutor(int id);
        bool ExisteAutor(int id);
        bool TieneLibros(int autorId);
        bool CrearAutor(Autor autor);
        bool ActualizarAutor(Autor autor);
        bool BorrarAutor(Autor autor);
    }
}
