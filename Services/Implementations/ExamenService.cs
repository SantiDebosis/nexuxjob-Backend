using AutoMapper;
using NexuxJob.API.DTOs.Candidato;
using Microsoft.EntityFrameworkCore;
using NexuxJob.API.DTOs.Candidato;
using NexuxJob.API.Models;
using NexuxJob.API.Repositories.Interfaces;
using NexuxJob.API.Services.Interfaces;
using NexuxJob.API.Services.Interfaces;

namespace NexuxJob.API.Services.Implementations
{
    public class ExamenService : IExamenService
    {
        private readonly IGenericRepository<Postulacion> _postulacionRepo;
        private readonly IGenericRepository<Oferta> _ofertaRepo;
        private readonly IMapper _mapper;

        public ExamenService(IGenericRepository<Postulacion> postulacionRepo, IGenericRepository<Oferta> ofertaRepo, IMapper mapper)
        {
            _postulacionRepo = postulacionRepo;
            _ofertaRepo = ofertaRepo;
            _mapper = mapper;
        }

        public async Task<PostulacionResponseDto> ProcesarExamen(PostulacionRequestDto application, int candidatoId)
        {
            var oferta = await _ofertaRepo.GetFirstOrDefaultAsync(
                o => o.Id == application.OfertaId,
                include: q => q.Include(o => o.Preguntas)
            );

            if (oferta == null) throw new Exception("La oferta no existe.");

            int correctas = 0;
            foreach (var rCandidato in application.Respuestas)
            {
                var original = oferta.Preguntas.FirstOrDefault(p => p.Id == rCandidato.PreguntaId);
                if (original != null && original.RespuestaCorrecta.Trim().ToLower() == rCandidato.Respuesta.Trim().ToLower())
                {
                    correctas++;
                }
            }

            decimal notaFinal = oferta.Preguntas.Count > 0
                ? (decimal)((double)correctas / oferta.Preguntas.Count * 100)
                : 0;

            var nuevaPostulacion = new Postulacion
            {
                OfertaId = application.OfertaId,
                CandidatoId = candidatoId,
                NotaExamen = notaFinal,
                Estado = "En Revisión",
                FechaPostulacion = DateTime.Now,
                MensajeFeedback = notaFinal >= 60 ? "Aprobado" : "No alcanzó el mínimo"
            };

            await _postulacionRepo.AddAsync(nuevaPostulacion);
            return _mapper.Map<PostulacionResponseDto>(nuevaPostulacion);
        }

        public async Task<IEnumerable<PostulacionResponseDto>> GetPostulacionesPorUsuario(string userId)
        {
            var postulaciones = await _postulacionRepo.GetAllAsync(
                p => p.Candidato.Usuario.Id.ToString() == userId,
                include: q => q.Include(p => p.Oferta).ThenInclude(o => o.Empresa)
            );
            return _mapper.Map<IEnumerable<PostulacionResponseDto>>(postulaciones);
        }
    }
