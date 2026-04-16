using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegistroVentasAutos.Models
{
    public class Venta
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public DateTime FechaVenta { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string NombreCliente { get; set; } = string.Empty;
        
        [MaxLength(15)]
        public string? TelefonoCliente { get; set; }
        
        [MaxLength(100)]
        public string? EmailCliente { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioVenta { get; set; }
        
        [MaxLength(20)]
        public string FormaPago { get; set; } = "Efectivo";
        
        [MaxLength(500)]
        public string? Notas { get; set; }
        
        // Clave foránea
        public int VehiculoId { get; set; }
        
        // Navegación
        public virtual Vehiculo Vehiculo { get; set; } = null!;
        
        // Propiedades calculadas para ganancia real
        [NotMapped]
        public decimal GananciaReal => PrecioVenta - (Vehiculo?.PrecioCompra ?? 0);
        
        [NotMapped]
        public decimal PorcentajeGananciaReal 
        {
            get 
            {
                var precioCompra = Vehiculo?.PrecioCompra ?? 0;
                return precioCompra > 0 ? ((PrecioVenta - precioCompra) / precioCompra) * 100 : 0;
            }
        }
        
        [NotMapped]
        public string EstadoGanancia 
        {
            get 
            {
                var ganancia = GananciaReal;
                return ganancia > 0 ? "Ganancia" : ganancia < 0 ? "Pérdida" : "Sin Ganancia/Pérdida";
            }
        }
    }
}