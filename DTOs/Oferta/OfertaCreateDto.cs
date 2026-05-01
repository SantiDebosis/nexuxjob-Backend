using NexuxJob.API.DTOs.Oferta;
using System.ComponentModel.DataAnnotations;

namespace NexuxJob.API.DTOs.Oferta
{
    public class OfertaCreateDto
    {
        [Required]
        public string Titulo { get; set; } = string.Empty;
        [Required]
        public string Descripcion { get; set; } = string.Empty;
        public string Modalidad { get; set; } = "Presencial";
        [Required]
        public DateTime FechaCaducidad { get; set; }

        [Required]
        [MinLength(5, ErrorMessage = "Debes cargar exactamente 5 preguntas técnicas.")]
        [MaxLength(5, ErrorMessage = "No puedes cargar más de 5 preguntas técnicas.")]
        public List<PreguntaTecnicaDto> Preguntas { get; set; } = new();
    }
}