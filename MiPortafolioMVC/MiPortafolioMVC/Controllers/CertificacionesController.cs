using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiPortafolioMVC.Data;
using MiPortafolioMVC.Models;

namespace MiPortafolioMVC.Controllers
{
    public class CertificacionesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CertificacionesController(ApplicationDbContext context) { _context = context; }

        // Index
        public async Task<IActionResult> Index()
        {
            var items = await _context.Certificaciones.OrderByDescending(c => c.FechaObtencion).ToListAsync();
            return View(items);
        }

        // Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var cert = await _context.Certificaciones.FirstOrDefaultAsync(c => c.CertificacionId == id);
            if (cert == null) return NotFound();
            return View(cert);
        }

        // Create GET
        public IActionResult Create() => View();

        // Create POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NombreCertificacion,Institucion,FechaObtencion,UrlCredencial,Estado")] Certificacion model)
        {
            if (ModelState.IsValid)
            {
                // Asegurar FechaObtencion en UTC (si viene vacía, asigna ahora en UTC si quieres)
                if (model.FechaObtencion.HasValue)
                    model.FechaObtencion = EnsureUtc(model.FechaObtencion);
                else
                    model.FechaObtencion = null; // o DateTime.UtcNow si prefieres guardar fecha actual

                _context.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "¡Certificación creada correctamente!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }


        // Edit GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var cert = await _context.Certificaciones.FindAsync(id);
            if (cert == null) return NotFound();
            return View(cert);
        }

        // Edit POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CertificacionId,NombreCertificacion,Institucion,FechaObtencion,UrlCredencial,Estado")] Certificacion model)
        {
            if (id != model.CertificacionId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (model.FechaObtencion.HasValue)
                        model.FechaObtencion = EnsureUtc(model.FechaObtencion);
                    else
                        model.FechaObtencion = null;

                    _context.Update(model);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "¡Certificación actualizada!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Certificaciones.Any(e => e.CertificacionId == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // Delete GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var cert = await _context.Certificaciones.FirstOrDefaultAsync(c => c.CertificacionId == id);
            if (cert == null) return NotFound();
            return View(cert);
        }

        // Delete POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cert = await _context.Certificaciones.FindAsync(id);
            if (cert != null)
            {
                _context.Certificaciones.Remove(cert);
                await _context.SaveChangesAsync();
                TempData["Success"] = "¡Certificación eliminada!";
            }
            return RedirectToAction(nameof(Index));
        }



        // Helper para asegurar DateTime en UTC
        private DateTime EnsureUtc(DateTime? value)
        {
            if (!value.HasValue) return DateTime.UtcNow;
            var dt = value.Value;
            return dt.Kind == DateTimeKind.Utc ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Utc);
        }

    }
}
