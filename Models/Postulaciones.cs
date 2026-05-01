using NexuxJob.API.Models;
using System.ComponentModel.DataAnnotations;

namespace NexuxJob.API.Models
{
    public class Postulacion
    {
        [Key]
        public int Id { get; set; }
        public decimal NotaExamen { get; set; }
        public string Estado { get; set; } = "En Revisión";
        public DateTime FechaPostulacion { get; set; } = DateTime.Now;
        public string? MensajeFeedback { get; set; }

        public int CandidatoId { get; set; }
        public Candidato Candidato { get; set; } = null!;

        public int OfertaId { get; set; }
        public Oferta Oferta { get; set; } = null!;
    }
}