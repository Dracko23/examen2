using System;
using System.ComponentModel.DataAnnotations;

namespace MiPortafolioMVC.Models
{
    public class ContactMessage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }

        [Required]
        [StringLength(150)]
        public string Asunto { get; set; }

        [Required]
        [StringLength(2000)]
        public string Mensaje { get; set; }

        public DateTime FechaEnvio { get; set; } = DateTime.UtcNow;
    }
}
