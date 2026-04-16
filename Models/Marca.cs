using System.ComponentModel.DataAnnotations;

namespace RegistroVentasAutos.Models
{
    public class Marca
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;
        
        [MaxLength(200)]
        public string? Descripcion { get; set; }

        [MaxLength(120)]
        public string? LogoArchivo { get; set; }
        
        // Relación con vehículos
        public virtual ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
    }
}