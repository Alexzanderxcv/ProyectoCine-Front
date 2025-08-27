namespace FrontCine.Models.Form
{
    public class PeliculaInsertForm
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int DuracionMinutos { get; set; }
        public string Genero { get; set; } = string.Empty;
        public string ClasificacionEdad { get; set; } = string.Empty;

        public IFormFile? Imagen { get; set; }
        public IFormFile? Trailer { get; set; }

        public bool Estado { get; set; } = true;
    }
}
