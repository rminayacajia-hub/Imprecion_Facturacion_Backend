using System.ComponentModel.DataAnnotations;

namespace Imprecion_Facturacion_Backend.Models
{
    public class Productos
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public int Stock { get; set; }

        [Required]
        public double Precio { get; set; }

        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
    }
}
