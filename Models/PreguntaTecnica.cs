using System.ComponentModel.DataAnnotations;

namespace NexuxJob.API.Models
{
    public class PreguntaTecnica
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Enunciado { get; set; } = string.Empty;
        [Required]
        public string RespuestaCorrecta { get; set; } = string.Empty;

        public int OfertaId { get; set; }
        public Oferta Oferta { get; set; } = null!;
    }
}