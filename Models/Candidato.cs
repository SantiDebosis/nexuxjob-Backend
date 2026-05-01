using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexuxJob.API.Models
{
    public class Candidato
    {
        [Key]
        public int Id { get; set; }
        public string? Ubicacion { get; set; }
        public string? Especialidad { get; set; }
        public string? PortfolioUrl { get; set; }
        public string? CvPdfUrl { get; set; } // RF-C02
        public string? FotoUrl { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public List<Postulacion> Postulaciones { get; set; } = new();
    }
}