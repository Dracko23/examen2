using System.ComponentModel.DataAnnotations;

namespace MiPortafolioMVC.Models
{
    public class Proyecto
    {
        public int ProyectoId { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100)]
        public string Titulo { get; set; }

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [StringLength(200)]
        public string? Tecnologias { get; set; }

        [StringLength(300)]
        public string? UrlImagen { get; set; }

        [StringLength(300)]
        public string? UrlDemo { get; set; }

        [StringLength(300)]
        public string? UrlGithub { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaCreacion { get; set; }

        public bool Activo { get; set; }




        public int? CategoriaId { get; set; }

        [Display(Name = "Categoría")]
        public Categoria? Categoria { get; set; }

    }
}
