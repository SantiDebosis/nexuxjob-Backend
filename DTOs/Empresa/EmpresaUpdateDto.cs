using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace NexuxJob.API.DTOs.Empresa
{
    public class EmpresaUpdateDto
    {
        [Required]
        public string NombreEmpresa { get; set; } = string.Empty;
        public string? Ubicacion { get; set; }
        public string? Descripcion { get; set; }

        // Archivo físico del logo (validar < 5MB en Service)
        public IFormFile? LogoArchivo { get; set; }
    }
}