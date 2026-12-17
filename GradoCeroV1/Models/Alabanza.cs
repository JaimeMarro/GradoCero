using System.ComponentModel.DataAnnotations;

namespace GradoCeroV1.Models
{
    public class Alabanza
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string Nombre { get; set; } = null!;
        [Required]
        [MaxLength(100, ErrorMessage = "El autor no puede exceder los 100 caracteres")]
        public string Autor { get; set; } = null!;
        [Required]
        public string Cuerpo { get; set; } = null!;
        public string? Modo { get; set; }
        public string? TonoBase { get; set; }
        [MaxLength(500, ErrorMessage = "El enlace no puede exceder los 500 caracteres")]
        public string? VideoUrl { get; set; }
        public int Puntuacion { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
