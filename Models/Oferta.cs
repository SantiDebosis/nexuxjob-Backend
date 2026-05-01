using NexuxJob.API.Models;
using System.ComponentModel.DataAnnotations;

namespace NexuxJob.API.Models
{
    public class Oferta
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Titulo { get; set; } = string.Empty;
        [Required]
        public string Descripcion { get; set; } = string.Empty;
        public string Modalidad { get; set; } = "Remoto";
        public DateTime FechaPublicacion { get; set; } = DateTime.Now;
        [Required]
        public DateTime FechaCaducidad { get; set; }
        public bool Activa { get; set; } = true;

        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;

        // Se usa "Preguntas" para coincidir con el resto del código
        public List<PreguntaTecnica> Preguntas { get; set; } = new();
        public List<Postulacion> Postulaciones { get; set; } = new();
    }
}