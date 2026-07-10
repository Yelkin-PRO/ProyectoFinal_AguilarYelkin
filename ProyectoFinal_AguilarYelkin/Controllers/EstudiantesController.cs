using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AguilarYelkin.Data;
using ProyectoFinal_AguilarYelkin.Models;

namespace ProyectoFinal_AguilarYelkin.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EstudiantesController(ApplicationDbContext context)
        {
            _context = context;
        }

        //==============================
        // LISTA
        //==============================
        public async Task<IActionResult> Index()
        {
            var estudiantes = _context.Estudiantes
                .Include(e => e.Carrera);

            return View(await estudiantes.ToListAsync());
        }

        //==============================
        // DETALLE
        //==============================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var estudiante = await _context.Estudiantes
                .Include(e => e.Carrera)
                .FirstOrDefaultAsync(e => e.IdEstudiante == id);

            if (estudiante == null)
                return NotFound();

            return View(estudiante);
        }

        //==============================
        // CREATE
        //==============================
        public IActionResult Create()
        {
            CargarCarreras();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Estudiante estudiante)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estudiante);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            CargarCarreras(estudiante.IdCarrera);

            return View(estudiante);
        }

        //==============================
        // EDIT
        //==============================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var estudiante = await _context.Estudiantes.FindAsync(id);

            if (estudiante == null)
                return NotFound();

            CargarCarreras(estudiante.IdCarrera);

            return View(estudiante);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Estudiante estudiante)
        {
            if (id != estudiante.IdEstudiante)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estudiante);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstudianteExists(estudiante.IdEstudiante))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            CargarCarreras(estudiante.IdCarrera);

            return View(estudiante);
        }

        //==============================
        // DELETE
        //==============================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var estudiante = await _context.Estudiantes
                .Include(e => e.Carrera)
                .FirstOrDefaultAsync(e => e.IdEstudiante == id);

            if (estudiante == null)
                return NotFound();

            return View(estudiante);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);

            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        //==============================
        // MÉTODOS PRIVADOS
        //==============================

        private void CargarCarreras(object? seleccionado = null)
        {
            ViewBag.Carreras = new SelectList(
                _context.Carreras,
                "IdCarrera",
                "Nombre",
                seleccionado);
        }

        private bool EstudianteExists(int id)
        {
            return _context.Estudiantes.Any(e => e.IdEstudiante == id);
        }
    }
}