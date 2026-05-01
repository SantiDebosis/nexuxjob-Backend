using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using NexuxJob.API.DTOs.Candidato;
using NexuxJob.API.DTOs.Oferta;
using NexuxJob.API.Services.Interfaces;
using NexuxJob_Backend.Services.Interfaces;

namespace NexuxJob.API.Controllers
{
    [Authorize(Roles = "Candidato")]
    [ApiController]
    [Route("api/[controller]")]
    public class CandidatoController : ControllerBase
    {
        private readonly IOfertaService _ofertaService;
        private readonly IExamenService _examenService;

        public CandidatoController(IOfertaService ofertaService, IExamenService examenService)
        {
            _ofertaService = ofertaService;
            _examenService = examenService;
        }

        [HttpPost("aplicar")]
        public async Task<ActionResult<PostulacionResponseDto>> Aplicar(PostulacionRequestDto application)
        {
            // Extraemos el ID del usuario del Token JWT
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            // Aquí deberías obtener el CandidatoId real asociado a ese UsuarioId
            var resultado = await _examenService.ProcesarExamen(application, userId);
            return Ok(resultado);
        }

        [HttpGet("mis-postulaciones")]
        public async Task<ActionResult<IEnumerable<PostulacionResponseDto>>> GetMisPostulaciones()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Ok(await _examenService.GetPostulacionesPorUsuario(userId!));
        }
    }
}