using AutoMapper;
using BibliotecaApi.Modelos;
using BibliotecaApi.Modelos.Dtos;

namespace BibliotecaApi.Mapper
{
    public class BibliotecaMapper : Profile
    {
        public BibliotecaMapper()
        {
            // Autores
            CreateMap<Autor, AutorDto>().ReverseMap();
            CreateMap<CrearAutorDto, Autor>();
            CreateMap<ActualizarAutorDto, Autor>();

            // Libros (AutorNombre se rellena desde Libro.Autor.Nombre)
            CreateMap<Libro, LibroDto>();
            CreateMap<CrearLibroDto, Libro>();
            CreateMap<ActualizarLibroDto, Libro>();

            // Usuarios
            CreateMap<Usuario, UsuarioDto>();
            CreateMap<CrearUsuarioDto, Usuario>();

            // Préstamos (UsuarioNombre y LibroTitulo se rellenan desde Usuario.Nombre y Libro.Titulo)
            CreateMap<Prestamo, PrestamoDto>();
            CreateMap<CrearPrestamoDto, Prestamo>();
        }
    }
}
