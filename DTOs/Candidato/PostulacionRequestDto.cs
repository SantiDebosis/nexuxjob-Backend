using NexuxJob.API.DTOs.Candidato;
using System.ComponentModel.DataAnnotations;

namespace NexuxJob.API.DTOs.Candidato
{
    public class PostulacionRequestDto
    {
        [Required]
        public int OfertaId { get; set; }

        [Required]
        [MinLength(5, ErrorMessage = "Debes completar las 5 preguntas del examen técnico.")]
        [MaxLength(5, ErrorMessage = "No puedes enviar más de 5 respuestas.")]
        public List<RespuestaCandidatoDto> Respuestas { get; set; } = new();
    }
}