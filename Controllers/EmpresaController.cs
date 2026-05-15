using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexuxJob.API.Models;
using NexuxJob.API.DTOs.Oferta;
using NexuxJob.API.Services.Interfaces;

namespace NexuxJob.API.Controllers
{
    [Authorize(Roles = Role.Empresa)]
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresaController : ControllerBase
    {
        private readonly IOfertaService _ofertaService;

        public EmpresaController(IOfertaService ofertaService)
        {
            _ofertaService = ofertaService;
        }

        [HttpPost("crear-oferta")]
        public async Task<ActionResult> CrearOferta(OfertaCreateDto ofertaDto)
        {
            // RF-E02: Valida la estructura y las 5 preguntas en el servicio
            await _ofertaService.CrearOferta(ofertaDto);
            return Ok(new { message = "Oferta publicada exitosamente" });
        }

        [HttpGet("ranking/{ofertaId}")]
        public async Task<ActionResult<IEnumerable<RankingDto>>> GetRanking(int ofertaId)
        {
            // RF-E03: Devuelve candidatos ordenados por NotaExamen
            var ranking = await _ofertaService.GetRankingPorOferta(ofertaId);
            return Ok(ranking);
        }

        [HttpPatch("cambiar-estado")]
        public async Task<ActionResult> ActualizarEstado(int postulacionId, string nuevoEstado)
        {
            // RF-E04: Permite cambiar a "Aceptado" o "Rechazado"
            await _ofertaService.ActualizarEstadoPostulacion(postulacionId, nuevoEstado);
            return Ok(new { message = "Estado actualizado" });
        }
    }
}