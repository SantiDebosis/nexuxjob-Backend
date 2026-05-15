using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NexuxJob.API.DTOs.Oferta;
using NexuxJob.API.Models;
using NexuxJob.API.Repositories.Interfaces;

namespace NexuxJob.API.Services.Implementations
{
    public class OfertaService : IOfertaService
    {
        private readonly IGenericRepository<Oferta> _ofertaRepo;
        private readonly IGenericRepository<Postulacion> _postulacionRepo;
        private readonly IMapper _mapper;

        public OfertaService(
            IGenericRepository<Oferta> ofertaRepo,
            IGenericRepository<Postulacion> postulacionRepo,
            IMapper mapper)
        {
            _ofertaRepo = ofertaRepo;
            _postulacionRepo = postulacionRepo;
            _mapper = mapper;
        }

        public async Task CrearOferta(OfertaCreateDto dto)
        {
            // RF-E02: Validamos que vengan exactamente 5 preguntas
            if (dto.Preguntas.Count != 5)
                throw new Exception("Debes incluir exactamente 5 preguntas técnicas.");

            var nuevaOferta = new Oferta
            {
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Modalidad = dto.Modalidad,
                FechaCaducidad = dto.FechaCaducidad,
                FechaPublicacion = DateTime.Now,
                Activa = true,
                // Mapeo manual de preguntas para asegurar que el ID de oferta se asocie luego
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
            // RF-E03: Corregido para usar la sintaxis de tu IGenericRepository
            // Usamos 'predicate' en lugar de 'filter' e 'include' para las relaciones
            var postulaciones = await _postulacionRepo.GetAllAsync(
                predicate: p => p.OfertaId == ofertaId,
                include: q => q.Include(p => p.Candidato).ThenInclude(c => c.Usuario)
            );

            // Ordenamos y mapeamos al DTO
            return postulaciones
                .OrderByDescending(p => p.NotaExamen)
                .Select(p => new RankingDto
                {
                    CandidatoNombre = p.Candidato.Usuario.Nombre, // Accedemos vía Usuario por tu modelo
                    NotaExamen = p.NotaExamen,
                    EstadoPostulacion = p.Estado,
                    Especialidad = p.Candidato.Especialidad ?? "N/A",
                    CvUrl = p.Candidato.CvPdfUrl ?? string.Empty
                });
        }

        public async Task<IEnumerable<OfertaListaDto>> GetOfertasActivas()
        {
            // RF-C03: Retorna solo ofertas vigentes
            var ofertas = await _ofertaRepo.GetAllAsync(
                predicate: o => o.Activa && o.FechaCaducidad > DateTime.Now,
                include: q => q.Include(o => o.Empresa)
            );

            return _mapper.Map<IEnumerable<OfertaListaDto>>(ofertas);
        }

        public async Task ActualizarEstadoPostulacion(int postulacionId, string nuevoEstado)
        {
            // RF-E04: Aceptar o Rechazar
            var postulacion = await _postulacionRepo.GetFirstOrDefaultAsync(p => p.Id == postulacionId);
            if (postulacion != null)
            {
                postulacion.Estado = nuevoEstado;
                await _postulacionRepo.UpdateAsync(postulacion);
            }
        }
    }
}