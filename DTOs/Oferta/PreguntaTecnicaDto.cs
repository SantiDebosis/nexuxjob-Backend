namespace NexuxJob.API.DTOs.Oferta
{
    public class PreguntaTecnicaDto
    {
        public int? Id { get; set; } // Opcional para creación
        public string Enunciado { get; set; } = string.Empty;
        public string RespuestaCorrecta { get; set; } = string.Empty;
    }
}