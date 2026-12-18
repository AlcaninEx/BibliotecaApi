using System.ComponentModel.DataAnnotations;

namespace BibliotecaApi.Modelos.Dtos
{
    // PATCH de usuario: sin [Required], solo se cambia lo que se envía
    public class ActualizarUsuarioParcialDto
    {
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string Nombre { get; set; }

        // [EmailAddress] da por válido un campo vacío y solo comprueba el formato si viene algo
        [EmailAddress(ErrorMessage = "El email no es válido")]
        [StringLength(100, ErrorMessage = "El email no puede superar los 100 caracteres")]
        public string Email { get; set; }
    }
}
