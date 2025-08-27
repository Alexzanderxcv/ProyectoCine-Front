namespace FrontCine.Models.Response
{
    public class PeliculaResponse
    {
        public int IdPelicula { get; set; }
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public int DuracionMinutos { get; set; }
        public string? Genero { get; set; }
        public string? ClasificacionEdad { get; set; }
        public string? ImagenUrl { get; set; }
        public string? TrailerUrl { get; set; }
        public bool Estado { get; set; }
    }
}
