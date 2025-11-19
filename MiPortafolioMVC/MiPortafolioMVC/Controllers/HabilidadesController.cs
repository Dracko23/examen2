using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiPortafolioMVC.Data;
using MiPortafolioMVC.Models;

namespace MiPortafolioMVC.Controllers
{
    public class HabilidadesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HabilidadesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Habilidades
        public async Task<IActionResult> Index()
        {
            var habilidades = await _context.Habilidades
                .OrderByDescending(h => h.Nivel)
                .ThenBy(h => h.Categoria)
                .ToListAsync();

            return View(habilidades);
        }

        // GET: Habilidades/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var habilidad = await _context.Habilidades
                .FirstOrDefaultAsync(h => h.HabilidadId == id);

            if (habilidad == null) return NotFound();

            return View(habilidad);
        }

        // GET: Habilidades/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Habilidades/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("HabilidadId,Nombre,Nivel,Categoria")] Habilidad habilidad)
        {
            if (ModelState.IsValid)
            {
                _context.Add(habilidad);
                await _context.SaveChangesAsync();
                TempData["Success"] = "¡Habilidad creada correctamente!";
                return RedirectToAction(nameof(Index));
            }

            if (_context.Habilidades.Any(h => h.Nombre.ToLower() == habilidad.Nombre.ToLower()))
            {
                ModelState.AddModelError("Nombre", "Ya existe una habilidad con ese nombre");
                return View(habilidad);
            }
            return View(habilidad);
        }

        // GET: Habilidades/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var habilidad = await _context.Habilidades.FindAsync(id);
            if (habilidad == null) return NotFound();

            return View(habilidad);
        }

        // POST: Habilidades/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("HabilidadId,Nombre,Nivel,Categoria")] Habilidad habilidad)
        {
            if (id != habilidad.HabilidadId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(habilidad);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "¡Habilidad actualizada correctamente!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HabilidadExists(habilidad.HabilidadId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(habilidad);
        }

        // GET: Habilidades/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var habilidad = await _context.Habilidades
                .FirstOrDefaultAsync(h => h.HabilidadId == id);
            if (habilidad == null) return NotFound();

            return View(habilidad);
        }

        // POST: Habilidades/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var habilidad = await _context.Habilidades.FindAsync(id);
            if (habilidad != null)
            {
                _context.Habilidades.Remove(habilidad);
                await _context.SaveChangesAsync();
                TempData["Success"] = "¡Habilidad eliminada!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool HabilidadExists(int id)
        {
            return _context.Habilidades.Any(e => e.HabilidadId == id);
        }
    }
}
