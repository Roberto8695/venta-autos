# AUTO VENTA GABRIEL — Registro de Ventas de Automóviles

Proyecto WinForms (.NET 8, C# 12) para gestionar marcas, vehículos y ventas con persistencia en SQLite mediante Entity Framework Core.

## Arquitectura y datos
- `Data\AppDbContext`: DbContext que configura SQLite y define `DbSet` para `Marca`, `Vehiculo`, `Venta`.
  - Configura la ruta de `VentasAutos.db`:
    - En Debug: `%LocalAppData%/RegistroVentasAutos/VentasAutos.db`.
    - En Release: carpeta del ejecutable (`AppContext.BaseDirectory`).
    - Fallback: `Mis Documentos/RegistroVentasAutos/VentasAutos.db` si hay error.
  - `VerificarYActualizarEsquema(string dbPath)`: migra esquema antiguo renombrando columna `NumeroSerie` a `Placa` si se detecta.
  - `OnModelCreating(ModelBuilder)`: relaciones y datos iniciales (marcas y vehículos con `PrecioCompra`, `PrecioVenta`, `Placa`, `Disponible`).
- Modelos:
  - `Models\Marca`: campos típicos de una marca y navegación `Vehiculos`.
  - `Models\Vehiculo`: `Modelo`, `Año`, `Color`, `PrecioCompra`, `PrecioVenta`, `Placa`, `Disponible`, FK `MarcaId`, navegaciones `Marca` y `Ventas`.
  - `Models\Venta`: relación con `Vehiculo` (`VehiculoId`), fecha y montos.

## Inicio de la aplicación
- `Program.cs`:
  - Inicializa estilos de WinForms y DPI.
  - `VerificarPrimeraEjecucion()`: muestra mensaje de bienvenida si no existe `VentasAutos.db` en la ubicación configurada.
  - `InitializeDatabase()`: crea la BD si no existe (`EnsureCreated`) y muestra mensajes en `Console`. Maneja errores y define una ruta alternativa.
  - `Application.Run(new Form1())`: arranca el menú principal.

## Formularios
- `Form1` (menú principal):
  - Presenta navegación a las funciones principales:
    - Gestión de marcas y vehículos.
    - Registro de ventas.
    - Consulta de todas las ventas.
  - Usa eventos de botones para abrir los demás forms.

- `FormGestionVehiculos`:
  - Alta, edición y baja de vehículos.
  - Campos típicos: `Marca`, `Modelo`, `Año`, `Color`, `PrecioCompra`, `PrecioVenta`, `Placa`, `Disponible`.
  - Carga marcas desde `AppDbContext.Marcas` (combo) y lista vehículos (grid/lista).
  - Operaciones CRUD con validación básica y persistencia mediante `AppDbContext`.

- `FormSeleccionVehiculos`:
  - Búsqueda y selección de un vehículo disponible para venta.
  - Filtrado por `Marca`, `Modelo`, `Año` y `Placa`.
  - Devuelve el `Vehiculo` seleccionado al `FormRegistroVenta`.

- `FormRegistroVenta`:
  - Registra una venta del vehículo seleccionado.
  - Muestra datos del vehículo, calcula totales y permite ingresar datos del cliente y condiciones de venta.
  - Guarda en `AppDbContext.Ventas` y marca `Vehiculo.Disponible = false`.

- `FormTodasVentas`:
  - Lista todas las ventas registradas.
  - Permite filtrar por fecha, marca, modelo o placa.
  - Muestra columnas relevantes: fecha, vehículo, precios, margen/ganancia.

## Flujo principal
1. Abrir `Form1`.
2. Gestionar marcas/vehículos en `FormGestionVehiculos`.
3. Seleccionar vehículo en `FormSeleccionVehiculos`.
4. Registrar venta en `FormRegistroVenta` (marca el vehículo como no disponible).
5. Consultar historial en `FormTodasVentas`.

## Persistencia y relaciones
- `Vehiculo` tiene `MarcaId` ? `Marca` (`DeleteBehavior.Restrict`).
- `Venta` tiene `VehiculoId` ? `Vehiculo` (`DeleteBehavior.Restrict`).
- Datos iniciales se siembran al crear la BD (`EnsureCreated`).

## Consideraciones de despliegue
- En single-file/Release, la BD se crea junto al ejecutable, compatible con `AppContext.BaseDirectory`.
- Si hay incompatibilidad de esquema antiguo, se renombra columna `NumeroSerie` a `Placa` automáticamente o se recrea la BD si falla.
- Si no se puede crear en la ruta primaria, se usa la carpeta de `Mis Documentos`.

## Recomendaciones
- No ejecutar simultáneamente dos instancias que apunten al mismo archivo de BD.
- Hacer copia de `VentasAutos.db` antes de actualizar versiones.
- Validar que los precios de compra/venta y estado `Disponible` se mantengan consistentes después de registrar ventas.
