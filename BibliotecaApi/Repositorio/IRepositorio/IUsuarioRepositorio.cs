using BibliotecaApi.Modelos;

namespace BibliotecaApi.Repositorio.IRepositorio
{
    public interface IUsuarioRepositorio
    {
        ICollection<Usuario> GetUsuarios();
        Usuario GetUsuario(int id);
        bool ExisteUsuario(int id);
        bool ExisteEmail(string email);
        bool TienePrestamos(int usuarioId);
        bool CrearUsuario(Usuario usuario);
        bool ActualizarUsuario(Usuario usuario);
        bool BorrarUsuario(Usuario usuario);
    }
}
