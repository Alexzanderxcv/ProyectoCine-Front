using System.Text;
using FrontCine.Models.Form;
using FrontCine.Models.Request;
using FrontCine.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;

namespace FrontCine.Controllers
{
    public class CompraController : Controller
    {
        private readonly HttpClient _http;

        public CompraController(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient("MyWebApi");
        }

        public async Task<IActionResult> Comprar(int id)
        {
            // Validar que el usuario esté logueado (opcional, por ahora comentado)
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario == null)
            {
              return RedirectToAction("IniciarSesion", "Cuenta");
            }

            var pelicula = await ObtenerPeliculaPorId(id);
            if (pelicula == null)
                return NotFound("Película no encontrada.");

            var funciones = await BuscarFuncionesPorIdPelicula(id); // 

            return View(funciones);
        }

        private async Task<IEnumerable<FuncionDisponibleResponse>> BuscarFuncionesPorIdPelicula(int idPelicula)
        {
            var queryParams = new Dictionary<string, string?>
        {
            { "IdPelicula", idPelicula.ToString() }
        };

            var endpoint = QueryHelpers.AddQueryString("api/funcion/ListarFuncionesDisponibles", queryParams);

            var response = await _http.GetAsync(endpoint);
            var json = await response.Content.ReadAsStringAsync();

            var funciones = JsonConvert.DeserializeObject<IEnumerable<FuncionDisponibleResponse>>(json);
            return funciones ?? Enumerable.Empty<FuncionDisponibleResponse>();
        }

        private async Task<PeliculaPorIdResponse?> ObtenerPeliculaPorId(int id)
        {
            var endpoint = $"api/pelicula/ObtenerPeliculaPorId/{id}";
            var response = await _http.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<PeliculaPorIdResponse>(json);
        }
        private async Task<FuncionDisponibleResponse?> ObtenerFuncionPorId(int idFuncion)
        {
            var endpoint = $"api/funcion/ObtenerFuncionPorId/{idFuncion}";
            var response = await _http.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<FuncionDisponibleResponse>(json);
        }

        public async Task<IActionResult> Confirmar(int idFuncion)
        {
            var funcion = await ObtenerFuncionPorId(idFuncion);

            if (funcion == null)
                return NotFound("Función no encontrada");

            var modelo = new ConfirmarCompraForm
            {
                IdFuncion = funcion.IdFuncion,
                Titulo = funcion.Titulo,
                NombreSala = funcion.NombreSala,
                FechaInicio = funcion.FechaInicio,
                PrecioEntrada = funcion.PrecioEntrada,
                Cantidad = 1 // Valor por defecto
            };

            return View(modelo);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmarCompra(ConfirmarCompraForm form)
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario == null)
            {
                TempData["Error"] = "Debes iniciar sesión para completar la compra.";
                return RedirectToAction("IniciarSesion", "Cuenta");
            }

            // Construir el request
            var request = new InsertarCompraRequest
            {
                IdUsuario = idUsuario.Value,
                Total = form.PrecioEntrada * form.Cantidad,
                Detalles = new List<DetalleCompraRequest>
        {
            new DetalleCompraRequest
            {
                IdFuncion = form.IdFuncion,
                Cantidad = form.Cantidad,
                Subtotal = form.PrecioEntrada * form.Cantidad
            }
        }
            };

            var jsonContent = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("api/compra/InsertarCompra", jsonContent);
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Ocurrió un error al procesar la compra.";
                return RedirectToAction("Comprar", new { id = form.IdFuncion });
            }

            var json = await response.Content.ReadAsStringAsync();
            var compraObj = JsonConvert.DeserializeObject<CompraIdResponse>(json);
            var compraId = compraObj.IdCompra;

            return RedirectToAction("Detalle", new { id = compraId });


        }

        public async Task<IActionResult> Detalle(int id)
        {
            var response = await _http.GetAsync($"api/compra/detalle/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound("No se encontró la compra.");

            var json = await response.Content.ReadAsStringAsync();
            var detalle = JsonConvert.DeserializeObject<CompraDetalleResponse>(json);

            return View(detalle);
        }


    }

}
