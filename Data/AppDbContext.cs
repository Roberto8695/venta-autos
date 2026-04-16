using Microsoft.EntityFrameworkCore;
using RegistroVentasAutos.Models;

namespace RegistroVentasAutos.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Marca> Marcas { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<Venta> Ventas { get; set; }

        /// <summary>
        /// Obtiene la ruta donde se almacena la base de datos.
        /// Siempre usa AppData\Local para garantizar permisos de escritura,
        /// independientemente de dónde el usuario coloque el ejecutable.
        /// </summary>
        public static string ObtenerRutaBaseDatos()
        {
            var appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AutoVentaGabriel"
            );
            Directory.CreateDirectory(appDataPath);
            return Path.Combine(appDataPath, "VentasAutos.db");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                try
                {
                    // Siempre usar AppData\Local del usuario.
                    // Esto garantiza permisos de escritura sin importar dónde
                    // el cliente coloque o extraiga el ejecutable.
                    string dbPath = ObtenerRutaBaseDatos();
                    
                    // Verificar y actualizar esquema si es necesario
                    VerificarYActualizarEsquema(dbPath);
                    
                    System.Diagnostics.Debug.WriteLine($"Base de datos en: {dbPath}");
                    optionsBuilder.UseSqlite($"Data Source={dbPath}");
                }
                catch (Exception ex)
                {
                    // Si AppData falla (muy raro), usar Mis Documentos como respaldo
                    var fallbackPath = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        "AutoVentaGabriel",
                        "VentasAutos.db"
                    );
                    var fallbackDir = Path.GetDirectoryName(fallbackPath)!;
                    Directory.CreateDirectory(fallbackDir);
                    
                    System.Diagnostics.Debug.WriteLine($"Error BD: {ex.Message}. Usando respaldo: {fallbackPath}");
                    optionsBuilder.UseSqlite($"Data Source={fallbackPath}");
                }
            }
        }

        private void VerificarYActualizarEsquema(string dbPath)
        {
            try
            {
                if (File.Exists(dbPath))
                {
                    // Verificar si la base de datos tiene la columna antigua NumeroSerie
                    using (var connection = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={dbPath}"))
                    {
                        connection.Open();
                        var command = connection.CreateCommand();
                        command.CommandText = "PRAGMA table_info(Vehiculos)";
                        
                        bool tieneNumeroSerie = false;
                        bool tienePlaca = false;
                        bool tieneAno = false;
                        string? columnaAnoLegacy = null;
                        bool tieneLogoArchivoEnMarcas = false;
                        
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string columnName = reader.GetString(1);
                                if (columnName == "NumeroSerie")
                                    tieneNumeroSerie = true;
                                if (columnName == "Placa")
                                    tienePlaca = true;
                                if (columnName == "Ano")
                                    tieneAno = true;

                                if (columnName.Length == 3
                                    && columnName.StartsWith("A", StringComparison.OrdinalIgnoreCase)
                                    && columnName.EndsWith("o", StringComparison.OrdinalIgnoreCase)
                                    && columnName != "Ano")
                                {
                                    columnaAnoLegacy = columnName;
                                }
                            }
                        }

                        var marcasCommand = connection.CreateCommand();
                        marcasCommand.CommandText = "PRAGMA table_info(Marcas)";
                        using (var marcasReader = marcasCommand.ExecuteReader())
                        {
                            while (marcasReader.Read())
                            {
                                string columnName = marcasReader.GetString(1);
                                if (columnName == "LogoArchivo")
                                    tieneLogoArchivoEnMarcas = true;
                            }
                        }
                        
                        // Si tiene NumeroSerie pero no Placa, necesitamos actualizar
                        if (tieneNumeroSerie && !tienePlaca)
                        {
                            Console.WriteLine("Detectada estructura antigua de base de datos. Actualizando...");
                            
                            // Renombrar columna NumeroSerie a Placa
                            var updateCommand = connection.CreateCommand();
                            updateCommand.CommandText = "ALTER TABLE Vehiculos RENAME COLUMN NumeroSerie TO Placa";
                            updateCommand.ExecuteNonQuery();
                            
                            Console.WriteLine("Base de datos actualizada exitosamente.");
                        }

                        if (!tieneAno && !string.IsNullOrWhiteSpace(columnaAnoLegacy))
                        {
                            Console.WriteLine($"Renombrando columna de anio heredada '{columnaAnoLegacy}' a 'Ano'...");
                            var renameAnoCommand = connection.CreateCommand();
                            renameAnoCommand.CommandText = $"ALTER TABLE Vehiculos RENAME COLUMN \"{columnaAnoLegacy}\" TO Ano";
                            renameAnoCommand.ExecuteNonQuery();
                        }

                        if (!tieneLogoArchivoEnMarcas)
                        {
                            Console.WriteLine("Agregando columna LogoArchivo en tabla Marcas...");
                            var addColumnCommand = connection.CreateCommand();
                            addColumnCommand.CommandText = "ALTER TABLE Marcas ADD COLUMN LogoArchivo TEXT NULL";
                            addColumnCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar/actualizar esquema: {ex.Message}");
                // Si falla la actualización, eliminar la BD para que se recree
                if (File.Exists(dbPath))
                {
                    try
                    {
                        File.Delete(dbPath);
                        Console.WriteLine("Base de datos antigua eliminada. Se creará una nueva.");
                    }
                    catch
                    {
                        Console.WriteLine("No se pudo eliminar la base de datos antigua. Por favor, cierre la aplicación y elimine manualmente VentasAutos.db");
                    }
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de relaciones
            modelBuilder.Entity<Vehiculo>()
                .HasOne(v => v.Marca)
                .WithMany(m => m.Vehiculos)
                .HasForeignKey(v => v.MarcaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Vehiculo)
                .WithMany(vh => vh.Ventas)
                .HasForeignKey(v => v.VehiculoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Datos iniciales de marcas
            modelBuilder.Entity<Marca>().HasData(
                new Marca { Id = 1, Nombre = "Toyota", Descripcion = "Marca japonesa de confiabilidad", LogoArchivo = "toyota.png" },
                new Marca { Id = 2, Nombre = "Ford", Descripcion = "Marca americana clásica", LogoArchivo = "ford.png" },
                new Marca { Id = 3, Nombre = "Chevrolet", Descripcion = "Marca americana popular", LogoArchivo = "chevrolet.png" },
                new Marca { Id = 4, Nombre = "Honda", Descripcion = "Marca japonesa innovadora", LogoArchivo = "honda.png" },
                new Marca { Id = 5, Nombre = "Nissan", Descripcion = "Marca japonesa moderna", LogoArchivo = "nissan.png" },
                new Marca { Id = 6, Nombre = "BMW", Descripcion = "Marca alemana de lujo", LogoArchivo = "bmw.png" },
                new Marca { Id = 7, Nombre = "Mercedes-Benz", Descripcion = "Marca alemana premium", LogoArchivo = "mercedes.png" },
                new Marca { Id = 8, Nombre = "Volkswagen", Descripcion = "Marca alemana confiable", LogoArchivo = "volkswagen.png" }
            );

            // Datos iniciales de vehículos con precios de compra y venta
            modelBuilder.Entity<Vehiculo>().HasData(
                // Toyota
                new Vehiculo { Id = 1, Modelo = "Corolla", Ano = 2023, Color = "Blanco", PrecioCompra = 20000, PrecioVenta = 25000, Placa = "SCZ001A", MarcaId = 1, Disponible = true },
                new Vehiculo { Id = 2, Modelo = "Camry", Ano = 2023, Color = "Negro", PrecioCompra = 28000, PrecioVenta = 35000, Placa = "SCZ002B", MarcaId = 1, Disponible = true },
                new Vehiculo { Id = 3, Modelo = "RAV4", Ano = 2023, Color = "Azul", PrecioCompra = 32000, PrecioVenta = 40000, Placa = "SCZ003C", MarcaId = 1, Disponible = true },
                
                // Ford
                new Vehiculo { Id = 4, Modelo = "Focus", Ano = 2023, Color = "Rojo", PrecioCompra = 18000, PrecioVenta = 23000, Placa = "SCZ004D", MarcaId = 2, Disponible = true },
                new Vehiculo { Id = 5, Modelo = "Mustang", Ano = 2023, Color = "Amarillo", PrecioCompra = 45000, PrecioVenta = 55000, Placa = "SCZ005E", MarcaId = 2, Disponible = true },
                new Vehiculo { Id = 6, Modelo = "Explorer", Ano = 2023, Color = "Gris", PrecioCompra = 35000, PrecioVenta = 45000, Placa = "SCZ006F", MarcaId = 2, Disponible = true },
                
                // Chevrolet
                new Vehiculo { Id = 7, Modelo = "Cruze", Ano = 2023, Color = "Blanco", PrecioCompra = 19000, PrecioVenta = 24000, Placa = "SCZ007G", MarcaId = 3, Disponible = true },
                new Vehiculo { Id = 8, Modelo = "Malibu", Ano = 2023, Color = "Negro", PrecioCompra = 25000, PrecioVenta = 32000, Placa = "SCZ008H", MarcaId = 3, Disponible = true },
                new Vehiculo { Id = 9, Modelo = "Tahoe", Ano = 2023, Color = "Negro", PrecioCompra = 50000, PrecioVenta = 65000, Placa = "SCZ009I", MarcaId = 3, Disponible = true },
                
                // Honda
                new Vehiculo { Id = 10, Modelo = "Civic", Ano = 2023, Color = "Azul", PrecioCompra = 20500, PrecioVenta = 26000, Placa = "SCZ010J", MarcaId = 4, Disponible = true },
                new Vehiculo { Id = 11, Modelo = "Accord", Ano = 2023, Color = "Gris", PrecioCompra = 27000, PrecioVenta = 34000, Placa = "SCZ011K", MarcaId = 4, Disponible = true },
                new Vehiculo { Id = 12, Modelo = "CR-V", Ano = 2023, Color = "Rojo", PrecioCompra = 30000, PrecioVenta = 38000, Placa = "SCZ012L", MarcaId = 4, Disponible = true },
                
                // Nissan
                new Vehiculo { Id = 13, Modelo = "Sentra", Ano = 2023, Color = "Blanco", PrecioCompra = 17000, PrecioVenta = 22000, Placa = "SCZ013M", MarcaId = 5, Disponible = true },
                new Vehiculo { Id = 14, Modelo = "Altima", Ano = 2023, Color = "Negro", PrecioCompra = 23000, PrecioVenta = 30000, Placa = "SCZ014N", MarcaId = 5, Disponible = true },
                new Vehiculo { Id = 15, Modelo = "Rogue", Ano = 2023, Color = "Azul", PrecioCompra = 28000, PrecioVenta = 36000, Placa = "SCZ015O", MarcaId = 5, Disponible = true },
                
                // BMW
                new Vehiculo { Id = 16, Modelo = "Serie 3", Ano = 2023, Color = "Gris", PrecioCompra = 38000, PrecioVenta = 50000, Placa = "SCZ016P", MarcaId = 6, Disponible = true },
                new Vehiculo { Id = 17, Modelo = "X3", Ano = 2023, Color = "Negro", PrecioCompra = 45000, PrecioVenta = 60000, Placa = "SCZ017Q", MarcaId = 6, Disponible = true },
                new Vehiculo { Id = 18, Modelo = "Serie 5", Ano = 2023, Color = "Blanco", PrecioCompra = 52000, PrecioVenta = 70000, Placa = "SCZ018R", MarcaId = 6, Disponible = true },
                
                // Mercedes-Benz
                new Vehiculo { Id = 19, Modelo = "Clase C", Ano = 2023, Color = "Negro", PrecioCompra = 40000, PrecioVenta = 55000, Placa = "SCZ019S", MarcaId = 7, Disponible = true },
                new Vehiculo { Id = 20, Modelo = "GLC", Ano = 2023, Color = "Gris", PrecioCompra = 48000, PrecioVenta = 65000, Placa = "SCZ020T", MarcaId = 7, Disponible = true },
                new Vehiculo { Id = 21, Modelo = "Clase E", Ano = 2023, Color = "Azul", PrecioCompra = 55000, PrecioVenta = 75000, Placa = "SCZ021U", MarcaId = 7, Disponible = true },
                
                // Volkswagen
                new Vehiculo { Id = 22, Modelo = "Jetta", Ano = 2023, Color = "Blanco", PrecioCompra = 21000, PrecioVenta = 27000, Placa = "SCZ022V", MarcaId = 8, Disponible = true },
                new Vehiculo { Id = 23, Modelo = "Passat", Ano = 2023, Color = "Negro", PrecioCompra = 26000, PrecioVenta = 35000, Placa = "SCZ023W", MarcaId = 8, Disponible = true },
                new Vehiculo { Id = 24, Modelo = "Tiguan", Ano = 2023, Color = "Rojo", PrecioCompra = 32000, PrecioVenta = 42000, Placa = "SCZ024X", MarcaId = 8, Disponible = true }
            );
        }
    }
}