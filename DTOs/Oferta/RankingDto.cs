namespace NexuxJob.API.DTOs.Oferta
{
    public class RankingDto
    {
        public string CandidatoNombre { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public decimal NotaExamen { get; set; }
        public string EstadoPostulacion { get; set; } = string.Empty;
        public string CvUrl { get; set; } = string.Empty;
    }
}