using System.ComponentModel.DataAnnotations;

namespace API.W.Movies.DAL.Models
{
    public class Movie : AuditBase
    {
        [Required(ErrorMessage = "El nombre de la película es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El máximo de caracteres es de 200.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La duración es obligatoria.")]
        public int Duracion { get; set; } // en minutos

        [Required(ErrorMessage = "La clasificación es obligatoria.")]
        [MaxLength(10)]
        public string Clasificacion { get; set; }

        public DateTime? FechaLanzamiento { get; set; }

        [MaxLength(50)]
        public string Genero { get; set; }
    }
}
