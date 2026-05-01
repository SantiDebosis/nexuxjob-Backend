using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexuxJob.API.DTOs.Muro;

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
        // Restricción 11.3: El servicio valida el peso del archivo (< 5MB)
        var post = await _muroService.CrearPost(postDto);
        return Ok(post);
    }

    [HttpGet("feed")]
    public async Task<ActionResult<IEnumerable<PostResponseDto>>> GetFeed()
    {
        return Ok(await _muroService.GetFeedSocial());
    }

    [HttpPost("comentar")]
    public async Task<ActionResult> Comentar(ComentarioDto comentario)
    {
        await _muroService.AgregarComentario(comentario);
        return Ok();
    }
}