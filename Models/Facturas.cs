using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Imprecion_Facturacion_Backend.Models
{
    public class Facturas
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "El campo es requerido")]
        [Display(Name = "Fecha de Venta")]
        public DateTime FechaVentas { get; set; }

        public double Sub_Total_Venta { get; set; }
        public string Estado_Venta { get; set; }
        public double? Descuento { get; set; }

        public double Total_Venta { get; set; }

        [Display(Name = "ClienteId ")]
        [ForeignKey("Clientes")]
        public int ClientesId { get; set; }
        public Clientes Clientes { get; set; }


        public ICollection<DetalleFacturas> Detalle_Factura { get; set; }
        public Facturas()
        {
            Detalle_Factura = new List<DetalleFacturas>();
        }
    }
}
