using Microsoft.EntityFrameworkCore;
using MiPortafolioMVC.Models;

namespace MiPortafolioMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }
        public DbSet<Proyecto> Proyectos { get; set; }
        public DbSet<Habilidad> Habilidades { get; set; }

        // public DbSet<MiPortafolioMVC.Models.Proyecto> Proyectos { get; set; }

        // Nuevo DbSet para mensajes de contacto
        public DbSet<ContactMessage> ContactMessages { get; set; }




        public DbSet<Certificacion> Certificaciones { get; set; }      // NUEVO
        public DbSet<Categoria> Categorias { get; set; }
    }
}