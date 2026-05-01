namespace NexuxJob.API.DTOs.Muro
{
    public class ComentarioDto
    {
        public string Autor { get; set; } = string.Empty;
        public string Texto { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}