using System;
using System.ComponentModel.DataAnnotations;

namespace MiPortafolioMVC.Models
{
    public class Certificacion
    {
        public int CertificacionId { get; set; }

        [Required(ErrorMessage = "El nombre de la certificación es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        [Display(Name = "Certificación")]
        public string NombreCertificacion { get; set; }

        [Required(ErrorMessage = "La institución es obligatoria")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        [Display(Name = "Institución")]
        public string Institucion { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Obtención")]
        public DateTime? FechaObtencion { get; set; }

        [StringLength(300)]
        [Display(Name = "URL de la Credencial")]
        public string? UrlCredencial { get; set; }

        [Display(Name = "Estado")]
        public bool Estado { get; set; } = true;
    }
}
