using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Modelos.Dtos
{
    // PATCH: todos los campos son opcionales, solo se cambia lo que se envía
    public class ActualizarAutorParcialDto
    {
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string Nombre { get; set; }

        [StringLength(50, ErrorMessage = "La nacionalidad no puede superar los 50 caracteres")]
        public string Nacionalidad { get; set; }

        public DateOnly? FechaNacimiento { get; set; }
    }
}
