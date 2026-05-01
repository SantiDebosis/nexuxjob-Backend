namespace NexuxJob.API.DTOs.Candidato
{
    public class CandidatoPerfilDto
    {
        public string? Ubicacion { get; set; }
        public string? Especialidad { get; set; }
        public string? PortfolioUrl { get; set; }
        public string? FotoUrl { get; set; } // URL para el <img> de React
        public string? CvPdfUrl { get; set; } // Link para descargar/ver PDF
    }
}