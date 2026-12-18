using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Modelos.Dtos
{
    public class CrearUsuarioDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "El email no es válido")]
        [StringLength(100, ErrorMessage = "El email no puede superar los 100 caracteres")]
        public string Email { get; set; }
    }
}
