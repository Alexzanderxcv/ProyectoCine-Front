using FrontCine.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FrontCine.Controllers
{
    public class ReporteController : Controller
    {
        private readonly HttpClient _http;

        public ReporteController(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient("MyWebApi");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var response = await _http.GetAsync("api/reporte/ObtenerReporteVentas");
            var json = await response.Content.ReadAsStringAsync();

            var data = JsonConvert.DeserializeObject<IEnumerable<VentaReporteResponse>>(json);
            return View(data);
        }
    }
}
