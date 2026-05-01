using NexuxJob.API.DTOs.Oferta;
using NexuxJob.API.Models;
using NexuxJob.API.Services.Interfaces;

public class OfertaService : IOfertaService
{
    private readonly IGenericRepository<Oferta> _ofertaRepo;
    private readonly IGenericRepository<Postulacion> _postulacionRepo;

    public OfertaService(IGenericRepository<Oferta> ofertaRepo, IGenericRepository<Postulacion> postulacionRepo)
    {
        _ofertaRepo = ofertaRepo;
        _postulacionRepo = postulacionRepo;
    }

    public async Task CrearOferta(OfertaCreateDto dto)
    {
        // RF-E02: Validamos que vengan exactamente 5 preguntas
        if (dto.Preguntas.Count != 5) throw new Exception("Debes incluir 5 preguntas técnicas.");

        var nuevaOferta = new Oferta
        {
            Titulo = dto.Titulo,
            FechaCaducidad = dto.FechaCaducidad,
            Preguntas = dto.Preguntas.Select(p => new PreguntaTecnica
            {
                Enunciado = p.Enunciado,
                RespuestaCorrecta = p.RespuestaCorrecta
            }).ToList()
        };

        await _ofertaRepo.AddAsync(nuevaOferta);
    }

    public async Task<IEnumerable<RankingDto>> GetRankingPorOferta(int ofertaId)
    {
        // RF-E03: Ranking filtrado por puntuación (Descendente)
        var postulaciones = await _postulacionRepo.GetAllAsync(
            filter: p => p.OfertaId == ofertaId,
            orderBy: q => q.OrderByDescending(p => p.NotaExamen),
            includeProperties: "Candidato"
        );

        return postulaciones.Select(p => new RankingDto
        {
            NombreCandidato = p.Candidato.Nombre,
            Nota = p.NotaExamen,
            Estado = p.Estado
        });
    }
}