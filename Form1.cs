using Microsoft.EntityFrameworkCore;
using RegistroVentasAutos.Data;
using RegistroVentasAutos.Models;

namespace RegistroVentasAutos
{
    public partial class Form1 : Form
    {
        private AppDbContext? _context;
        private List<Marca>? _marcas;

        public Form1()
        {
            InitializeComponent();
            this.ApplyModernDesign();
            InicializarBotonesMarcas();
            InicializarBotonRuat();

            try
            {
                _context = new AppDbContext();
                InitializeDatabase();
                _ = LoadMarcasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar Form1: {ex.Message}\n\nDetalles: {ex.StackTrace}",
                    "Error de Inicialización", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InicializarBotonesMarcas()
        {
            try
            {
                if (tableLayoutPanel1 == null)
                {
                    throw new InvalidOperationException("tableLayoutPanel1 no está inicializado");
                }

                tableLayoutPanel1.Controls.Clear();
                btnMarcas = Array.Empty<Button>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar botones: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InicializarBotonRuat()
        {
            try
            {
                if (btnRuat == null)
                {
                    Console.WriteLine("btnRuat es null, no se puede inicializar");
                    return;
                }

                string rutaLogo = Path.Combine(AppContext.BaseDirectory, "Resources", "ruat.png");

                if (File.Exists(rutaLogo))
                {
                    using (var imagenOriginal = Image.FromFile(rutaLogo))
                    {
                        var imagenRedimensionada = RedimensionarImagen(imagenOriginal, 150, 45);
                        btnRuat.Image = imagenRedimensionada;
                        btnRuat.ImageAlign = ContentAlignment.MiddleCenter;
                    }
                }
                else
                {
                    btnRuat.Text = "RUAT";
                    btnRuat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                    btnRuat.ForeColor = Color.FromArgb(0, 123, 191);
                }

                var tooltip = new ToolTip();
                tooltip.SetToolTip(btnRuat, "Consulta de Vehículos RUAT");

                btnRuat.MouseEnter += (s, e) =>
                {
                    if (btnRuat?.FlatAppearance != null)
                    {
                        btnRuat.BackColor = Color.FromArgb(230, 240, 255);
                        btnRuat.FlatAppearance.BorderSize = 3;
                    }
                };

                btnRuat.MouseLeave += (s, e) =>
                {
                    if (btnRuat?.FlatAppearance != null)
                    {
                        btnRuat.BackColor = Color.White;
                        btnRuat.FlatAppearance.BorderSize = 2;
                    }
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inicializando boton RUAT: {ex.Message}");
                if (btnRuat != null)
                {
                    btnRuat.Text = "RUAT";
                    btnRuat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                    btnRuat.ForeColor = Color.FromArgb(0, 123, 191);
                }
            }
        }

        private void btnRuat_Click(object? sender, EventArgs e)
        {
            AbrirEnlaceExterno("https://www.ruat.gob.bo/vehiculos/consultageneral/InicioBusquedaVehiculo.jsf", "RUAT");
        }

        private void btnCrpva_Click(object? sender, EventArgs e)
        {
            AbrirEnlaceExterno("https://www.ruat.gob.bo/vehiculos/consultadetallada/InicioBusquedaVehiculo.jsf", "CRPVA");
        }

        private static void AbrirEnlaceExterno(string url, string nombre)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir el enlace {nombre}: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void InitializeDatabase()
        {
            try
            {
                if (_context == null)
                {
                    throw new InvalidOperationException("El contexto de base de datos es null");
                }

                await _context.Database.EnsureCreatedAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar la base de datos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadMarcasAsync()
        {
            try
            {
                if (_context == null)
                {
                    MessageBox.Show("El contexto de base de datos no está disponible.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _context.ChangeTracker.Clear();
                _marcas = await _context.Marcas
                    .AsNoTracking()
                    .OrderBy(m => m.Nombre)
                    .ToListAsync();
                CrearBotonesMarcasDinamicos(_marcas);

                for (int i = 0; i < _marcas.Count; i++)
                {
                    if (btnMarcas[i] != null)
                    {
                        btnMarcas[i].Text = _marcas[i].Nombre ?? "Sin nombre";
                        btnMarcas[i].Tag = _marcas[i].Id;
                        ConfigurarBotonMarca(btnMarcas[i], _marcas[i]);
                    }
                }

                // Actualizar métricas con datos reales de la BD
                await RefreshMetricsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar las marcas: {ex.Message}\n\nDetalles: {ex.StackTrace}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CrearBotonesMarcasDinamicos(List<Marca> marcas)
        {
            if (tableLayoutPanel1 == null)
            {
                return;
            }

            const int columnas = 4;
            int total = Math.Max(1, marcas.Count);
            int filas = (int)Math.Ceiling(total / (double)columnas);

            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel1.Controls.Clear();
            tableLayoutPanel1.ColumnCount = columnas;
            tableLayoutPanel1.RowCount = filas;
            tableLayoutPanel1.ColumnStyles.Clear();
            tableLayoutPanel1.RowStyles.Clear();

            for (int c = 0; c < columnas; c++)
            {
                tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columnas));
            }

            for (int r = 0; r < filas; r++)
            {
                tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / filas));
            }

            btnMarcas = new Button[marcas.Count];

            for (int i = 0; i < marcas.Count; i++)
            {
                var boton = new Button
                {
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    Margin = new Padding(10),
                    Name = $"btnMarca{i}",
                    UseVisualStyleBackColor = true,
                    TextImageRelation = TextImageRelation.ImageAboveText,
                    ImageAlign = ContentAlignment.MiddleCenter,
                    TextAlign = ContentAlignment.BottomCenter
                };

                boton.Click += BtnMarca_Click;
                btnMarcas[i] = boton;
                tableLayoutPanel1.Controls.Add(boton, i % columnas, i / columnas);
            }

            tableLayoutPanel1.ResumeLayout();
        }

        private void ConfigurarBotonMarca(Button boton, Marca marca)
        {
            try
            {
                var nombreMarca = marca.Nombre ?? "default";
                var logoArchivo = ObtenerLogoDeMarca(marca);

                boton.FlatStyle = FlatStyle.Flat;
                boton.FlatAppearance.BorderSize = 2;
                boton.TextAlign = ContentAlignment.BottomCenter;
                boton.ImageAlign = ContentAlignment.MiddleCenter;
                boton.TextImageRelation = TextImageRelation.ImageAboveText;
                boton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

                switch (nombreMarca.ToLowerInvariant())
                {
                    case "toyota":
                        boton.BackColor = Color.FromArgb(235, 10, 30);
                        boton.ForeColor = Color.White;
                        boton.FlatAppearance.BorderColor = Color.FromArgb(200, 8, 25);
                        CargarLogoMarcaPersonalizado(boton, logoArchivo, 200, 120);
                        break;

                    case "mercedes-benz":
                    case "mercedes":
                        boton.BackColor = Color.FromArgb(32, 32, 32);
                        boton.ForeColor = Color.White;
                        boton.FlatAppearance.BorderColor = Color.Silver;
                        CargarLogoMarcaPersonalizado(boton, logoArchivo, 200, 120);
                        break;

                    case "nissan":
                        boton.BackColor = Color.FromArgb(194, 30, 86);
                        boton.ForeColor = Color.White;
                        boton.FlatAppearance.BorderColor = Color.FromArgb(160, 25, 70);
                        CargarLogoMarcaPersonalizado(boton, logoArchivo, 200, 120);
                        break;

                    case "ford":
                        boton.BackColor = Color.FromArgb(0, 51, 141);
                        boton.ForeColor = Color.White;
                        boton.FlatAppearance.BorderColor = Color.FromArgb(0, 40, 110);
                        CargarLogoMarca(boton, logoArchivo);
                        break;

                    case "chevrolet":
                        boton.BackColor = Color.FromArgb(252, 181, 20);
                        boton.ForeColor = Color.Black;
                        boton.FlatAppearance.BorderColor = Color.FromArgb(200, 145, 15);
                        CargarLogoMarca(boton, logoArchivo);
                        break;

                    case "honda":
                        boton.BackColor = Color.FromArgb(204, 0, 0);
                        boton.ForeColor = Color.White;
                        boton.FlatAppearance.BorderColor = Color.FromArgb(160, 0, 0);
                        CargarLogoMarca(boton, logoArchivo);
                        break;

                    case "bmw":
                        boton.BackColor = Color.FromArgb(0, 123, 191);
                        boton.ForeColor = Color.White;
                        boton.FlatAppearance.BorderColor = Color.FromArgb(0, 100, 155);
                        CargarLogoMarca(boton, logoArchivo);
                        break;

                    case "volkswagen":
                        boton.BackColor = Color.FromArgb(0, 68, 148);
                        boton.ForeColor = Color.White;
                        boton.FlatAppearance.BorderColor = Color.FromArgb(0, 55, 120);
                        CargarLogoMarca(boton, logoArchivo);
                        break;

                    default:
                        boton.BackColor = Color.FromArgb(70, 130, 180);
                        boton.ForeColor = Color.White;
                        boton.FlatAppearance.BorderColor = Color.FromArgb(50, 100, 140);
                        CargarLogoMarca(boton, logoArchivo);
                        break;
                }

                boton.MouseEnter += (s, e) =>
                {
                    boton.FlatAppearance.BorderSize = 3;
                    boton.Cursor = Cursors.Hand;
                };

                boton.MouseLeave += (s, e) =>
                {
                    boton.FlatAppearance.BorderSize = 2;
                    boton.Cursor = Cursors.Default;
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configurando boton {marca.Nombre}: {ex.Message}");
            }
        }

        private static string ObtenerLogoDeMarca(Marca marca)
        {
            if (!string.IsNullOrWhiteSpace(marca.LogoArchivo))
            {
                return marca.LogoArchivo;
            }

            var nombre = (marca.Nombre ?? string.Empty).Trim().ToLowerInvariant();
            return nombre switch
            {
                "mercedes-benz" => "mercedes.png",
                "mercedes" => "mercedes.png",
                "volkswagen" => "volkswagen.png",
                "renault" => "reanult.png",
                "peugeot" => "pegeut.png",
                _ => $"{nombre}.png"
            };
        }

        private void CargarLogoMarcaPersonalizado(Button boton, string nombreArchivo, int maxAncho, int maxAlto)
        {
            try
            {
                if (boton == null || string.IsNullOrWhiteSpace(nombreArchivo))
                {
                    return;
                }

                string rutaImagen = Path.Combine(AppContext.BaseDirectory, "Resources", nombreArchivo);

                if (File.Exists(rutaImagen))
                {
                    using (var imagenOriginal = Image.FromFile(rutaImagen))
                    {
                        var imagenRedimensionada = RedimensionarImagen(imagenOriginal, maxAncho, maxAlto);
                        boton.Image = imagenRedimensionada;
                        boton.TextImageRelation = TextImageRelation.ImageAboveText;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar {nombreArchivo}: {ex.Message}");
            }
        }

        private void CargarLogoMarca(Button boton, string nombreArchivo)
        {
            try
            {
                if (boton == null || string.IsNullOrWhiteSpace(nombreArchivo))
                {
                    return;
                }

                string rutaImagen = Path.Combine(AppContext.BaseDirectory, "Resources", nombreArchivo);

                if (File.Exists(rutaImagen))
                {
                    using (var imagenOriginal = Image.FromFile(rutaImagen))
                    {
                        var imagenRedimensionada = RedimensionarImagen(imagenOriginal, 200, 120);
                        boton.Image = imagenRedimensionada;
                        boton.TextImageRelation = TextImageRelation.ImageAboveText;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar {nombreArchivo}: {ex.Message}");
            }
        }

        private Image RedimensionarImagen(Image imagenOriginal, int maxAncho, int maxAlto)
        {
            float ratioAncho = (float)maxAncho / imagenOriginal.Width;
            float ratioAlto = (float)maxAlto / imagenOriginal.Height;
            float ratio = Math.Min(ratioAncho, ratioAlto);

            int nuevoAncho = (int)(imagenOriginal.Width * ratio);
            int nuevoAlto = (int)(imagenOriginal.Height * ratio);

            var imagenRedimensionada = new Bitmap(nuevoAncho, nuevoAlto);
            using (var graphics = Graphics.FromImage(imagenRedimensionada))
            {
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                graphics.DrawImage(imagenOriginal, 0, 0, nuevoAncho, nuevoAlto);
            }

            return imagenRedimensionada;
        }

        private async void BtnMarca_Click(object? sender, EventArgs e)
        {
            try
            {
                if (sender is Button button && button.Tag != null && _marcas != null)
                {
                    int marcaId = (int)button.Tag;
                    var marca = _marcas.FirstOrDefault(m => m.Id == marcaId);

                    if (marca != null)
                    {
                        var formVehiculos = new FormSeleccionVehiculos(marcaId, marca.Nombre ?? "Sin nombre");
                        formVehiculos.ShowDialog();
                        // Refrescar métricas al volver (puede haber una venta nueva)
                        await RefreshMetricsAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir selección de vehículos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void verTodasLasVentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var formVentas = new FormTodasVentas();
                formVentas.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir todas las ventas: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void gestionVehiculosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var formGestion = new FormGestionVehiculos();
                formGestion.ShowDialog();
                await LoadMarcasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir gestión de vehículos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void gestionMarcasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var formGestionMarcas = new FormGestionMarcas();
                formGestionMarcas.ShowDialog();
                await LoadMarcasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir gestión de marcas: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {
        }
    }
}
