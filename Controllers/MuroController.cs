using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexuxJob.API.DTOs.Muro;
using NexuxJob.API.Services.Interfaces; // Asegúrate de incluir este using
using System.Security.Claims;

namespace NexuxJob.API.Controllers
{
    [Authorize] // Ambos roles pueden acceder
    [ApiController]
    [Route("api/[controller]")]
    public class MuroController : ControllerBase
    {
        private readonly IMuroService _muroService;

        public MuroController(IMuroService muroService)
        {
            _muroService = muroService;
        }

        [HttpPost("publicar")]
        public async Task<ActionResult<PostResponseDto>> CrearPost([FromForm] PostCreateDto postDto)
        {
            // Extraemos el ID del usuario autenticado desde el Token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();

            // Restricción 11.3: El servicio valida el peso del archivo (< 5MB)
            // Enviamos el DTO y el ID del usuario al servicio
            var post = await _muroService.CrearPost(postDto, int.Parse(userIdClaim));
            return Ok(post);
        }

        [HttpGet("feed")]
        public async Task<ActionResult<IEnumerable<PostResponseDto>>> GetFeed()
        {
            // RF-S01: Retorna el muro social con fotos/videos
            return Ok(await _muroService.GetFeedSocial());
        }

        [HttpPost("comentar")]
        public async Task<ActionResult> Comentar(ComentarioDto comentario)
        {
            // RF-S02: Agregar interacción a los posts
            await _muroService.AgregarComentario(comentario);
            return Ok();
        }
    }
}