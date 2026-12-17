using System.ComponentModel.DataAnnotations;

namespace PracticaAutos.Models
{
    public class Vendedores
    {
        [Key]
        public int VendedorId { get; set; }
        public string Nombre { get; set; }
    }
}
