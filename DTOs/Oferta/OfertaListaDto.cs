namespace NexuxJob.API.DTOs.Oferta
{
    public class OfertaListaDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string NombreEmpresa { get; set; } = string.Empty;
        public string Modalidad { get; set; } = string.Empty;
        public DateTime FechaCaducidad { get; set; }
    }
}