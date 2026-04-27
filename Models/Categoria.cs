using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Primer_parcial.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre_categoria { get; set; }

        public ICollection<Productos>? Productos { get; set; }
    }
}
