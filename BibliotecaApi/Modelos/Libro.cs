using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaApi.Modelos
{
    public class Libro
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Titulo { get; set; }

        [Required]
        [Column("ISBN")]
        [StringLength(20)]
        public string Isbn { get; set; }

        public int? AñoPublicacion { get; set; }

        public int AutorId { get; set; }

        public int EjemplaresTotales { get; set; }

        public int EjemplaresDisponibles { get; set; }

        [ForeignKey("AutorId")]
        [InverseProperty("Libro")]
        public virtual Autor Autor { get; set; }

        [InverseProperty("Libro")]
        public virtual ICollection<Prestamo> Prestamo { get; set; } = new List<Prestamo>();
    }
}
