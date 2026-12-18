using AutoMapper;
using BibliotecaApi.Modelos;
using BibliotecaApi.Modelos.Dtos;
using BibliotecaApi.Repositorio.IRepositorio;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepositorio _usuarioRepo;
        private readonly IMapper _mapper;

        public UsuariosController(IUsuarioRepositorio usuarioRepo, IMapper mapper)
        {
            _usuarioRepo = usuarioRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetUsuarios()
        {
            var usuarios = _usuarioRepo.GetUsuarios();
            return Ok(_mapper.Map<List<UsuarioDto>>(usuarios));
        }

        [HttpGet("{id:int}", Name = "GetUsuario")]
        public IActionResult GetUsuario(int id)
        {
            var usuario = _usuarioRepo.GetUsuario(id);

            if (usuario == null)
            {
                return NotFound("No se ha encontrado al usuario");
            }

            return Ok(_mapper.Map<UsuarioDto>(usuario));
        }

        [HttpPost]
        public IActionResult CrearUsuario([FromBody] CrearUsuarioDto crearUsuarioDto)
        {
            if (crearUsuarioDto == null)
            {
                return BadRequest(ModelState);
            }

            // Primero se comprueba y después se guarda
            if (_usuarioRepo.ExisteEmail(crearUsuarioDto.Email))
            {
                return BadRequest("Este email ya está en uso");
            }

            var usuario = _mapper.Map<Usuario>(crearUsuarioDto);

            if (!_usuarioRepo.CrearUsuario(usuario))
            {
                ModelState.AddModelError("", $"Algo salió mal guardando el usuario {usuario.Nombre}");
                return StatusCode(500, ModelState);
            }

            return CreatedAtRoute("GetUsuario", new { id = usuario.Id }, _mapper.Map<UsuarioDto>(usuario));
        }

        // PATCH: solo cambia los campos que se envían
        [HttpPatch("{id:int}")]
        public IActionResult ActualizarUsuarioParcial(int id, [FromBody] ActualizarUsuarioParcialDto usuarioParcialDto)
        {
            if (usuarioParcialDto == null)
            {
                return BadRequest(ModelState);
            }

            var usuario = _usuarioRepo.GetUsuario(id);

            if (usuario == null)
            {
                return NotFound("No se ha encontrado al usuario");
            }

            // Solo se bloquea si el email es distinto del suyo y ya lo tiene otro usuario.
            // Primero la comparación en memoria (barata) y después la consulta a la base de datos.
            if (usuarioParcialDto.Email != usuario.Email && _usuarioRepo.ExisteEmail(usuarioParcialDto.Email))
            {
                return BadRequest("El email ya existe, prueba con otro diferente");
            }

            if (!string.IsNullOrWhiteSpace(usuarioParcialDto.Nombre))
            {
                usuario.Nombre = usuarioParcialDto.Nombre;
            }

            if (!string.IsNullOrWhiteSpace(usuarioParcialDto.Email))
            {
                usuario.Email = usuarioParcialDto.Email;
            }

            if (!_usuarioRepo.ActualizarUsuario(usuario))
            {
                ModelState.AddModelError("", $"Algo salió mal actualizando el usuario {usuario.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult BorrarUsuario(int id)
        {
            var usuario = _usuarioRepo.GetUsuario(id);

            if (usuario == null)
            {
                return NotFound("No se ha encontrado al usuario");
            }

            // También cuentan los préstamos devueltos: siguen en la tabla apuntando al usuario
            // y la clave foránea impediría borrarlo
            if (_usuarioRepo.TienePrestamos(id))
            {
                return BadRequest("No se puede borrar un usuario que tiene préstamos registrados");
            }

            if (!_usuarioRepo.BorrarUsuario(usuario))
            {
                ModelState.AddModelError("", $"Algo salió mal borrando el usuario {usuario.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
