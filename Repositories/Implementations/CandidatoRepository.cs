using NexuxJob.API.Data;
using NexuxJob.API.Models;
using NexuxJob.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace NexuxJob.API.Repositories.Implementations
{
    public class CandidatoRepository : GenericRepository<Candidato>, ICandidatoRepository
    {
        public CandidatoRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Candidato?> GetByUsuarioIdAsync(int usuarioId)
        {
            return await _context.Candidatos
                .Include(c => c.Usuario)
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);
        }
    }
}