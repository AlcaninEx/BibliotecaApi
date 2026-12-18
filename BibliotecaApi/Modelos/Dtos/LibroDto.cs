namespace BibliotecaApi.Modelos.Dtos
{
    public class LibroDto
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string Isbn { get; set; }

        public int? AñoPublicacion { get; set; }

        public int AutorId { get; set; }

        // AutoMapper lo rellena solo desde Libro.Autor.Nombre (aplanamiento por nombre)
        public string AutorNombre { get; set; }

        public int EjemplaresTotales { get; set; }

        public int EjemplaresDisponibles { get; set; }
    }
}
