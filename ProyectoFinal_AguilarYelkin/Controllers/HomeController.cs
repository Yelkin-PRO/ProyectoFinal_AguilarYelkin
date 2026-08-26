using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_AguilarYelkin.Data;

namespace ProyectoFinal_AguilarYelkin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Carreras = _context.Carreras.Count();
            ViewBag.Docentes = _context.Docentes.Count();
            ViewBag.Cursos = _context.Cursos.Count();
            ViewBag.Estudiantes = _context.Estudiantes.Count();
            ViewBag.Matriculas = _context.Matriculas.Count();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}