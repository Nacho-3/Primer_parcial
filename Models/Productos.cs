using System.ComponentModel.DataAnnotations;

namespace Primer_parcial.Models
{
    public class Productos
    {
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public int precio { get; set; }
        [Required]
        public string marca { get; set; }
        public bool favorito { get; set; }
    }
}
