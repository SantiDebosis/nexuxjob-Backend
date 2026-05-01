using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexuxJob.API.Models
{
    public class Empresa
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string NombreEmpresa { get; set; } = string.Empty;
        public string? Ubicacion { get; set; }
        public string? Descripcion { get; set; }
        public string? LogoUrl { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public List<Oferta> Ofertas { get; set; } = new();
    }
}