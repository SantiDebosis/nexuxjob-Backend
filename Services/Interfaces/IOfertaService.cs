using NexuxJob.API.DTOs.Oferta;

public interface IOfertaService
{
    // Para Empresas
    Task CrearOferta(OfertaCreateDto dto); // RF-E02
    Task<IEnumerable<RankingDto>> GetRankingPorOferta(int ofertaId); // RF-E03
    Task ActualizarEstadoPostulacion(int postulacionId, string nuevoEstado); // RF-E04

    // Para Candidatos
    Task<IEnumerable<OfertaListaDto>> GetOfertasActivas(); // RF-C03 (Solo no vencidas)
}