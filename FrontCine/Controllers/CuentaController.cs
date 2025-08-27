using FrontCine.Models.Form;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using FrontCine.Models.Response;

namespace FrontCine.Controllers
{
    public class CuentaController : Controller
    {
        private readonly HttpClient _http;

        public CuentaController(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient("MyWebApi");
        }

        // GET: Iniciar Sesión
        [HttpGet]
        public IActionResult IniciarSesion()
        {
            return View();
        }

        // POST: Iniciar Sesión

        [HttpPost]
        public async Task<IActionResult> IniciarSesion(UsuarioLoginForm form)
        {
            HttpContext.Session.Clear(); 
            var jsonContent = new StringContent(JsonConvert.SerializeObject(form), Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("api/usuario/IniciarSesion", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Correo o clave incorrectos";
                return View(form);
            }

            var json = await response.Content.ReadAsStringAsync();
            var usuario = JsonConvert.DeserializeObject<UsuarioResponse>(json);

            // Guardar en sesión
            HttpContext.Session.SetInt32("IdUsuario", usuario.IdUsuario);
            HttpContext.Session.SetString("NombreUsuario", usuario.NombreCompleto);
            HttpContext.Session.SetString("Rol", usuario.Rol); 

            TempData["Bienvenida"] = $"¡Bienvenido {usuario.NombreCompleto}!";

            // Redirección según rol
            if (usuario.Rol == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin"); 
            }
            else
            {
                return RedirectToAction("Index", "Peliculas");
            }
        }

        // Cerrar sesión
        [HttpGet]
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("IniciarSesion");
        }
        [HttpGet]
        public IActionResult Registrar()
        {
            TempData["Success"] = null; 
            HttpContext.Session.Clear();
            return View();
        }

        // POST: Registrar
        [HttpPost]
        public async Task<IActionResult> Registrar(UsuarioRegisterForm form)
        {
            var request = new
            {
                NombreCompleto = form.NombreCompleto,
                Correo = form.Correo,
                Clave = form.Clave,
                IdRol = 1 // Rol "Cliente"
            };

            var jsonContent = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("api/usuario/CreateUsuario", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = await response.Content.ReadAsStringAsync();
                TempData["Error"] = errorMsg;
                return View(form);
            }

            TempData["Success"] = "✅ Registro exitoso. Ahora puedes iniciar sesión.";
            return RedirectToAction("IniciarSesion");
        }
    }
}
