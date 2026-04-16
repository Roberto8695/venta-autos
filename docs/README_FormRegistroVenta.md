# FormRegistroVenta — Registro de ventas

Rol: registrar la venta de un vehículo seleccionado.

## Componentes típicos
- Panel de información del vehículo (modelo, marca, año, placa, precios).
- Campos del cliente y condiciones (si existen).
- Cálculo de totales: precio de venta, impuestos, descuentos.
- Botón `Registrar`.

## Flujo de eventos
- Recepción del `Vehiculo` seleccionado (desde `FormSeleccionVehiculos`).
- Mostrar datos del vehículo en los controles.
- Al registrar:
  - Crear `Venta` con `VehiculoId`, fecha y montos.
  - Marcar `Vehiculo.Disponible = false`.
  - `ctx.SaveChanges()` y feedback al usuario.

## Validaciones clave
- Vehículo debe estar `Disponible`.
- Montos válidos y positivos.
- Manejar transacción simple si se requiere atomizar venta + actualización de disponibilidad.

## Puntos clave del código
- Uso de `Include` para mostrar `Marca` del vehículo.
- Control de concurrencia: verificar que el vehículo no fue vendido en paralelo.

## Guías para el estudiante
- Revisar `FormRegistroVenta.Designer.cs` para ver el layout.
- Simular un proceso de venta y verificar que el vehículo cambia a `Disponible = false`.
- Agregar comprobaciones de negocio (por ejemplo, no permitir descuentos que generen pérdida).
