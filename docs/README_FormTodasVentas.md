# FormTodasVentas — Historial de ventas

Rol: listar y analizar todas las ventas registradas.

## Componentes típicos
- `DataGridView` de ventas con columnas: fecha, vehículo (marca/modelo/placa), `PrecioCompra`, `PrecioVenta`, ganancia/margen.
- Filtros por fecha, marca, modelo, placa.
- Exportar/impresión si existe.

## Flujo de eventos
- Cargar ventas en `Load` con `Include(v => v.Vehiculo).ThenInclude(m => m.Marca)`.
- Aplicar filtros sobre la colección cargada o mediante consultas.

## Puntos clave del código
- Cálculo de métricas: ganancia = `PrecioVenta - PrecioCompra`.
- Usar `AsNoTracking` en lecturas.
- Considerar formatos de moneda y fecha en columnas.

## Guías para el estudiante
- Implementar filtros combinados y ordenar por ganancia.
- Agregar totales (sumas) y estadísticas simples.
