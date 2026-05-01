using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace NexuxJob.API.DTOs.Muro
{
    public class PostCreateDto
    {
        [Required]
        [MaxLength(500)]
        public string Contenido { get; set; } = string.Empty;
        public IFormFile? ArchivoMultimedia { get; set; }
    }
}