# Form1 — Menú principal

Rol: punto de entrada visual para navegar entre las funcionalidades.

## Componentes típicos
- Botones para abrir `FormGestionVehiculos`, `FormRegistroVenta`, `FormTodasVentas`, `FormSeleccionVehiculos`.
- Menús/ToolStrip si existe.

## Flujo de eventos
- `Click` de cada botón: instancia y muestra el formulario correspondiente (`Show`/`ShowDialog`).
- Puede pasar `AppDbContext` compartido o crear uno por operación.

## Puntos clave del código
- Separar navegación de lógica de negocio. Mantener el `Form1` sin operaciones directas de DB.
- Manejo de errores al abrir forms (try/catch y `MessageBox`).

## Guías para el estudiante
- Revisar `Form1.Designer.cs` para ver nombres de controles y eventos.
- Centralizar navegación y evitar lógica pesada en `Form1`.
- Preferir `using var context = new AppDbContext()` por operación, salvo que se comparta explícitamente.
