namespace BibliotecaApi.Modelos.Dtos
{
    public class AutorDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Nacionalidad { get; set; }

        public DateOnly? FechaNacimiento { get; set; }
    }
}
