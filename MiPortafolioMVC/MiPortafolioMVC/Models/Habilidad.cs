using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MiPortafolioMVC.Models
{
    public class Habilidad : IValidatableObject
    {
        public int HabilidadId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Nombre")]
        [RegularExpression(@"^[^\d]+$", ErrorMessage = "El nombre no debe contener números.")]
        public string Nombre { get; set; }

        [Range(1, 100, ErrorMessage = "El nivel debe estar entre 1 y 100")]
        [Display(Name = "Nivel")]
        public int Nivel { get; set; }

        [StringLength(50)]
        [Display(Name = "Categoría")]
        public string? Categoria { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var allowed = new[] { "Frontend", "Backend", "Database", "DevOps", "Otros" };
            if (!string.IsNullOrEmpty(Categoria) && !allowed.Contains(Categoria))
            {
                yield return new ValidationResult(
                    $"La categoría debe ser una de: {string.Join(", ", allowed)}",
                    new[] { nameof(Categoria) });
            }
        }
    }
}
