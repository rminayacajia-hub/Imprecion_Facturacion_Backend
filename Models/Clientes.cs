using System.ComponentModel.DataAnnotations;

namespace Imprecion_Facturacion_Backend.Models
{
    public class Clientes
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Compo Requerido")]
        public string Nombres_y_Apellidos{ get; set; }

        [Required(ErrorMessage = "Compo Requerido")]
        [EmailAddress]
        public string mail { get; set; }

        [Required(ErrorMessage = "Compo Requerido")]
        public string telefono { get; set; }

        [Required(ErrorMessage = "Compo Requerido")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "Compo Requerido")]
        public string Cedula_Ruc { get; set; }
    }
}
