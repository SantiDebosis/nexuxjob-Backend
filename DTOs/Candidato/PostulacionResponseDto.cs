namespace NexuxJob.API.DTOs.Candidato
{
    public class PostulacionResponseDto
    {
        public int Id { get; set; }
        public string TituloOferta { get; set; } = string.Empty;
        public decimal NotaObtenida { get; set; } // Mapeado desde NotaExamen del modelo
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaPostulacion { get; set; }
        public string MensajeFeedback { get; set; } = string.Empty;
    }
}