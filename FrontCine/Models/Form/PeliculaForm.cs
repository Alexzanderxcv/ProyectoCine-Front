using System.ComponentModel.DataAnnotations;

namespace FrontCine.Models.Form
{
    public class PeliculaForm
    {
        public int? IdPelicula { get; set; } // null si es creación

        [Required]
        public string? Titulo { get; set; }

        [Required]
        public string? Descripcion { get; set; }

        [Display(Name = "Duración (min)")]
        public int DuracionMinutos { get; set; }

        [Required]
        public string? Genero { get; set; }

        [Required]
        [Display(Name = "Clasificación Edad")]
        public string? ClasificacionEdad { get; set; }

        [Display(Name = "URL de Imagen")]
        public string? ImagenUrl { get; set; }

        [Display(Name = "URL de Trailer")]
        public string? TrailerUrl { get; set; }

        public bool Estado { get; set; } = true;
    }
}
