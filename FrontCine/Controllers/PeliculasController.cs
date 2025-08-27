using FrontCine.Models.Form;
using System.Text;
using FrontCine.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FrontCine.Controllers
{
    public class PeliculasController : Controller
    {
        private readonly HttpClient _http;

        public PeliculasController(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient("MyWebApi"); // este nombre lo defines en Program.cs
        }

        private async Task<IEnumerable<PeliculaResponse>> ObtenerPeliculas()
        {
            try
            {
                var response = await _http.GetAsync("api/pelicula/ListarPeliculas");
                var content = await response.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<IEnumerable<PeliculaResponse>>(content);
                return data ?? Enumerable.Empty<PeliculaResponse>();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener las películas: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var peliculas = await ObtenerPeliculas();
            return View(peliculas);
        }
        [HttpGet]
        public async Task<IActionResult> AdminIndex(int pagina = 1, int tamanioPagina = 5)
        {
            var peliculas = await ObtenerPeliculas();
            var totalRegistros = peliculas.Count();
            var totalPaginas = (int)Math.Ceiling((double)totalRegistros / tamanioPagina);

            var peliculasPaginadas = peliculas
                .Skip((pagina - 1) * tamanioPagina)
                .Take(tamanioPagina);

            return View((peliculasPaginadas, pagina, totalPaginas));
        }



        // GET: Crear película
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        // POST: Crear película
        [HttpPost]
        public async Task<IActionResult> Crear(PeliculaInsertForm form)
        {
            if (!ModelState.IsValid)
                return View(form);

            // Validamos archivos
            if (form.Imagen == null || form.Trailer == null)
            {
                TempData["Error"] = "Debe seleccionar imagen y tráiler.";
                return View(form);
            }

            // Generar nombres únicos
            var imagenNombre = Guid.NewGuid().ToString() + Path.GetExtension(form.Imagen.FileName);
            var trailerNombre = Guid.NewGuid().ToString() + Path.GetExtension(form.Trailer.FileName);

            // Guardar físicamente
            var imgRuta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", imagenNombre);
            var trailerRuta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "trailer", trailerNombre);

            using (var stream = new FileStream(imgRuta, FileMode.Create))
            {
                await form.Imagen.CopyToAsync(stream);
            }

            using (var stream = new FileStream(trailerRuta, FileMode.Create))
            {
                await form.Trailer.CopyToAsync(stream);
            }

            // Armar JSON de inserción
            var peliculaRequest = new
            {
                form.Titulo,
                form.Descripcion,
                form.DuracionMinutos,
                form.Genero,
                form.ClasificacionEdad,
                form.Estado,
                ImagenUrl = imagenNombre,
                TrailerUrl = trailerNombre
            };

            var json = JsonConvert.SerializeObject(peliculaRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("api/pelicula/InsertarPelicula", content);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "❌ No se pudo registrar la película.";
                return View(form);
            }

            TempData["Success"] = "🎬 Película registrada correctamente.";
            return RedirectToAction("AdminIndex");
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var response = await _http.GetAsync($"api/pelicula/ObtenerPeliculaPorId/{id}");
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var json = await response.Content.ReadAsStringAsync();
            var pelicula = JsonConvert.DeserializeObject<PeliculaPorIdResponse>(json);

            var form = new PeliculaUpdateForm
            {
                IdPelicula = pelicula.IdPelicula,
                Titulo = pelicula.Titulo,
                Descripcion = pelicula.Descripcion,
                DuracionMinutos = pelicula.DuracionMinutos,
                Genero = pelicula.Genero,
                ClasificacionEdad = pelicula.ClasificacionEdad,
                Estado = pelicula.Estado,
                ImagenActual = pelicula.ImagenUrl,
                TrailerActual = pelicula.TrailerUrl
            };

            return View(form);
        }
        [HttpPost]
        public async Task<IActionResult> Editar(PeliculaUpdateForm form)
        {
            var imagenNombre = form.ImagenActual;
            var trailerNombre = form.TrailerActual;

            // Si subió una nueva imagen, la guardamos
            if (form.Imagen != null)
            {
                var ruta = Path.Combine("wwwroot/img", form.Imagen.FileName);
                using var stream = new FileStream(ruta, FileMode.Create);
                await form.Imagen.CopyToAsync(stream);
                imagenNombre = form.Imagen.FileName;
            }

            // Si subió un nuevo tráiler, lo guardamos
            if (form.Trailer != null)
            {
                var ruta = Path.Combine("wwwroot/trailer", form.Trailer.FileName);
                using var stream = new FileStream(ruta, FileMode.Create);
                await form.Trailer.CopyToAsync(stream);
                trailerNombre = form.Trailer.FileName;
            }

            // ✅ Aquí usamos los valores ya actualizados o los anteriores si no subió nuevos
            var request = new
            {
                form.IdPelicula,
                form.Titulo,
                form.Descripcion,
                form.DuracionMinutos,
                form.Genero,
                form.ClasificacionEdad,
                ImagenUrl = imagenNombre,      // ← esto ya trae nuevo o viejo
                TrailerUrl = trailerNombre,    // ← igual
                form.Estado
            };

            var jsonContent = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
            var response = await _http.PutAsync("api/pelicula/ActualizarPelicula", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = await response.Content.ReadAsStringAsync(); // 💡 Capturamos el error real del backend
                TempData["Error"] = $"❌ Error al actualizar la película: {errorMsg}";
                return View(form);
            }


            TempData["Success"] = "✅ Película actualizada correctamente.";
            return RedirectToAction("AdminIndex");
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            var response = await _http.DeleteAsync($"api/pelicula/EliminarPelicula/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "❌ Error al eliminar la película.";
                return RedirectToAction("AdminIndex");
            }

            TempData["Success"] = "✅ Película eliminada correctamente.";
            return RedirectToAction("AdminIndex");
        }


    }
}
