using Microsoft.EntityFrameworkCore;
using RegistroVentasAutos.Data;
using RegistroVentasAutos.Models;
using System.Globalization;
using System.Text;

namespace RegistroVentasAutos
{
    public partial class FormGestionMarcas : Form
    {
        private readonly AppDbContext _context;
        private List<Marca> _marcas = new();
        private bool _modoNuevo;
        private Marca? _marcaSeleccionada;
        private bool _sincronizandoLogo;
        private bool _desplegableLogosAbierto;

        public FormGestionMarcas()
        {
            InitializeComponent();
            _context = new AppDbContext();
            lvLogos.ClientSizeChanged += (_, _) => AjustarAnchoColumnaLogos();
            ConfigurarFormulario();
            CargarDatosIniciales();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }

        private void ConfigurarFormulario()
        {
            btnGuardar.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCancelar.Enabled = false;
            pnlListaLogos.Visible = false;
            HabilitarControles(false);
            AjustarLayoutZonaLogo();
        }

        private async void CargarDatosIniciales()
        {
            CargarOpcionesLogos();
            await CargarMarcas();
        }

        private void CargarOpcionesLogos()
        {
            cmbLogo.Items.Clear();
            cmbLogo.Items.Add(string.Empty);
            lvLogos.Items.Clear();
            imageListLogos.Images.Clear();

            var resourcesPath = Path.Combine(AppContext.BaseDirectory, "Resources");
            if (!Directory.Exists(resourcesPath))
            {
                return;
            }

            var logos = Directory.GetFiles(resourcesPath, "*.png")
                .Select(Path.GetFileName)
                .Where(nombre => !string.IsNullOrWhiteSpace(nombre))
                .OrderBy(nombre => nombre)
                .ToList();

            foreach (var logo in logos)
            {
                cmbLogo.Items.Add(logo!);

                var rutaLogo = Path.Combine(resourcesPath, logo!);
                using (var imagenOriginal = Image.FromFile(rutaLogo))
                {
                    imageListLogos.Images.Add(logo!, new Bitmap(imagenOriginal));
                }

                var item = new ListViewItem
                {
                    Text = ObtenerNombreLogoLegible(logo!),
                    ImageKey = logo,
                    Tag = logo
                };
                lvLogos.Items.Add(item);
            }

            cmbLogo.SelectedIndex = 0;
            AjustarAnchoColumnaLogos();
        }

        private static string ObtenerNombreLogoLegible(string archivoLogo)
        {
            var nombreBase = Path.GetFileNameWithoutExtension(archivoLogo).Trim();
            if (string.IsNullOrWhiteSpace(nombreBase))
            {
                return string.Empty;
            }

            nombreBase = nombreBase.Replace('_', ' ').Replace('-', ' ');

            var textInfo = CultureInfo.GetCultureInfo("es-ES").TextInfo;
            return textInfo.ToTitleCase(nombreBase.ToLowerInvariant());
        }

        private void AjustarAnchoColumnaLogos()
        {
            colLogoNombre.Width = lvLogos.ClientSize.Width - 4;
        }

        private async Task CargarMarcas()
        {
            try
            {
                _marcas = await _context.Marcas
                    .OrderBy(m => m.Nombre)
                    .ToListAsync();

                dgvMarcas.DataSource = _marcas.Select(m => new
                {
                    Id = m.Id,
                    Nombre = m.Nombre,
                    Descripcion = string.IsNullOrWhiteSpace(m.Descripcion) ? "Sin descripción" : m.Descripcion,
                    Logo = string.IsNullOrWhiteSpace(m.LogoArchivo) ? "Sin logo" : m.LogoArchivo
                }).ToList();

                if (dgvMarcas.Columns.Count > 0)
                {
                    dgvMarcas.Columns["Id"].Visible = false;
                    dgvMarcas.Columns["Nombre"].HeaderText = "Marca";
                    dgvMarcas.Columns["Descripcion"].HeaderText = "Descripción";
                    dgvMarcas.Columns["Logo"].HeaderText = "Logo";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar marcas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HabilitarControles(bool habilitar)
        {
            txtNombre.Enabled = habilitar;
            txtDescripcion.Enabled = habilitar;
            cmbLogo.Enabled = habilitar;
            lvLogos.Enabled = habilitar;
            btnSeleccionarLogo.Enabled = habilitar;
            btnAgregarLogo.Enabled = habilitar;

            if (!habilitar)
            {
                pnlListaLogos.Visible = false;
                _desplegableLogosAbierto = false;
            }

            AjustarLayoutZonaLogo();
        }

        private void LimpiarFormulario()
        {
            txtNombre.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
            cmbLogo.SelectedIndex = 0;
            MostrarPreviewLogo(string.Empty);
            ActualizarTextoBotonLogo(null);
        }

        private void CargarMarcaEnFormulario(Marca marca)
        {
            txtNombre.Text = marca.Nombre;
            txtDescripcion.Text = marca.Descripcion ?? string.Empty;

            var logo = marca.LogoArchivo ?? string.Empty;
            if (!cmbLogo.Items.Contains(logo))
            {
                cmbLogo.Items.Add(logo);
            }

            cmbLogo.SelectedItem = logo;
            SeleccionarLogoEnLista(logo);
            MostrarPreviewLogo(logo);
            ActualizarTextoBotonLogo(logo);
        }

        private bool ValidarFormulario()
        {
            var nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingrese el nombre de la marca.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            var existe = _marcas.Any(m =>
                string.Equals(m.Nombre, nombre, StringComparison.OrdinalIgnoreCase)
                && (_marcaSeleccionada == null || m.Id != _marcaSeleccionada.Id));

            if (existe)
            {
                MessageBox.Show("Ya existe una marca con ese nombre.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            return true;
        }

        private async void btnNuevo_Click(object sender, EventArgs e)
        {
            _modoNuevo = true;
            _marcaSeleccionada = null;

            LimpiarFormulario();
            HabilitarControles(true);

            btnNuevo.Enabled = false;
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnCancelar.Enabled = true;

            txtNombre.Focus();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!_modoNuevo || !ValidarFormulario())
            {
                return;
            }

            try
            {
                var marca = new Marca
                {
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                    LogoArchivo = ObtenerLogoSeleccionado()
                };

                _context.Marcas.Add(marca);
                await _context.SaveChangesAsync();

                MessageBox.Show("Marca creada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarMarcas();
                CancelarOperacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la marca: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (_marcaSeleccionada == null)
            {
                return;
            }

            if (!txtNombre.Enabled)
            {
                HabilitarControles(true);
                btnNuevo.Enabled = false;
                btnGuardar.Enabled = false;
                btnCancelar.Enabled = true;
                btnEditar.Text = "Confirmar";
                txtNombre.Focus();
                return;
            }

            if (!ValidarFormulario())
            {
                return;
            }

            try
            {
                _marcaSeleccionada.Nombre = txtNombre.Text.Trim();
                _marcaSeleccionada.Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim();
                _marcaSeleccionada.LogoArchivo = ObtenerLogoSeleccionado();

                _context.Marcas.Update(_marcaSeleccionada);
                await _context.SaveChangesAsync();

                MessageBox.Show("Marca actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarMarcas();
                CancelarOperacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar la marca: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            CancelarOperacion();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_marcaSeleccionada == null)
            {
                MessageBox.Show("Seleccione una marca para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var marcaId = _marcaSeleccionada.Id;
                var nombreMarca = _marcaSeleccionada.Nombre;
                var vehiculosMarca = await _context.Vehiculos
                    .Where(v => v.MarcaId == marcaId)
                    .ToListAsync();

                if (vehiculosMarca.Count > 0)
                {
                    var confirmarEliminarVehiculos = MessageBox.Show(
                        $"La marca '{nombreMarca}' tiene {vehiculosMarca.Count} vehículo(s) cargado(s).\n\n" +
                        "¿Desea borrar también esos vehículos para eliminar la marca?",
                        "Marca con vehículos asociados",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirmarEliminarVehiculos != DialogResult.Yes)
                    {
                        return;
                    }

                    var idsVehiculos = vehiculosMarca.Select(v => v.Id).ToList();
                    var ventasAsociadas = await _context.Ventas
                        .CountAsync(v => idsVehiculos.Contains(v.VehiculoId));

                    if (ventasAsociadas > 0)
                    {
                        MessageBox.Show(
                            "No se puede borrar esta marca porque algunos de sus vehículos ya fueron vendidos.\n\n" +
                            "Para cuidar el historial, esos datos no se pueden eliminar desde aquí.",
                            "Operación no permitida",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    _context.Vehiculos.RemoveRange(vehiculosMarca);
                }
                else
                {
                    var confirmacion = MessageBox.Show(
                        $"¿Está seguro de eliminar la marca '{nombreMarca}'?",
                        "Confirmar eliminación",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirmacion != DialogResult.Yes)
                    {
                        return;
                    }
                }

                _context.Marcas.Remove(_marcaSeleccionada);
                await _context.SaveChangesAsync();

                MessageBox.Show("Marca eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _marcaSeleccionada = null;
                await CargarMarcas();
                CancelarOperacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar la marca: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelarOperacion()
        {
            _modoNuevo = false;
            HabilitarControles(false);
            btnNuevo.Enabled = true;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnEditar.Text = "Editar";
            btnEditar.Enabled = _marcaSeleccionada != null;
            btnEliminar.Enabled = _marcaSeleccionada != null;

            if (_marcaSeleccionada != null)
            {
                CargarMarcaEnFormulario(_marcaSeleccionada);
            }
            else
            {
                LimpiarFormulario();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cmbLogo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_sincronizandoLogo)
            {
                return;
            }

            var logo = ObtenerLogoSeleccionado() ?? string.Empty;
            _sincronizandoLogo = true;
            SeleccionarLogoEnLista(logo);
            _sincronizandoLogo = false;
            MostrarPreviewLogo(logo);
            ActualizarTextoBotonLogo(logo);
        }

        private void lvLogos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_sincronizandoLogo || lvLogos.SelectedItems.Count == 0)
            {
                return;
            }

            if (lvLogos.SelectedItems[0].Tag is not string logoSeleccionado)
            {
                return;
            }

            _sincronizandoLogo = true;
            cmbLogo.SelectedItem = logoSeleccionado;
            _sincronizandoLogo = false;
            MostrarPreviewLogo(logoSeleccionado);
            ActualizarTextoBotonLogo(logoSeleccionado);

            pnlListaLogos.Visible = false;
            _desplegableLogosAbierto = false;
            AjustarLayoutZonaLogo();
        }

        private void btnSeleccionarLogo_Click(object sender, EventArgs e)
        {
            if (!btnSeleccionarLogo.Enabled)
            {
                return;
            }

            _desplegableLogosAbierto = !_desplegableLogosAbierto;
            pnlListaLogos.Visible = _desplegableLogosAbierto;
            AjustarLayoutZonaLogo();

            if (_desplegableLogosAbierto)
            {
                lvLogos.Focus();
            }
        }

        private void AjustarLayoutZonaLogo()
        {
            // Mantener lista y vista previa en una zona compacta y proporcional.
            int yPreview = btnAgregarLogo.Bottom + 10;

            if (pnlListaLogos.Visible)
            {
                yPreview = pnlListaLogos.Bottom + 10;
            }

            picLogoPreview.Location = new Point(picLogoPreview.Location.X, yPreview);
        }

        private void btnAgregarLogo_Click(object sender, EventArgs e)
        {
            if (!btnAgregarLogo.Enabled)
            {
                return;
            }

            using var dialogo = new OpenFileDialog
            {
                Title = "Seleccionar logo",
                Filter = "Imágenes (*.png;*.jpg;*.jpeg;*.webp)|*.png;*.jpg;*.jpeg;*.webp|Todos los archivos (*.*)|*.*",
                Multiselect = false
            };

            if (dialogo.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                var resourcesPath = Path.Combine(AppContext.BaseDirectory, "Resources");
                Directory.CreateDirectory(resourcesPath);

                var nombreBase = NormalizarNombreArchivo(Path.GetFileNameWithoutExtension(dialogo.FileName));
                if (string.IsNullOrWhiteSpace(nombreBase))
                {
                    nombreBase = "logo";
                }

                var archivoDestino = $"{nombreBase}.png";
                var rutaDestino = Path.Combine(resourcesPath, archivoDestino);
                var contador = 1;

                while (File.Exists(rutaDestino))
                {
                    archivoDestino = $"{nombreBase}_{contador}.png";
                    rutaDestino = Path.Combine(resourcesPath, archivoDestino);
                    contador++;
                }

                using (var imagen = Image.FromFile(dialogo.FileName))
                {
                    imagen.Save(rutaDestino, System.Drawing.Imaging.ImageFormat.Png);
                }

                CargarOpcionesLogos();
                cmbLogo.SelectedItem = archivoDestino;
                SeleccionarLogoEnLista(archivoDestino);
                MostrarPreviewLogo(archivoDestino);
                ActualizarTextoBotonLogo(archivoDestino);

                MessageBox.Show("Logo añadido correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo añadir el logo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string NormalizarNombreArchivo(string nombre)
        {
            var sb = new StringBuilder();

            foreach (var ch in nombre.Trim().ToLowerInvariant())
            {
                if (char.IsLetterOrDigit(ch))
                {
                    sb.Append(ch);
                }
                else if (ch == ' ' || ch == '-' || ch == '_')
                {
                    sb.Append('_');
                }
            }

            var normalizado = sb.ToString().Trim('_');
            return string.IsNullOrWhiteSpace(normalizado) ? "logo" : normalizado;
        }

        private void ActualizarTextoBotonLogo(string? logoArchivo)
        {
            if (string.IsNullOrWhiteSpace(logoArchivo))
            {
                btnSeleccionarLogo.Text = "Seleccionar logo";
                return;
            }

            btnSeleccionarLogo.Text = $"Logo: {ObtenerNombreLogoLegible(logoArchivo)}";
        }

        private void SeleccionarLogoEnLista(string logoArchivo)
        {
            lvLogos.SelectedItems.Clear();

            if (string.IsNullOrWhiteSpace(logoArchivo))
            {
                return;
            }

            foreach (ListViewItem item in lvLogos.Items)
            {
                if (string.Equals(item.Tag?.ToString(), logoArchivo, StringComparison.OrdinalIgnoreCase))
                {
                    item.Selected = true;
                    item.Focused = true;
                    item.EnsureVisible();
                    break;
                }
            }
        }

        private void MostrarPreviewLogo(string logoArchivo)
        {
            if (picLogoPreview.Image != null)
            {
                picLogoPreview.Image.Dispose();
                picLogoPreview.Image = null;
            }

            if (string.IsNullOrWhiteSpace(logoArchivo))
            {
                return;
            }

            var ruta = Path.Combine(AppContext.BaseDirectory, "Resources", logoArchivo);
            if (!File.Exists(ruta))
            {
                return;
            }

            using (var imagenOriginal = Image.FromFile(ruta))
            {
                picLogoPreview.Image = new Bitmap(imagenOriginal);
            }
        }

        private string? ObtenerLogoSeleccionado()
        {
            var logo = cmbLogo.SelectedItem?.ToString();
            return string.IsNullOrWhiteSpace(logo) ? null : logo;
        }

        private void dgvMarcas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMarcas.SelectedRows.Count == 0)
            {
                return;
            }

            if (txtNombre.Enabled)
            {
                return;
            }

            var idObj = dgvMarcas.SelectedRows[0].Cells["Id"].Value;
            if (idObj is not int marcaId)
            {
                return;
            }

            _marcaSeleccionada = _marcas.FirstOrDefault(m => m.Id == marcaId);
            if (_marcaSeleccionada == null)
            {
                return;
            }

            CargarMarcaEnFormulario(_marcaSeleccionada);
            btnEditar.Enabled = true;
            btnEliminar.Enabled = true;
        }
    }
}
