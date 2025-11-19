using System.ComponentModel.DataAnnotations;

namespace MiPortafolioMVC.Models
{
    public class ContactForm
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Ingrese un email válido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El asunto es requerido")]
        [StringLength(150)]
        public string Asunto { get; set; }

        [Required(ErrorMessage = "El mensaje es requerido")]
        [StringLength(2000)]
        public string Mensaje { get; set; }
    }
}