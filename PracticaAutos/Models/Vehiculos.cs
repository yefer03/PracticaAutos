using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PracticaAutos.Models
{
    public class Vehiculos
    {
        [Key]
        public int VehiculoId { get; set; }
        public string Modelo { get; set; }
        public string Anio { get; set; }
        public decimal PrecioLista { get; set; }

        public int MarcaId { get; set; }
        [ForeignKey("MarcaId")]
        public Marcas Marca { get; set; }

    }
}
