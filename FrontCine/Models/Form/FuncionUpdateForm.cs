using System.ComponentModel.DataAnnotations;

namespace FrontCine.Models.Form
{
    public class FuncionUpdateForm
    {
        public int IdFuncion { get; set; }

        [Required(ErrorMessage = "Selecciona una película")]
        [Display(Name = "Película")]
        public int IdPelicula { get; set; }

        [Required(ErrorMessage = "Selecciona una sala")]
        [Display(Name = "Sala")]
        public int IdSala { get; set; }

        [Required(ErrorMessage = "Ingresa la fecha y hora de la función")]
        [Display(Name = "Fecha y hora")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "Ingresa el precio de entrada")]
        [Range(1, 100, ErrorMessage = "El precio debe ser mayor a 0")]
        [Display(Name = "Precio")]
        public decimal PrecioEntrada { get; set; }

        [Display(Name = "Estado")]
        public bool Estado { get; set; }
    }
}
