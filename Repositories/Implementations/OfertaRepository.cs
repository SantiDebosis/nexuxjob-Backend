using NexuxJob.API.Data;
using NexuxJob.API.Models;
using NexuxJob.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace NexuxJob.API.Repositories.Implementations
{
    public class OfertaRepository : GenericRepository<Oferta>, IOfertaRepository
    {
        public OfertaRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Oferta>> GetOfertasConEmpresaAsync()
        {
            return await _context.Ofertas
                .Include(o => o.Empresa)
                .Where(o => o.Activa)
                .ToListAsync();
        }
    }
}