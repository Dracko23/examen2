using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MiPortafolioMVC.Models
{
    public class Categoria
    {
        public int CategoriaId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Categoría")]
        public string Nombre { get; set; }

        [StringLength(200)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        // navegación inversa
        public ICollection<Proyecto>? Proyectos { get; set; }
    }
}
