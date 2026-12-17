using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PracticaAutos.Models
{
    public class Ventas
    {
        [Key]
        public int VentaId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal PrecioVenta { get; set; }

        public int VehiculoId { get; set; }
        [ForeignKey("VehiculoId")]
        public Vehiculos Vehiculo { get; set; }

        public int ClienteId { get; set; }
        [ForeignKey("ClienteId")]
        public Clientes Cliente { get; set; }
            
    }
}
