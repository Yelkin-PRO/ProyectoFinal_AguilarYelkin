using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_AguilarYelkin.Models;
using System.Diagnostics;

namespace ProyectoFinal_AguilarYelkin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Página principal
        public IActionResult Index()
        {
            ViewData["Title"] = "Inicio";
            return View();
        }

        // Página de error
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}