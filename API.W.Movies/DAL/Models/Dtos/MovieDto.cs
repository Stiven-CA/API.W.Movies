using System.ComponentModel.DataAnnotations;

namespace API.W.Movies.DAL.Models.Dtos
{
    public class MovieDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Nombre { get; set; }

        public int Duracion { get; set; }

        [Required]
        [MaxLength(10)]
        public string Clasificacion { get; set; }

        public DateTime? FechaLanzamiento { get; set; }

        [MaxLength(50)]
        public string Genero { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}
