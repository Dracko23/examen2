using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiPortafolioMVC.Data;
using System.Linq;

namespace MiPortafolioMVC.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DashboardController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProyectos = await _context.Proyectos.Where(p => p.Activo).CountAsync();
            ViewBag.TotalHabilidades = await _context.Habilidades.CountAsync();
            ViewBag.PromedioNivel = await _context.Habilidades.AnyAsync()
                ? await _context.Habilidades.AverageAsync(h => h.Nivel)
                : 0;

            // Tecnología más usada (separar por comas, contar frecuencias)
            var tecnologias = await _context.Proyectos
                .Where(p => !string.IsNullOrEmpty(p.Tecnologias))
                .Select(p => p.Tecnologias)
                .ToListAsync();

            var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var tstr in tecnologias)
            {
                var parts = tstr.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (var part in parts)
                {
                    if (dict.ContainsKey(part)) dict[part]++; else dict[part] = 1;
                }
            }
            var masUsada = dict.OrderByDescending(kv => kv.Value).FirstOrDefault();
            ViewBag.TecnologiaMasUsada = masUsada.Key ?? "N/A";
            ViewBag.TecnologiaMasUsadaCount = masUsada.Value;

            // Proyecto más reciente
            var proyectoReciente = await _context.Proyectos
                .Where(p => p.FechaCreacion != null)
                .OrderByDescending(p => p.FechaCreacion)
                .FirstOrDefaultAsync();
            ViewBag.ProyectoMasReciente = proyectoReciente;

            // habilidades por categoria (para el gráfico simple)
            var habilidadesPorCategoria = await _context.Habilidades
                .GroupBy(h => h.Categoria ?? "Otros")
                .Select(g => new { Categoria = g.Key, Count = g.Count() })
                .ToListAsync();
            ViewBag.HabilidadesPorCategoria = habilidadesPorCategoria;

            // 3 proyectos más recientes
            ViewBag.TresProyectosRecientes = await _context.Proyectos
                .OrderByDescending(p => p.FechaCreacion)
                .Take(3)
                .ToListAsync();

            return View();
        }
    }
}
