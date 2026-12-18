using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Modelos.Dtos
{
    // El cliente solo decide quién y qué libro. Fecha y estado los pone el servidor.
    public class CrearPrestamoDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "El usuario no es válido")]
        public int UsuarioId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El libro no es válido")]
        public int LibroId { get; set; }
    }
}
