using AutoMapper;
using BibliotecaApi.Modelos;
using BibliotecaApi.Modelos.Dtos;
using BibliotecaApi.Repositorio.IRepositorio;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrestamosController : ControllerBase
    {
        // Días que tiene un usuario para devolver un libro. Un préstamo sin devolver
        // pasado este plazo se muestra como "Retrasado".
        private const int PlazoDevolucionDias = 15;

        private readonly IPrestamoRepositorio _prestamoRepo;
        private readonly IUsuarioRepositorio _usuarioRepo;
        private readonly ILibroRepositorio _libroRepo;
        private readonly IMapper _mapper;

        public PrestamosController(IPrestamoRepositorio prestamoRepo, IUsuarioRepositorio usuarioRepo,
            ILibroRepositorio libroRepo, IMapper mapper)
        {
            _prestamoRepo = prestamoRepo;
            _usuarioRepo = usuarioRepo;
            _libroRepo = libroRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetPrestamos()
        {
            var prestamos = _prestamoRepo.GetPrestamos();
            return Ok(MapearLista(prestamos));
        }

        [HttpGet("{id:int}", Name = "GetPrestamoPorId")]
        public IActionResult GetPrestamo(int id)
        {
            var prestamo = _prestamoRepo.GetPrestamo(id);

            if (prestamo == null)
            {
                return NotFound("No existe ningún préstamo con ese id");
            }

            var prestamoDto = _mapper.Map<PrestamoDto>(prestamo);
            AplicarEstadoRetrasado(prestamoDto);
            return Ok(prestamoDto);
        }

        // GET api/Prestamos/usuario/3
        [HttpGet("usuario/{usuarioId:int}")]
        public IActionResult GetPrestamosUsuario(int usuarioId)
        {
            if (!_usuarioRepo.ExisteUsuario(usuarioId))
            {
                return NotFound("No existe ningún usuario con ese id");
            }

            // Si el usuario no tiene préstamos se devuelve una lista vacía: es una respuesta válida
            var prestamos = _prestamoRepo.GetPrestamosPorUsuario(usuarioId);
            return Ok(MapearLista(prestamos));
        }

        // GET api/Prestamos/libro/5
        [HttpGet("libro/{libroId:int}")]
        public IActionResult GetPrestamosLibro(int libroId)
        {
            if (!_libroRepo.ExisteLibro(libroId))
            {
                return NotFound("No existe ningún libro con ese id");
            }

            var prestamos = _prestamoRepo.GetPrestamosPorLibro(libroId);
            return Ok(MapearLista(prestamos));
        }

        // Préstamos sin devolver (en plazo o retrasados)
        [HttpGet("activos")]
        public IActionResult GetPrestamosActivos()
        {
            var prestamos = _prestamoRepo.GetPrestamosActivos();
            return Ok(MapearLista(prestamos));
        }

        [HttpGet("retrasados")]
        public IActionResult GetPrestamosRetrasados()
        {
            var prestamos = _prestamoRepo.GetPrestamosRetrasados(PlazoDevolucionDias);
            return Ok(MapearLista(prestamos));
        }

        [HttpPost]
        public IActionResult CrearPrestamo([FromBody] CrearPrestamoDto crearPrestamoDto)
        {
            if (crearPrestamoDto == null)
            {
                return BadRequest(ModelState);
            }

            // Cadena de controles: si algo falla, se sale con un error antes de tocar la base de datos
            if (!_usuarioRepo.ExisteUsuario(crearPrestamoDto.UsuarioId))
            {
                ModelState.AddModelError("UsuarioId", "Ese usuario no existe");
                return BadRequest(ModelState);
            }

            if (!_libroRepo.ExisteLibro(crearPrestamoDto.LibroId))
            {
                ModelState.AddModelError("LibroId", "Ese libro no existe");
                return BadRequest(ModelState);
            }

            if (!_libroRepo.ExistenEjemplares(crearPrestamoDto.LibroId))
            {
                return BadRequest("No quedan ejemplares de ese libro");
            }

            // Se resta el ejemplar ANTES de crear el préstamo: el SaveChanges de CrearPrestamo
            // guarda las dos cosas a la vez, en una sola transacción
            var libro = _libroRepo.GetLibro(crearPrestamoDto.LibroId);
            libro.EjemplaresDisponibles -= 1;

            var prestamo = _mapper.Map<Prestamo>(crearPrestamoDto);
            prestamo.FechaPrestamo = DateOnly.FromDateTime(DateTime.Today);
            prestamo.Estado = "Prestado";

            if (!_prestamoRepo.CrearPrestamo(prestamo))
            {
                ModelState.AddModelError("", "Algo salió mal guardando el préstamo");
                return StatusCode(500, ModelState);
            }

            // Se vuelve a leer con usuario y libro incluidos para que la respuesta lleve sus nombres
            var prestamoCreado = _mapper.Map<PrestamoDto>(_prestamoRepo.GetPrestamo(prestamo.Id));

            return CreatedAtRoute("GetPrestamoPorId", new { id = prestamo.Id }, prestamoCreado);
        }

        // PATCH api/Prestamos/5/devolver (sin cuerpo: fecha, estado y ejemplares los decide el servidor)
        [HttpPatch("{id:int}/devolver")]
        public IActionResult DevolverLibroPrestado(int id)
        {
            if (!_prestamoRepo.ExistePrestamo(id))
            {
                return NotFound("No existe ningún préstamo con ese id");
            }

            // Un préstamo "Retrasado" sigue sin devolver en la base de datos, así que también pasa este control
            if (_prestamoRepo.PrestamoDevuelto(id))
            {
                return BadRequest("Este préstamo ya ha sido devuelto");
            }

            var prestamo = _prestamoRepo.GetPrestamo(id);
            prestamo.Estado = "Devuelto";
            prestamo.FechaDevolucion = DateOnly.FromDateTime(DateTime.Today);
            prestamo.Libro.EjemplaresDisponibles += 1;

            // Un único SaveChanges: préstamo devuelto y ejemplar sumado se guardan juntos
            if (!_prestamoRepo.Guardar())
            {
                ModelState.AddModelError("", "Algo salió mal registrando la devolución");
                return StatusCode(500, ModelState);
            }

            return Ok(_mapper.Map<PrestamoDto>(prestamo));
        }

        // Solo se pueden borrar préstamos ya devueltos: borrar uno activo descuadraría los ejemplares
        [HttpDelete("{id:int}")]
        public IActionResult BorrarPrestamo(int id)
        {
            var prestamo = _prestamoRepo.GetPrestamo(id);

            if (prestamo == null)
            {
                return NotFound("No existe ningún préstamo con ese id");
            }

            if (prestamo.Estado != "Devuelto")
            {
                return BadRequest("Solo se pueden borrar préstamos ya devueltos");
            }

            if (!_prestamoRepo.BorrarPrestamo(prestamo))
            {
                ModelState.AddModelError("", "Algo salió mal borrando el préstamo");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

        private List<PrestamoDto> MapearLista(ICollection<Prestamo> prestamos)
        {
            var prestamosDto = _mapper.Map<List<PrestamoDto>>(prestamos);

            foreach (var dto in prestamosDto)
            {
                AplicarEstadoRetrasado(dto);
            }

            return prestamosDto;
        }

        // "Retrasado" no se guarda en la base de datos: se calcula al responder,
        // así siempre es exacto y el GET no modifica datos
        private void AplicarEstadoRetrasado(PrestamoDto dto)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);
            var fechaLimite = dto.FechaPrestamo.AddDays(PlazoDevolucionDias);

            if (dto.Estado == "Prestado" && fechaLimite < hoy)
            {
                dto.Estado = "Retrasado";
            }
        }
    }
}
