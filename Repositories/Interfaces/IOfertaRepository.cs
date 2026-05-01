using NexuxJob.API.Models;

namespace NexuxJob.API.Repositories.Interfaces
{
    public interface IOfertaRepository : IGenericRepository<Oferta>
    {
        Task<IEnumerable<Oferta>> GetOfertasConEmpresaAsync();
    }
}