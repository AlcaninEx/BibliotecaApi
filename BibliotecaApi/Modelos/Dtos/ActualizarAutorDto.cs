using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Modelos.Dtos
{
    // PUT: reemplaza el autor entero (lo que no se envíe queda vacío)
    public class ActualizarAutorDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string Nombre { get; set; }

        [StringLength(50, ErrorMessage = "La nacionalidad no puede superar los 50 caracteres")]
        public string Nacionalidad { get; set; }

        public DateOnly? FechaNacimiento { get; set; }
    }
}
