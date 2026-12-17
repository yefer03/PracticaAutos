using System.ComponentModel.DataAnnotations;

namespace PracticaAutos.Models
{
    public class Clientes
    {
        [Key]
        public int ClienteId { get; set; }
        public string Nombre { get; set; }
        public string Ciudad { get; set; }
    }
}
