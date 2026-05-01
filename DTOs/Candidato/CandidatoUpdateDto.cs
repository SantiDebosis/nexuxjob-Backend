using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace NexuxJob.API.DTOs.Candidato
{
    public class CandidatoUpdateDto
    {
        [MaxLength(100)]
        public string? Ubicacion { get; set; }

        [MaxLength(100)]
        public string? Especialidad { get; set; }

        [Url]
        public string? PortfolioUrl { get; set; }

        // RF-C01: Aquí recibimos el archivo físico de la foto
        public IFormFile? FotoArchivo { get; set; }

        // RF-C02: Aquí recibimos el archivo físico del CV en PDF
        public IFormFile? CvArchivo { get; set; }
    }
}