using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaApi.Modelos
{
    public class Prestamo
    {
        [Key]
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public int LibroId { get; set; }

        public DateOnly FechaPrestamo { get; set; }

        public DateOnly? FechaDevolucion { get; set; }

        // Valores posibles en la base de datos: "Prestado" o "Devuelto".
        // "Retrasado" no se guarda: se calcula al responder (ver PrestamosController).
        [Required]
        [StringLength(20)]
        public string Estado { get; set; }

        [ForeignKey("UsuarioId")]
        [InverseProperty("Prestamo")]
        public virtual Usuario Usuario { get; set; }

        [ForeignKey("LibroId")]
        [InverseProperty("Prestamo")]
        public virtual Libro Libro { get; set; }
    }
}
