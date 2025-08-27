namespace FrontCine.Models.Form
{
    public class PeliculaUpdateForm
    {
        public int IdPelicula { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public int DuracionMinutos { get; set; }

        public string Genero { get; set; } = string.Empty;

        public string ClasificacionEdad { get; set; } = string.Empty;

        public IFormFile? Imagen { get; set; }  // puede ser null si no se cambia

        public IFormFile? Trailer { get; set; } // puede ser null si no se cambia

        public bool Estado { get; set; }

        public string? ImagenActual { get; set; } // para mostrar la imagen anterior
        public string? TrailerActual { get; set; } // para mostrar el trailer anterior
    }
}
