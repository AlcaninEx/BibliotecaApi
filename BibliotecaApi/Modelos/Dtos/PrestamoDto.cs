namespace BibliotecaApi.Modelos.Dtos
{
    public class PrestamoDto
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        // Aplanamiento de AutoMapper: Prestamo.Usuario.Nombre
        public string UsuarioNombre { get; set; }

        public int LibroId { get; set; }

        // Aplanamiento de AutoMapper: Prestamo.Libro.Titulo
        public string LibroTitulo { get; set; }

        public DateOnly FechaPrestamo { get; set; }

        public DateOnly? FechaDevolucion { get; set; }

        // "Prestado", "Retrasado" (calculado) o "Devuelto"
        public string Estado { get; set; }
    }
}
