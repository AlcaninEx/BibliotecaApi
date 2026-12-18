using BibliotecaApi.Data;
using BibliotecaApi.Modelos;
using BibliotecaApi.Repositorio.IRepositorio;

namespace BibliotecaApi.Repositorio
{
    public class AutorRepositorio : IAutorRepositorio
    {
        private readonly ApplicationDbContext _bd;

        public AutorRepositorio(ApplicationDbContext bd)
        {
            _bd = bd;
        }

        public ICollection<Autor> GetAutores()
        {
            return _bd.Autor.OrderBy(a => a.Nombre).ToList();
        }

        public Autor GetAutor(int id)
        {
            return _bd.Autor.FirstOrDefault(a => a.Id == id);
        }

        public bool ExisteAutor(int id)
        {
            return _bd.Autor.Any(a => a.Id == id);
        }

        public bool TieneLibros(int autorId)
        {
            return _bd.Libro.Any(l => l.AutorId == autorId);
        }

        public bool CrearAutor(Autor autor)
        {
            _bd.Autor.Add(autor);
            return Guardar();
        }

        public bool ActualizarAutor(Autor autor)
        {
            _bd.Autor.Update(autor);
            return Guardar();
        }

        public bool BorrarAutor(Autor autor)
        {
            _bd.Autor.Remove(autor);
            return Guardar();
        }

        private bool Guardar()
        {
            return _bd.SaveChanges() > 0;
        }
    }
}
