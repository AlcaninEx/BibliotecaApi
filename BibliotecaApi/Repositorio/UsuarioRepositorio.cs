using BibliotecaApi.Data;
using BibliotecaApi.Modelos;
using BibliotecaApi.Repositorio.IRepositorio;

namespace BibliotecaApi.Repositorio
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly ApplicationDbContext _bd;

        public UsuarioRepositorio(ApplicationDbContext bd)
        {
            _bd = bd;
        }

        public ICollection<Usuario> GetUsuarios()
        {
            return _bd.Usuario.OrderBy(u => u.Nombre).ToList();
        }

        public Usuario GetUsuario(int id)
        {
            return _bd.Usuario.FirstOrDefault(u => u.Id == id);
        }

        public bool ExisteUsuario(int id)
        {
            return _bd.Usuario.Any(u => u.Id == id);
        }

        public bool ExisteEmail(string email)
        {
            return _bd.Usuario.Any(u => u.Email == email);
        }

        // Cuenta todos los préstamos, también los devueltos: siguen apuntando al usuario
        public bool TienePrestamos(int usuarioId)
        {
            return _bd.Prestamo.Any(p => p.UsuarioId == usuarioId);
        }

        public bool CrearUsuario(Usuario usuario)
        {
            _bd.Usuario.Add(usuario);
            return Guardar();
        }

        public bool ActualizarUsuario(Usuario usuario)
        {
            _bd.Usuario.Update(usuario);
            return Guardar();
        }

        public bool BorrarUsuario(Usuario usuario)
        {
            _bd.Usuario.Remove(usuario);
            return Guardar();
        }

        private bool Guardar()
        {
            return _bd.SaveChanges() > 0;
        }
    }
}
