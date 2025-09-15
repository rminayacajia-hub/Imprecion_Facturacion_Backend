using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Imprecion_Facturacion_Backend.Models
{
    public class DetalleFacturas
    {
        public int Id { get; set; }

        [Required]
        public int ProductosID { get; set; }
        public Productos productos { get; set; }
        public string Nombre { get; set; }
        [Required]
        public double Precio { get; set; }
        [Required]
        public int Cantidad { get; set; }
        [Required]
        public double Monto { get; set; }

        [Display(Name = "Facturas")]
        [ForeignKey("Facturas")]
        public int FacturasId { get; set; }
        public Facturas Facturas { get; set; }

    }
}
