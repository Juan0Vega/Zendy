using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; }                   // Identificador único
        public string Sku { get; set; }                // Código único interno
        public string Name { get; set; }               // Nombre del producto
        public string Description { get; set; }        // Descripción
        public decimal Price { get; set; }             // Precio de venta
        public string Category { get; set; }           // Categoría principal
        public string SubCategory { get; set; }        // Subcategoría
        public string Brand { get; set; }              // Marca o fabricante
        public int Stock { get; set; }                 // Cantidad disponible
        public bool IsActive { get; set; }             // Producto habilitado para venta
        public string ImageUrl { get; set; }           // URL principal de imagen
        public List<string> Gallery { get; set; }      // Galería de imágenes
        public DateTime CreatedAt { get; set; }        // Fecha de creación
        public DateTime? UpdatedAt { get; set; }       // Fecha de última actualización
        public string Supplier { get; set; }           // Proveedor (futuro Dropi u otro)
        public decimal? Discount { get; set; }         // % de descuento
        public decimal? FinalPrice { get; set; }       // Precio final (con descuento aplicado)
        public string Currency { get; set; }
    }

}
