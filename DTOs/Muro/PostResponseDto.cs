using NexuxJob.API.DTOs.Muro;

namespace NexuxJob.API.DTOs.Muro
{
    public class PostResponseDto
    {
        public int Id { get; set; }
        public string AutorNombre { get; set; } = string.Empty;
        public string AutorRol { get; set; } = string.Empty;
        public string Contenido { get; set; } = string.Empty;
        public string? UrlMultimedia { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public List<ComentarioDto> Comentarios { get; set; } = new();
    }
}