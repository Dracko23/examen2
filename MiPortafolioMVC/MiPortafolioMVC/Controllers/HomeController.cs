using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiPortafolioMVC.Data;
using MiPortafolioMVC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MiPortafolioMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Últimos 5 proyectos activos, ordenados por fecha (reciente primero)
            var ultimosProyectos = await _context.Proyectos
                .Where(p => p.Activo)
                .OrderByDescending(p => p.FechaCreacion)
                .Take(5)
                .ToListAsync();

            // Top 5 habilidades ordenadas por nivel descendente
            var ultimasHabilidades = await _context.Habilidades
                .OrderByDescending(h => h.Nivel)
                .Take(5)
                .ToListAsync();

            // Últimas 5 certificaciones por fecha de obtención
            var ultimasCertificaciones = await _context.Certificaciones
                .OrderByDescending(c => c.FechaObtencion)
                .Take(5)
                .ToListAsync();

            // Pasar todo a la vista usando ViewModel anónimo o un ViewModel real
            var model = new HomeIndexViewModel
            {
                Proyectos = ultimosProyectos,
                Habilidades = ultimasHabilidades,
                Certificaciones = ultimasCertificaciones
            };

            return View(model);
        }
    }

    // ViewModel simple para la vista del Home
    public class HomeIndexViewModel
    {
        public List<Proyecto> Proyectos { get; set; } = new();
        public List<Habilidad> Habilidades { get; set; } = new();
        public List<Certificacion> Certificaciones { get; set; } = new();
    }
}
