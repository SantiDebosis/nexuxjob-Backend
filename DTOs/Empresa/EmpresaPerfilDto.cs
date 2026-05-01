namespace NexuxJob.API.DTOs.Empresa
{
    public class EmpresaPerfilDto
    {
        public string NombreEmpresa { get; set; } = string.Empty;
        public string? Ubicacion { get; set; }
        public string? Descripcion { get; set; }
        public string? LogoUrl { get; set; } // URL de la imagen guardada
    }
}