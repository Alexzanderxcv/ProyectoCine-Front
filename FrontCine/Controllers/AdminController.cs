using Microsoft.AspNetCore.Mvc;

namespace FrontCine.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            var rol = HttpContext.Session.GetString("Rol");

            if (rol != "Admin")
            {
                TempData["Error"] = "Acceso denegado.";
                return RedirectToAction("Index", "Peliculas");
            }

            ViewBag.Nombre = HttpContext.Session.GetString("NombreUsuario");
            return View(); // Views/Admin/Dashboard.cshtml
        }

    }
}
