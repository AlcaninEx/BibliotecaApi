using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaApi.Modelos
{
    public class Autor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(50)]
        public string Nacionalidad { get; set; }

        public DateOnly? FechaNacimiento { get; set; }

        [InverseProperty("Autor")]
        public virtual ICollection<Libro> Libro { get; set; } = new List<Libro>();
    }
}
