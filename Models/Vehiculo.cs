using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroVentasAutos.Models
{
    public class Vehiculo
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Modelo { get; set; } = string.Empty;
        
        [Required]
        public int Ano { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Color { get; set; } = string.Empty;
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioCompra { get; set; } // Nuevo: Precio al que se compró
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioVenta { get; set; } // Precio sugerido de venta
        
        [MaxLength(20)]
        public string? Placa { get; set; }
        
        [MaxLength(500)]
        public string? Descripcion { get; set; }
        
        public bool Disponible { get; set; } = true;
        
        // Clave foránea
        public int MarcaId { get; set; }
        
        // Navegación
        public virtual Marca Marca { get; set; } = null!;
        
        // Relación con ventas
        public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
        
        // Propiedad calculada para ganancia potencial
        [NotMapped]
        public decimal GananciaPotencial => PrecioVenta - PrecioCompra;
        
        [NotMapped]
        public decimal PorcentajeGanancia => PrecioCompra > 0 ? ((PrecioVenta - PrecioCompra) / PrecioCompra) * 100 : 0;
    }
}