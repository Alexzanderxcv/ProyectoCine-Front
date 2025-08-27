using FrontCine.Models.Form;
using System.Text;
using FrontCine.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FrontCine.Controllers
{
    public class FuncionController : Controller
    {

        private readonly HttpClient _http;

        public FuncionController(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient("MyWebApi"); // este nombre lo defines en Program.cs

        }

        [HttpGet]
        public async Task<IActionResult> AdminIndex(int pagina = 1, int tamanioPagina = 5)
        {
            var response = await _http.GetAsync("api/funcion/ListarFuncionesDisponibles");
            var json = await response.Content.ReadAsStringAsync();

            var funciones = JsonConvert.DeserializeObject<IEnumerable<FuncionDisponibleResponse>>(json) ?? Enumerable.Empty<FuncionDisponibleResponse>();

            var totalRegistros = funciones.Count();
            var totalPaginas = (int)Math.Ceiling((double)totalRegistros / tamanioPagina);

            var funcionesPaginadas = funciones
                .Skip((pagina - 1) * tamanioPagina)
                .Take(tamanioPagina);

            return View((funcionesPaginadas, pagina, totalPaginas));
        }


        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            ViewBag.Peliculas = await ObtenerPeliculas();
            ViewBag.Salas = await ObtenerSalas();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(InsertFuncionForm form)
        {
            var jsonContent = new StringContent(JsonConvert.SerializeObject(form), Encoding.UTF8, "application/json");
            var response = await _http.PostAsync("api/funcion/InsertarFuncion", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(); // 🧠 Captura el error del backend
                TempData["Error"] = $"❌ Error al registrar la función: {error}"; // ← te lo muestra en la vista

                ViewBag.Peliculas = await ObtenerPeliculas();
                ViewBag.Salas = await ObtenerSalas();
                return View(form);
            }

            TempData["Success"] = "✅ Función registrada correctamente.";
            return RedirectToAction("AdminIndex", "Funcion");
        }


        private async Task<IEnumerable<PeliculaResponse>> ObtenerPeliculas()
        {
            var res = await _http.GetAsync("api/pelicula/ListarPeliculas");
            var json = await res.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<PeliculaResponse>>(json) ?? Enumerable.Empty<PeliculaResponse>();
        }

        private async Task<IEnumerable<SalaResponse>> ObtenerSalas()
        {
            var res = await _http.GetAsync("api/sala/ListarSalas");
            var json = await res.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<SalaResponse>>(json) ?? Enumerable.Empty<SalaResponse>();
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var response = await _http.GetAsync($"api/funcion/ObtenerFuncionPorId/{id}");
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("AdminIndex");

            var json = await response.Content.ReadAsStringAsync();
            var funcion = JsonConvert.DeserializeObject<FuncionDisponibleResponse>(json);

            var form = new FuncionUpdateForm
            {
                IdFuncion = funcion.IdFuncion,
                IdPelicula = funcion.IdPelicula,
                IdSala = await ObtenerIdSalaPorNombre(funcion.NombreSala),
                FechaInicio = funcion.FechaInicio,
                PrecioEntrada = funcion.PrecioEntrada,
                Estado = funcion.Estado
            };

            ViewBag.Peliculas = await ObtenerPeliculas();
            ViewBag.Salas = await ObtenerSalas();
            TempData.Remove("Success"); // Evita mostrar bienvenida si viene de otra vista
            return View(form);

        }

        [HttpPost]
        public async Task<IActionResult> Editar(FuncionUpdateForm form)
        {
            var jsonContent = new StringContent(JsonConvert.SerializeObject(form), Encoding.UTF8, "application/json");
            var response = await _http.PutAsync("api/funcion/ActualizarFuncion", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "❌ Error al actualizar la función.";
                ViewBag.Peliculas = await ObtenerPeliculas();
                ViewBag.Salas = await ObtenerSalas();
                return View(form);
            }

            TempData["Success"] = "✅ Función actualizada correctamente.";
            return RedirectToAction("AdminIndex");
        }

        private async Task<int> ObtenerIdSalaPorNombre(string nombre)
        {
            var salas = await ObtenerSalas();
            return salas.FirstOrDefault(s => s.NombreSala == nombre)?.IdSala ?? 0;
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            var response = await _http.DeleteAsync($"api/funcion/EliminarFuncion/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "❌ No se pudo eliminar la función.";
            }
            else
            {
                TempData["Success"] = "✅ Función eliminada correctamente.";
            }

            return RedirectToAction("AdminIndex");
        }


    }
}
