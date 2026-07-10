using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AguilarYelkin.Data;
using ProyectoFinal_AguilarYelkin.Models;

namespace ProyectoFinal_AguilarYelkin.Controllers
{
    public class CursosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CursosController(ApplicationDbContext context)
        {
            _context = context;
        }

        //=========================
        // INDEX
        //=========================
        public async Task<IActionResult> Index()
        {
            var cursos = await _context.Cursos
                .Include(c => c.Carrera)
                .Include(c => c.Docente)
                .ToListAsync();

            return View(cursos);
        }

        //=========================
        // DETAILS
        //=========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var curso = await _context.Cursos
                .Include(c => c.Carrera)
                .Include(c => c.Docente)
                .FirstOrDefaultAsync(c => c.IdCurso == id);

            if (curso == null)
                return NotFound();

            return View(curso);
        }

        //=========================
        // CREATE
        //=========================
        public IActionResult Create()
        {
            CargarCombos();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Curso curso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(curso);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            CargarCombos(curso.IdCarrera, curso.IdDocente);

            return View(curso);
        }

        //=========================
        // EDIT
        //=========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var curso = await _context.Cursos.FindAsync(id);

            if (curso == null)
                return NotFound();

            CargarCombos(curso.IdCarrera, curso.IdDocente);

            return View(curso);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Curso curso)
        {
            if (id != curso.IdCurso)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(curso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CursoExists(curso.IdCurso))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            CargarCombos(curso.IdCarrera, curso.IdDocente);

            return View(curso);
        }

        //=========================
        // DELETE
        //=========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var curso = await _context.Cursos
                .Include(c => c.Carrera)
                .Include(c => c.Docente)
                .FirstOrDefaultAsync(c => c.IdCurso == id);

            if (curso == null)
                return NotFound();

            return View(curso);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var curso = await _context.Cursos.FindAsync(id);

            if (curso != null)
            {
                _context.Cursos.Remove(curso);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        //=========================
        // MÉTODOS PRIVADOS
        //=========================

        private void CargarCombos(object? carreraSeleccionada = null, object? docenteSeleccionado = null)
        {
            ViewBag.Carreras = new SelectList(
                _context.Carreras,
                "IdCarrera",
                "Nombre",
                carreraSeleccionada);

            ViewBag.Docentes = new SelectList(
                _context.Docentes,
                "IdDocente",
                "Nombre",
                docenteSeleccionado);
        }

        private bool CursoExists(int id)
        {
            return _context.Cursos.Any(c => c.IdCurso == id);
        }
    }
}