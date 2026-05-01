using System.ComponentModel.DataAnnotations;

namespace NexuxJob.API.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string Apellido { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = string.Empty; // "Candidato", "Empresa", "Admin"

        // Relación con el muro social
        public List<Post> Posts { get; set; } = new();
    }
}