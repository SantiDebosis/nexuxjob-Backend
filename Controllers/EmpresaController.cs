using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexuxJob.API.DTOs.Oferta;

[Authorize(Roles = "Empresa")]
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
        // RF-E02: Valida título, descripción y las 5 preguntas
        await _ofertaService.CrearOferta(ofertaDto);
        return Ok(new { message = "Oferta publicada exitosamente" });
    }

    [HttpGet("ranking/{ofertaId}")]
    public async Task<ActionResult<IEnumerable<RankingDto>>> GetRanking(int ofertaId)
    {
        // RF-E03: Devuelve aplicantes ordenados por nota
        var ranking = await _ofertaService.GetRankingPorOferta(ofertaId);
        return Ok(ranking);
    }

    [HttpPatch("cambiar-estado")]
    public async Task<ActionResult> ActualizarEstado(int postulacionId, string nuevoEstado)
    {
        // RF-E04: Aceptar o Rechazar candidato
        await _ofertaService.ActualizarEstadoPostulacion(postulacionId, nuevoEstado);
        return Ok();
    }
}