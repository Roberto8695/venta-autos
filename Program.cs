using RegistroVentasAutos.Data;
using System.Globalization;
using System.Threading;

namespace RegistroVentasAutos
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                ConfigurarCulturaBoliviana();

                // Configuración para el ejecutable
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.SetHighDpiMode(HighDpiMode.SystemAware);
                ApplicationConfiguration.Initialize();

                // Verificar si es la primera ejecución
                VerificarPrimeraEjecucion();

                // Inicializar la base de datos
                InitializeDatabase();

                // Ejecutar la aplicación principal
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fatal al iniciar la aplicación:\n\n{ex.Message}\n\nLa aplicación se cerrará.", 
                    "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ConfigurarCulturaBoliviana()
        {
            var cultura = new CultureInfo("es-BO");
            cultura.NumberFormat.CurrencySymbol = "Bs";

            CultureInfo.DefaultThreadCurrentCulture = cultura;
            CultureInfo.DefaultThreadCurrentUICulture = cultura;
            Thread.CurrentThread.CurrentCulture = cultura;
            Thread.CurrentThread.CurrentUICulture = cultura;
        }

        private static void VerificarPrimeraEjecucion()
        {
            try
            {
                // Usar la misma ruta centralizada que AppDbContext
                var dbPath = Data.AppDbContext.ObtenerRutaBaseDatos();
                var primeraEjecucion = !File.Exists(dbPath);

                if (primeraEjecucion)
                {
                    MessageBox.Show(
                        "¡Bienvenido a AUTO VENTA GABRIEL!\n\n" +
                        "Sistema de Registro de Ventas de Automóviles\n\n" +
                        "¡Disfruta usando la aplicación!",
                        "AUTO VENTA GABRIEL - Primera Ejecución",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                // Si hay error, no interrumpir la aplicación
                System.Diagnostics.Debug.WriteLine($"Error verificando primera ejecución: {ex.Message}");
            }
        }

        private static void InitializeDatabase()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    // Solo crear la base de datos si no existe (preservar datos existentes)
                    var created = context.Database.EnsureCreated();
                    
                    if (created)
                    {
                        Console.WriteLine("Base de datos creada exitosamente.");
                    }
                    else
                    {
                        Console.WriteLine("Base de datos existente cargada.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar la base de datos: {ex.Message}",
                    "Error de Inicialización", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                // Intentar una ubicación alternativa
                try
                {
                    var fallbackPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "RegistroVentasAutos");
                    Directory.CreateDirectory(fallbackPath);
                    MessageBox.Show($"Se utilizará una ubicación alternativa para la base de datos:\n{fallbackPath}",
                        "Ubicación alternativa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    throw new Exception($"No se pudo inicializar la base de datos. Error original: {ex.Message}");
                }
            }
        }
    }
}