using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Modelos.Dtos
{
    // PATCH de libro: todos los campos son opcionales
    public class ActualizarLibroParcialDto
    {
        [StringLength(200, ErrorMessage = "El título no puede superar los 200 caracteres")]
        public string Titulo { get; set; }

        [StringLength(20, ErrorMessage = "El ISBN no puede superar los 20 caracteres")]
        public string Isbn { get; set; }

        public int? AñoPublicacion { get; set; }

        public int? AutorId { get; set; }
    }
}
