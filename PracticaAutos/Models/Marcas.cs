using System.ComponentModel.DataAnnotations;

namespace PracticaAutos.Models
{
    public class Marcas
    {
        [Key]
        public int MarcaId { get; set; }
        public string Nombre { get; set; }
    }
}
