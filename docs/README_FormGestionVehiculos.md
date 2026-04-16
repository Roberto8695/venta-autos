# FormGestionVehiculos — Gestión de vehículos

Rol: CRUD de vehículos y asociación con marcas.

## Componentes típicos
- `ComboBox` de marcas cargado desde `AppDbContext.Marcas`.
- Entradas: `Modelo`, `Año`, `Color`, `PrecioCompra`, `PrecioVenta`, `Placa`, `Disponible`.
- `DataGridView`/lista para visualizar y seleccionar vehículos.
- Botones: `Nuevo`, `Guardar`, `Editar`, `Eliminar`, `Refrescar`.

## Flujo de eventos
- Cargar marcas en `Load` del form (`using var ctx = new AppDbContext(); combo.DataSource = ctx.Marcas.ToList();`).
- Guardar: crear/actualizar `Vehiculo`, validar campos, `ctx.SaveChanges()`.
- Eliminar: confirmar (`MessageBox`), `ctx.Vehiculos.Remove(...)`, `SaveChanges`.
- Selección en grid: llenar controles con datos del registro.

## Validaciones clave
- `Placa` única y no vacía.
- `PrecioVenta >= PrecioCompra`.
- `Año` dentro de rango razonable.

## Puntos clave del código
- Relaciones: `Vehiculo.MarcaId` y navegación `Marca` (cargada con `Include` si se requiere mostrar nombre).
- Estado `Disponible` debe mantenerse consistente con ventas (se desactiva al vender).
- Manejo de `DbContext`: usar instancias cortas por operación.

## Guías para el estudiante
- Abrir `FormGestionVehiculos.Designer.cs` para mapear controles ? propiedades.
- Mirar `AppDbContext.OnModelCreating` para entender restricciones y datos iniciales.
- Practicar filtrado y orden en el grid con LINQ.
