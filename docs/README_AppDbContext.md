# AppDbContext — Conexión y modelo de datos

Rol: configurar la conexión SQLite y definir el modelo EF Core.

## Conexión a SQLite
- `OnConfiguring(DbContextOptionsBuilder optionsBuilder)`:
  - Debug: `%LocalAppData%/RegistroVentasAutos/VentasAutos.db`.
  - Release: `AppContext.BaseDirectory/Usuarios/.../VentasAutos.db` (junto al ejecutable).
  - Fallback: `Mis Documentos/RegistroVentasAutos/VentasAutos.db`.
  - Crea directorios si no existen y escribe mensajes en `Console` con la ruta configurada.

## Verificación/migración de esquema
- `VerificarYActualizarEsquema(string dbPath)`: si existe la tabla `Vehiculos` con `NumeroSerie` pero sin `Placa`, renombra la columna.
- Si falla, elimina la BD para recrearla (con aviso en consola).

## Modelo y relaciones
- `DbSet<Marca>`, `DbSet<Vehiculo>`, `DbSet<Venta>`.
- Relaciones:
  - `Vehiculo` ? `Marca` (`HasForeignKey(v => v.MarcaId)`, `DeleteBehavior.Restrict`).
  - `Venta` ? `Vehiculo` (`HasForeignKey(v => v.VehiculoId)`, `DeleteBehavior.Restrict`).
- Datos iniciales (`HasData`) para marcas y 24 vehículos con precios y `Placa`.

## Guías para el estudiante
- Leer `OnModelCreating` para entender seeding y restricciones.
- Usar `using var ctx = new AppDbContext()` para operaciones puntuales.
- `EnsureCreated` crea BD y aplica datos iniciales pero no ejecuta migraciones; si se agregan cambios de esquema complejos, considerar migraciones EF Core.
