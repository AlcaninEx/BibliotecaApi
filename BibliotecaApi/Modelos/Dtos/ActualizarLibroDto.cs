using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Modelos.Dtos
{
    // PUT de libro. Los ejemplares no se editan a mano: los mueven los préstamos.
    public class ActualizarLibroDto
    {
        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(200, ErrorMessage = "El título no puede superar los 200 caracteres")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "El ISBN es obligatorio")]
        [StringLength(20, ErrorMessage = "El ISBN no puede superar los 20 caracteres")]
        public string Isbn { get; set; }

        public int? AñoPublicacion { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El autor no es válido")]
        public int AutorId { get; set; }
    }
}
