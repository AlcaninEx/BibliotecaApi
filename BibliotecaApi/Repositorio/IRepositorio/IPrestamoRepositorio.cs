using BibliotecaApi.Modelos;

namespace BibliotecaApi.Repositorio.IRepositorio
{
    public interface IPrestamoRepositorio
    {
        ICollection<Prestamo> GetPrestamos();
        Prestamo GetPrestamo(int id);
        ICollection<Prestamo> GetPrestamosPorUsuario(int usuarioId);
        ICollection<Prestamo> GetPrestamosPorLibro(int libroId);
        ICollection<Prestamo> GetPrestamosActivos();
        ICollection<Prestamo> GetPrestamosRetrasados(int plazoDias);
        bool ExistePrestamo(int id);
        bool PrestamoDevuelto(int id);
        bool CrearPrestamo(Prestamo prestamo);
        bool BorrarPrestamo(Prestamo prestamo);

        // Está en la interfaz porque el controlador lo llama directamente en la devolución
        bool Guardar();
    }
}
