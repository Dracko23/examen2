using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiPortafolioMVC.Data;
using MiPortafolioMVC.Models;

namespace MiPortafolioMVC.Controllers
{

    public class ProyectosController : Controller
    {


        private DateTime EnsureUtc(DateTime? value)
        {
            if (!value.HasValue) return DateTime.UtcNow;
            var dt = value.Value;
            return dt.Kind == DateTimeKind.Utc ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Utc);
        }




        private readonly ApplicationDbContext _context;


        public ProyectosController(ApplicationDbContext context)
        {
            _context = context;
        }







        // GET: /Proyectos
        // GET: /Proyectos
        public async Task<IActionResult> Index()
        {
            var proyectos = await _context.Proyectos
                                .Where(p => p.Activo)
                                .Include(p => p.Categoria)              // cargar la categoría para mostrarla
                                .OrderByDescending(p => p.FechaCreacion)
                                .ToListAsync();

            return View(proyectos);
        }







        // GET: /Proyectos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var proyecto = await _context.Proyectos
                                .Include(p => p.Categoria)
                                .FirstOrDefaultAsync(p => p.ProyectoId == id);

            if (proyecto == null) return NotFound();

            return View(proyecto);
        }


        // GET: /Proyectos/Create
        public IActionResult Create()

        {
            ViewBag.Categorias = new SelectList(_context.Categorias.OrderBy(c => c.Nombre), "CategoriaId", "Nombre");

            return View();
        }

        // POST: /Proyectos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProyectoId,Titulo,Descripcion,Tecnologias,UrlImagen,UrlDemo,UrlGithub,FechaCreacion,Activo")] Proyecto proyecto)
        {
            if (ModelState.IsValid)
            {
                // Si no se pasó fecha, usar ahora en UTC; si pasó, convertir a UTC
                proyecto.FechaCreacion = EnsureUtc(proyecto.FechaCreacion);

                // asegurar estado activo al crear
                proyecto.Activo = true;

                _context.Add(proyecto);
                await _context.SaveChangesAsync();

                TempData["Success"] = "¡Proyecto creado exitosamente!";
                return RedirectToAction(nameof(Index));
            }
            return View(proyecto);
        }

        // GET: /ProyectosBuscar
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var proyecto = await _context.Proyectos.FindAsync(id);
            if (proyecto == null) return NotFound();



            ViewBag.Categorias = new SelectList(_context.Categorias.OrderBy(c => c.Nombre), "CategoriaId", "Nombre");


            return View(proyecto);
        }

        // POST: /Proyectos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProyectoId,Titulo,Descripcion,Tecnologias,UrlImagen,UrlDemo,UrlGithub,FechaCreacion,Activo")] Proyecto proyecto)
        {
            if (id != proyecto.ProyectoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    
                    if (proyecto.FechaCreacion.HasValue)
                    {
                        proyecto.FechaCreacion = EnsureUtc(proyecto.FechaCreacion);
                    }

                    _context.Update(proyecto);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "¡Proyecto actualizado exitosamente!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProyectoExists(proyecto.ProyectoId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(proyecto);
        }

        // GET: /Proyectos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var proyecto = await _context.Proyectos.FirstOrDefaultAsync(m => m.ProyectoId == id);
            if (proyecto == null) return NotFound();

            return View(proyecto);
        }

        // POST: /Proyectos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proyecto = await _context.Proyectos.FindAsync(id);
            if (proyecto != null)
            {
                _context.Proyectos.Remove(proyecto);
                await _context.SaveChangesAsync();

                TempData["Success"] = "¡Proyecto eliminado exitosamente!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ProyectoExists(int id)
        {
            return _context.Proyectos.Any(e => e.ProyectoId == id);
        }
    }
}
