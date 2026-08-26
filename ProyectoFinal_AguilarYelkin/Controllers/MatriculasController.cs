using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AguilarYelkin.Data;
using ProyectoFinal_AguilarYelkin.Models;

namespace ProyectoFinal_AguilarYelkin.Controllers
{
    [Authorize]
    public class MatriculasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MatriculasController(ApplicationDbContext context)
        {
            _context = context;
        }

        //==========================
        // LISTA
        //==========================
        public async Task<IActionResult> Index()
        {
            var matriculas = _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso);

            return View(await matriculas.ToListAsync());
        }

        //==========================
        // DETAILS
        //==========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var matricula = await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(
                    m => m.IdMatricula == id);

            if (matricula == null)
                return NotFound();

            return View(matricula);
        }

        //==========================
        // CREATE
        //==========================

        [Authorize(Roles = "Administrador")]
        public IActionResult Create()
        {
            CargarCombos();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create(
            Matricula matricula)
        {
            if (ModelState.IsValid)
            {
                _context.Add(matricula);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            CargarCombos();

            return View(matricula);
        }

        //==========================
        // EDIT
        //==========================

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var matricula =
                await _context.Matriculas.FindAsync(id);

            if (matricula == null)
                return NotFound();

            CargarCombos();

            return View(matricula);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(
            int id,
            Matricula matricula)
        {
            if (id != matricula.IdMatricula)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(matricula);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            CargarCombos();

            return View(matricula);
        }

        //==========================
        // DELETE
        //==========================

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var matricula = await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(
                    m => m.IdMatricula == id);

            if (matricula == null)
                return NotFound();

            return View(matricula);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(
            int id)
        {
            var matricula =
                await _context.Matriculas.FindAsync(id);

            if (matricula != null)
            {
                _context.Matriculas.Remove(matricula);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        //==========================
        // METODOS PRIVADOS
        //==========================
        private void CargarCombos()
        {
            ViewBag.Estudiantes = new SelectList(
                _context.Estudiantes,
                "IdEstudiante",
                "Nombre");

            ViewBag.Cursos = new SelectList(
                _context.Cursos,
                "IdCurso",
                "Nombre");
        }
    }
}