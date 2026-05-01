using NexuxJob.API.Models;

namespace NexuxJob.API.Repositories.Interfaces
{
    public interface ICandidatoRepository : IGenericRepository<Candidato>
    {
        // Ejemplo: Buscar por UsuarioId
        Task<Candidato?> GetByUsuarioIdAsync(int usuarioId);
    }
}