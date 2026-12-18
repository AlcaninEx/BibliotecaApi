using AutoMapper;
using BibliotecaApi.Modelos;
using BibliotecaApi.Modelos.Dtos;
using BibliotecaApi.Repositorio.IRepositorio;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
        private readonly ILibroRepositorio _libroRepo;
        private readonly IAutorRepositorio _autorRepo;
        private readonly IMapper _mapper;

        public LibrosController(ILibroRepositorio libroRepo, IAutorRepositorio autorRepo, IMapper mapper)
        {
            _libroRepo = libroRepo;
            _autorRepo = autorRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetLibros()
        {
            var libros = _libroRepo.GetLibros();
            return Ok(_mapper.Map<List<LibroDto>>(libros));
        }

        [HttpGet("{id:int}", Name = "GetLibro")]
        public IActionResult GetLibro(int id)
        {
            var libro = _libroRepo.GetLibro(id);

            if (libro == null)
            {
                return NotFound("No existe ningún libro con ese id");
            }

            return Ok(_mapper.Map<LibroDto>(libro));
        }

        // GET api/Libros/autor/3
        [HttpGet("autor/{autorId:int}")]
        public IActionResult GetLibrosPorAutor(int autorId)
        {
            if (!_autorRepo.ExisteAutor(autorId))
            {
                return NotFound("No existe ningún autor con ese id");
            }

            var libros = _libroRepo.GetLibrosPorAutor(autorId);
            return Ok(_mapper.Map<List<LibroDto>>(libros));
        }

        // GET api/Libros/buscar?titulo=tron
        [HttpGet("buscar")]
        public IActionResult BuscarLibros([FromQuery] string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
            {
                return BadRequest("Indica un título para buscar");
            }

            var libros = _libroRepo.BuscarLibros(titulo);
            return Ok(_mapper.Map<List<LibroDto>>(libros));
        }

        [HttpPost]
        public IActionResult CrearLibro([FromBody] CrearLibroDto crearLibroDto)
        {
            if (crearLibroDto == null)
            {
                return BadRequest(ModelState);
            }

            if (!_autorRepo.ExisteAutor(crearLibroDto.AutorId))
            {
                ModelState.AddModelError("AutorId", "El autor indicado no existe");
                return BadRequest(ModelState);
            }

            if (_libroRepo.ExisteIsbn(crearLibroDto.Isbn))
            {
                ModelState.AddModelError("Isbn", "Ya existe un libro con ese ISBN");
                return BadRequest(ModelState);
            }

            var libro = _mapper.Map<Libro>(crearLibroDto);
            libro.EjemplaresDisponibles = libro.EjemplaresTotales;

            if (!_libroRepo.CrearLibro(libro))
            {
                ModelState.AddModelError("", $"Algo salió mal guardando el libro {libro.Titulo}");
                return StatusCode(500, ModelState);
            }

            // Se vuelve a leer con el autor incluido para que la respuesta lleve AutorNombre
            var libroCreado = _libroRepo.GetLibro(libro.Id);

            return CreatedAtRoute("GetLibro", new { id = libro.Id }, _mapper.Map<LibroDto>(libroCreado));
        }

        // PUT: reemplaza los datos del libro (los ejemplares no se tocan)
        [HttpPut("{id:int}")]
        public IActionResult ActualizarLibro(int id, [FromBody] ActualizarLibroDto actualizarLibroDto)
        {
            if (actualizarLibroDto == null)
            {
                return BadRequest(ModelState);
            }

            var libro = _libroRepo.GetLibro(id);

            if (libro == null)
            {
                return NotFound("No existe ningún libro con ese id");
            }

            if (!_autorRepo.ExisteAutor(actualizarLibroDto.AutorId))
            {
                ModelState.AddModelError("AutorId", "El autor indicado no existe");
                return BadRequest(ModelState);
            }

            // Solo se comprueba el ISBN si cambia: su propio ISBN no cuenta como repetido
            if (actualizarLibroDto.Isbn != libro.Isbn && _libroRepo.ExisteIsbn(actualizarLibroDto.Isbn))
            {
                ModelState.AddModelError("Isbn", "Ya existe un libro con ese ISBN");
                return BadRequest(ModelState);
            }

            _mapper.Map(actualizarLibroDto, libro);

            if (!_libroRepo.ActualizarLibro(libro))
            {
                ModelState.AddModelError("", $"Algo salió mal actualizando el libro {libro.Titulo}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

        // PATCH: solo cambia los campos que se envían
        [HttpPatch("{id:int}")]
        public IActionResult ActualizarLibroParcial(int id, [FromBody] ActualizarLibroParcialDto libroParcialDto)
        {
            if (libroParcialDto == null)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(libroParcialDto.Titulo)
                && string.IsNullOrWhiteSpace(libroParcialDto.Isbn)
                && !libroParcialDto.AñoPublicacion.HasValue
                && !libroParcialDto.AutorId.HasValue)
            {
                return BadRequest("No puedes dejarlo todo vacío");
            }

            var libro = _libroRepo.GetLibro(id);

            if (libro == null)
            {
                return NotFound("No existe ningún libro con ese id");
            }

            if (libroParcialDto.AutorId.HasValue && !_autorRepo.ExisteAutor(libroParcialDto.AutorId.Value))
            {
                ModelState.AddModelError("AutorId", "El autor indicado no existe");
                return BadRequest(ModelState);
            }

            if (!string.IsNullOrWhiteSpace(libroParcialDto.Isbn)
                && libroParcialDto.Isbn != libro.Isbn
                && _libroRepo.ExisteIsbn(libroParcialDto.Isbn))
            {
                ModelState.AddModelError("Isbn", "Ya existe un libro con ese ISBN");
                return BadRequest(ModelState);
            }

            if (!string.IsNullOrWhiteSpace(libroParcialDto.Titulo))
            {
                libro.Titulo = libroParcialDto.Titulo;
            }

            if (!string.IsNullOrWhiteSpace(libroParcialDto.Isbn))
            {
                libro.Isbn = libroParcialDto.Isbn;
            }

            if (libroParcialDto.AñoPublicacion.HasValue)
            {
                libro.AñoPublicacion = libroParcialDto.AñoPublicacion;
            }

            if (libroParcialDto.AutorId.HasValue)
            {
                libro.AutorId = libroParcialDto.AutorId.Value;
            }

            if (!_libroRepo.ActualizarLibro(libro))
            {
                ModelState.AddModelError("", $"Algo salió mal actualizando el libro {libro.Titulo}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult BorrarLibro(int id)
        {
            var libro = _libroRepo.GetLibro(id);

            if (libro == null)
            {
                return NotFound("No existe ningún libro con ese id");
            }

            if (_libroRepo.TienePrestamos(id))
            {
                return BadRequest("No se puede borrar un libro que tiene préstamos registrados");
            }

            if (!_libroRepo.BorrarLibro(libro))
            {
                ModelState.AddModelError("", $"Algo salió mal borrando el libro {libro.Titulo}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
