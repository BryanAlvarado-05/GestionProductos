using System.ComponentModel.DataAnnotations;

namespace GestionProductos.Class.Producto
{
    public class ProductoListCLS
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "La categoría debe tener entre 2 y 30 caracteres.")]
        public string Categoria { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 1000000.00, ErrorMessage = "El precio debe ser un valor positivo mayor a 0.")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Range(0, 10000, ErrorMessage = "El stock debe ser un número entero entre 0 y 10,000.")]
        public int Stock { get; set; }
    }
}
