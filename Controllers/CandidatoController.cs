using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using NexuxJob.API.Models;
using NexuxJob.API.DTOs.Candidato;
using NexuxJob.API.DTOs.Oferta;
using NexuxJob.API.Services.Interfaces;

namespace NexuxJob.API.Controllers
{
    [Authorize(Roles = Role.Candidato)]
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

        [HttpGet("ofertas")]
        public async Task<ActionResult<IEnumerable<OfertaListaDto>>> GetOfertasActivas()
        {
            return Ok(await _ofertaService.GetOfertasActivas());
        }

        [HttpPost("aplicar")]
        public async Task<ActionResult<PostulacionResponseDto>> Aplicar(PostulacionRequestDto application)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();

            // RNF-02: El servidor procesa el examen y calcula la nota
            var resultado = await _examenService.ProcesarExamen(application, int.Parse(userIdClaim));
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