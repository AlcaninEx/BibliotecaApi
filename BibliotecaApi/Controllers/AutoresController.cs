using AutoMapper;
using BibliotecaApi.Modelos;
using BibliotecaApi.Modelos.Dtos;
using BibliotecaApi.Repositorio.IRepositorio;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutoresController : ControllerBase
    {
        private readonly IAutorRepositorio _autorRepo;
        private readonly IMapper _mapper;

        public AutoresController(IAutorRepositorio autorRepo, IMapper mapper)
        {
            _autorRepo = autorRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAutores()
        {
            var autores = _autorRepo.GetAutores();
            return Ok(_mapper.Map<List<AutorDto>>(autores));
        }

        [HttpGet("{id:int}", Name = "GetAutor")]
        public IActionResult GetAutor(int id)
        {
            var autor = _autorRepo.GetAutor(id);

            if (autor == null)
            {
                return NotFound("No existe ningún autor con ese id");
            }

            return Ok(_mapper.Map<AutorDto>(autor));
        }

        [HttpPost]
        public IActionResult CrearAutor([FromBody] CrearAutorDto crearAutorDto)
        {
            if (crearAutorDto == null)
            {
                return BadRequest(ModelState);
            }

            var autor = _mapper.Map<Autor>(crearAutorDto);

            if (!_autorRepo.CrearAutor(autor))
            {
                ModelState.AddModelError("", $"Algo salió mal guardando el autor {autor.Nombre}");
                return StatusCode(500, ModelState);
            }

            return CreatedAtRoute("GetAutor", new { id = autor.Id }, _mapper.Map<AutorDto>(autor));
        }

        // PUT: reemplaza todos los datos del autor
        [HttpPut("{id:int}")]
        public IActionResult ActualizarAutor(int id, [FromBody] ActualizarAutorDto actualizarAutorDto)
        {
            if (actualizarAutorDto == null)
            {
                return BadRequest(ModelState);
            }

            var autor = _autorRepo.GetAutor(id);

            if (autor == null)
            {
                return NotFound("No existe ningún autor con ese id");
            }

            _mapper.Map(actualizarAutorDto, autor);

            if (!_autorRepo.ActualizarAutor(autor))
            {
                ModelState.AddModelError("", $"Algo salió mal actualizando el autor {autor.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

        // PATCH: solo cambia los campos que se envían
        [HttpPatch("{id:int}")]
        public IActionResult ActualizarAutorParcial(int id, [FromBody] ActualizarAutorParcialDto autorParcialDto)
        {
            if (autorParcialDto == null)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(autorParcialDto.Nombre)
                && string.IsNullOrWhiteSpace(autorParcialDto.Nacionalidad)
                && !autorParcialDto.FechaNacimiento.HasValue)
            {
                return BadRequest("No has indicado ningún campo para actualizar");
            }

            var autor = _autorRepo.GetAutor(id);

            if (autor == null)
            {
                return NotFound("No existe ningún autor con ese id");
            }

            if (!string.IsNullOrWhiteSpace(autorParcialDto.Nombre))
            {
                autor.Nombre = autorParcialDto.Nombre;
            }

            if (!string.IsNullOrWhiteSpace(autorParcialDto.Nacionalidad))
            {
                autor.Nacionalidad = autorParcialDto.Nacionalidad;
            }

            if (autorParcialDto.FechaNacimiento.HasValue)
            {
                autor.FechaNacimiento = autorParcialDto.FechaNacimiento;
            }

            if (!_autorRepo.ActualizarAutor(autor))
            {
                ModelState.AddModelError("", $"Algo salió mal actualizando el autor {autor.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult BorrarAutor(int id)
        {
            var autor = _autorRepo.GetAutor(id);

            if (autor == null)
            {
                return NotFound("No existe ningún autor con ese id");
            }

            if (_autorRepo.TieneLibros(id))
            {
                return BadRequest("No se puede borrar un autor que tiene libros");
            }

            if (!_autorRepo.BorrarAutor(autor))
            {
                ModelState.AddModelError("", $"Algo salió mal borrando el autor {autor.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
