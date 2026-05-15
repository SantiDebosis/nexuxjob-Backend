using NexuxJob.API.DTOs.Candidato;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NexuxJob.API.Services.Interfaces
{
    public interface IExamenService
    {
        // Procesa las 5 preguntas y devuelve la nota al instante (RF-C05)
        Task<PostulacionResponseDto> ProcesarExamen(PostulacionRequestDto application, int candidatoId);

        // Obtiene el historial para el candidato (RF-C06)
        Task<IEnumerable<PostulacionResponseDto>> GetPostulacionesPorUsuario(string userId);
    }
}