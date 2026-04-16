# Program.cs — Inicio y configuración

Rol: punto de entrada del proceso y preparación del entorno.

## Pasos clave
- Estilos y DPI: `Application.EnableVisualStyles()`, `Application.SetCompatibleTextRenderingDefault(false)`, `Application.SetHighDpiMode(HighDpiMode.SystemAware)`, `ApplicationConfiguration.Initialize()`.
- `VerificarPrimeraEjecucion()`: detecta ausencia de `VentasAutos.db` y muestra mensaje de bienvenida.
- `InitializeDatabase()`: crea la BD si no existe (`EnsureCreated`) y reporta estado. Maneja errores y propone ruta alternativa.
- `Application.Run(new Form1())`: arranca la UI principal.

## Guías para el estudiante
- Entender el try/catch global y el manejo de errores fatales con `MessageBox`.
- Ubicación de BD depende de `AppDbContext.OnConfiguring` (y del modo Debug/Release).
- No realizar operaciones de negocio en `Program.cs`, solo inicialización.
