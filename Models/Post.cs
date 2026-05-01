using System.ComponentModel.DataAnnotations;

namespace NexuxJob.API.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(500)]
        public string Contenido { get; set; } = string.Empty;
        public string? UrlMultimedia { get; set; }
        public DateTime FechaPublicacion { get; set; } = DateTime.Now;

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;
    }
}