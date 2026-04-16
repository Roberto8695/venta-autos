# FormSeleccionVehiculos — Selección de vehículos

Rol: permitir filtrar y escoger un vehículo disponible para venta.

## Componentes típicos
- Filtros: `Marca`, `Modelo`, `Año`, `Placa`.
- `DataGridView` con vehículos `Disponible = true`.
- Botón `Seleccionar` que retorna el vehículo al `FormRegistroVenta`.

## Flujo de eventos
- Cargar vehículos disponibles en `Load`.
- Filtrar con LINQ sobre `ctx.Vehiculos.Where(v => v.Disponible)` y criterios.
- Al seleccionar, pasar el objeto o el `Id` al form de registro.

## Puntos clave del código
- Optimizar consultas: usar `AsNoTracking` para listado.
- Incluir `Marca` para mostrar nombre (`Include(v => v.Marca)`).
- Evitar bloquear UI: si el listado es grande, considerar `Task.Run` o paginación.

## Guías para el estudiante
- Explorar cómo se comunican forms (constructor, propiedades públicas o eventos).
- Implementar un filtro incremental y ordenar columnas del grid.
