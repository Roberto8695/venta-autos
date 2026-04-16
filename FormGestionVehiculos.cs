using Microsoft.EntityFrameworkCore;
using RegistroVentasAutos.Data;
using RegistroVentasAutos.Models;

namespace RegistroVentasAutos
{
    public partial class FormGestionVehiculos : Form
    {
        private AppDbContext _context;
        private List<Vehiculo> _vehiculos;
        private List<Marca> _marcas;
        private Vehiculo? _vehiculoSeleccionado;
        private bool _modoEdicion = false;
        private decimal _tipoCambioUsd = 7m;

        public FormGestionVehiculos()
        {
            InitializeComponent();
            _context = new AppDbContext();
            
            ConfigurarFormulario();
            CargarDatos();
        }

        private void ConfigurarFormulario()
        {
            // Configurar estado inicial de botones
            btnGuardar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCancelar.Enabled = false;

            nudTipoCambio.Value = _tipoCambioUsd;
            lblResumenMoneda.Text = "  VALORES EN DÓLARES (USD)\n\n  Compra:   $ 0.00\n  Venta:    $ 0.00\n  Ganancia: $ 0.00";
            
            // Deshabilitar controles de edici�n inicialmente
            HabilitarControles(false);
        }

        private async void CargarDatos()
        {
            await CargarMarcas();
            await CargarVehiculos();
        }

        private async Task CargarMarcas()
        {
            try
            {
                _marcas = await _context.Marcas.OrderBy(m => m.Nombre).ToListAsync();
                
                cmbMarca.DataSource = _marcas;
                cmbMarca.DisplayMember = "Nombre";
                cmbMarca.ValueMember = "Id";
                cmbMarca.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar las marcas: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CargarVehiculos()
        {
            try
            {
                _vehiculos = await _context.Vehiculos
                    .Include(v => v.Marca)
                    .OrderBy(v => v.Marca.Nombre)
                    .ThenBy(v => v.Modelo)
                    .ToListAsync();

                // Configurar DataGridView
                dgvVehiculos.DataSource = _vehiculos.Select(v => new
                {
                    Id = v.Id,
                    Marca = v.Marca.Nombre,
                    Modelo = v.Modelo,
                    Ano = v.Ano,
                    Placa = v.Placa ?? "Sin placa",
                    Color = v.Color,
                    PrecioCompra = FormatearMontoDual(v.PrecioCompra),
                    PrecioVenta = FormatearMontoDual(v.PrecioVenta),
                    GananciaPotencial = FormatearMontoDual(v.PrecioVenta - v.PrecioCompra),
                    PorcentajeGanancia = v.PrecioCompra > 0 ? $"{((v.PrecioVenta - v.PrecioCompra) / v.PrecioCompra * 100):F1}%" : "N/A",
                    Disponible = v.Disponible ? "Sí" : "No"
                }).ToList();

                ConfigurarColumnas();
                ColorearFilas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los veh�culos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvVehiculos.Columns.Count == 0) return;

            dgvVehiculos.Columns["Id"].Visible = false;
            dgvVehiculos.Columns["Marca"].HeaderText = "Marca";
            dgvVehiculos.Columns["Modelo"].HeaderText = "Modelo";
            dgvVehiculos.Columns["Ano"].HeaderText = "Año";
            dgvVehiculos.Columns["Placa"].HeaderText = "Placa";
            dgvVehiculos.Columns["Color"].HeaderText = "Color";
            dgvVehiculos.Columns["PrecioCompra"].HeaderText = "Precio Compra (Bs/USD)";
            dgvVehiculos.Columns["PrecioVenta"].HeaderText = "Precio Venta (Bs/USD)";
            dgvVehiculos.Columns["GananciaPotencial"].HeaderText = "Ganancia (Bs/USD)";
            dgvVehiculos.Columns["PorcentajeGanancia"].HeaderText = "% Ganancia";
            dgvVehiculos.Columns["Disponible"].HeaderText = "Disponible";

            // Ajustar anchos
            dgvVehiculos.Columns["Marca"].FillWeight = 80;
            dgvVehiculos.Columns["Modelo"].FillWeight = 100;
            dgvVehiculos.Columns["Ano"].FillWeight = 60;
            dgvVehiculos.Columns["Placa"].FillWeight = 80;
            dgvVehiculos.Columns["Color"].FillWeight = 70;
            dgvVehiculos.Columns["PrecioCompra"].FillWeight = 90;
            dgvVehiculos.Columns["PrecioVenta"].FillWeight = 90;
            dgvVehiculos.Columns["GananciaPotencial"].FillWeight = 90;
            dgvVehiculos.Columns["PorcentajeGanancia"].FillWeight = 80;
            dgvVehiculos.Columns["Disponible"].FillWeight = 70;
        }

        private void ColorearFilas()
        {
            for (int i = 0; i < dgvVehiculos.Rows.Count; i++)
            {
                if (i < _vehiculos.Count)
                {
                    var vehiculo = _vehiculos[i];
                    var ganancia = vehiculo.PrecioVenta - vehiculo.PrecioCompra;
                    
                    if (ganancia > 0)
                    {
                        dgvVehiculos.Rows[i].DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                    else if (ganancia < 0)
                    {
                        dgvVehiculos.Rows[i].DefaultCellStyle.BackColor = Color.LightCoral;
                    }
                    else
                    {
                        dgvVehiculos.Rows[i].DefaultCellStyle.BackColor = Color.LightYellow;
                    }
                    
                    // Resaltar veh�culos no disponibles
                    if (!vehiculo.Disponible)
                    {
                        dgvVehiculos.Rows[i].DefaultCellStyle.ForeColor = Color.Gray;
                        dgvVehiculos.Rows[i].DefaultCellStyle.Font = new Font(dgvVehiculos.Font, FontStyle.Strikeout);
                    }
                }
            }
        }

        private void dgvVehiculos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVehiculos.SelectedRows.Count > 0 && !_modoEdicion)
            {
                var filaSeleccionada = dgvVehiculos.SelectedRows[0];
                var idVehiculo = (int)filaSeleccionada.Cells["Id"].Value;
                
                _vehiculoSeleccionado = _vehiculos.FirstOrDefault(v => v.Id == idVehiculo);
                
                if (_vehiculoSeleccionado != null)
                {
                    CargarVehiculoEnFormulario(_vehiculoSeleccionado);
                    btnActualizar.Enabled = true;
                    btnEliminar.Enabled = true;
                }
            }
        }

        private void CargarVehiculoEnFormulario(Vehiculo vehiculo)
        {
            cmbMarca.SelectedValue = vehiculo.MarcaId;
            txtModelo.Text = vehiculo.Modelo;
            nudAno.Value = vehiculo.Ano;
            cmbColor.Text = vehiculo.Color;
            nudPrecioCompra.Value = vehiculo.PrecioCompra;
            nudPrecioVenta.Value = vehiculo.PrecioVenta;
            txtPlaca.Text = vehiculo.Placa ?? "";
            txtDescripcion.Text = vehiculo.Descripcion ?? "";
            chkDisponible.Checked = vehiculo.Disponible;
            
            CalcularGanancia(null, null);
        }

        private void LimpiarFormulario()
        {
            cmbMarca.SelectedIndex = -1;
            txtModelo.Text = "";
            nudAno.Value = 2023;
            cmbColor.SelectedIndex = -1;
            nudPrecioCompra.Value = 0;
            nudPrecioVenta.Value = 0;
            txtPlaca.Text = "";
            txtDescripcion.Text = "";
            chkDisponible.Checked = true;
            lblGanancia.Text = "Ganancia: Bs 0.00 (0.0%)";
            lblResumenMoneda.Text = "  VALORES EN DÓLARES (USD)\n\n  Compra:   $ 0.00\n  Venta:    $ 0.00\n  Ganancia: $ 0.00";
            lblGanancia.ForeColor = Color.Black;
        }

        private void HabilitarControles(bool habilitar)
        {
            cmbMarca.Enabled = habilitar;
            txtModelo.Enabled = habilitar;
            nudAno.Enabled = habilitar;
            cmbColor.Enabled = habilitar;
            nudPrecioCompra.Enabled = habilitar;
            nudPrecioVenta.Enabled = habilitar;
            txtPlaca.Enabled = habilitar;
            txtDescripcion.Enabled = habilitar;
            chkDisponible.Enabled = habilitar;
            nudTipoCambio.Enabled = true;
        }

        private void CalcularGanancia(object sender, EventArgs e)
        {
            var ganancia = nudPrecioVenta.Value - nudPrecioCompra.Value;
            var porcentaje = nudPrecioCompra.Value > 0 ? (ganancia / nudPrecioCompra.Value) * 100 : 0;

            lblGanancia.Text = $"Ganancia: Bs {ganancia:N2} ({porcentaje:F1}%)";
            lblResumenMoneda.Text =
                "  VALORES EN DÓLARES (USD)\n\n" +
                $"  Compra:   {FormatearMontoUsd(nudPrecioCompra.Value)}\n" +
                $"  Venta:    {FormatearMontoUsd(nudPrecioVenta.Value)}\n" +
                $"  Ganancia: {FormatearMontoUsd(ganancia)}";
            
            if (ganancia > 0)
            {
                lblGanancia.ForeColor = Color.Green;
            }
            else if (ganancia < 0)
            {
                lblGanancia.ForeColor = Color.Red;
            }
            else
            {
                lblGanancia.ForeColor = Color.Black;
            }
        }

        private void nudTipoCambio_ValueChanged(object sender, EventArgs e)
        {
            if (nudTipoCambio.Value <= 0)
            {
                return;
            }

            _tipoCambioUsd = nudTipoCambio.Value;
            CalcularGanancia(this, EventArgs.Empty);

            if (_vehiculos != null && _vehiculos.Count > 0)
            {
                _ = CargarVehiculos();
            }
        }

        private string FormatearMontoDual(decimal montoBs)
        {
            var montoUsd = _tipoCambioUsd > 0 ? montoBs / _tipoCambioUsd : 0;
            return $"Bs {montoBs:N2}    ||    USD $ {montoUsd:N2}";
        }

        private string FormatearMontoUsd(decimal montoBs)
        {
            var montoUsd = _tipoCambioUsd > 0 ? montoBs / _tipoCambioUsd : 0;
            return $"$ {montoUsd:N2}";
        }

        // Eventos de botones
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            _modoEdicion = true;
            _vehiculoSeleccionado = null;
            
            LimpiarFormulario();
            HabilitarControles(true);
            
            btnNuevo.Enabled = false;
            btnGuardar.Enabled = true;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCancelar.Enabled = true;
            
            txtModelo.Focus();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            try
            {
                var nuevoVehiculo = new Vehiculo
                {
                    MarcaId = (int)cmbMarca.SelectedValue,
                    Modelo = txtModelo.Text.Trim(),
                    Ano = (int)nudAno.Value,
                    Color = cmbColor.Text,
                    PrecioCompra = nudPrecioCompra.Value,
                    PrecioVenta = nudPrecioVenta.Value,
                    Placa = string.IsNullOrWhiteSpace(txtPlaca.Text) ? null : txtPlaca.Text.Trim(),
                    Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                    Disponible = chkDisponible.Checked
                };

                _context.Vehiculos.Add(nuevoVehiculo);
                await _context.SaveChangesAsync();

                MessageBox.Show("Vehículo guardado exitosamente.", "Éxito", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await CargarVehiculos();
                CancelarOperacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el vehículo: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (_vehiculoSeleccionado == null) return;

            _modoEdicion = true;
            HabilitarControles(true);
            
            btnNuevo.Enabled = false;
            btnGuardar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCancelar.Enabled = true;
            
            // Cambiar el texto del boton para confirmar la edicion
            btnActualizar.Text = "Confirmar";
            btnActualizar.Enabled = true;
            btnActualizar.BackColor = Color.Orange;
            btnActualizar.Click -= btnActualizar_Click;
            btnActualizar.Click += btnConfirmarActualizacion_Click;
            
            txtModelo.Focus();
        }

        private async void btnConfirmarActualizacion_Click(object? sender, EventArgs e)
        {
            if (_vehiculoSeleccionado == null || !ValidarFormulario()) return;

            try
            {
                _vehiculoSeleccionado.MarcaId = (int)cmbMarca.SelectedValue;
                _vehiculoSeleccionado.Modelo = txtModelo.Text.Trim();
                _vehiculoSeleccionado.Ano = (int)nudAno.Value;
                _vehiculoSeleccionado.Color = cmbColor.Text;
                _vehiculoSeleccionado.PrecioCompra = nudPrecioCompra.Value;
                _vehiculoSeleccionado.PrecioVenta = nudPrecioVenta.Value;
                _vehiculoSeleccionado.Placa = string.IsNullOrWhiteSpace(txtPlaca.Text) ? null : txtPlaca.Text.Trim();
                _vehiculoSeleccionado.Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim();
                _vehiculoSeleccionado.Disponible = chkDisponible.Checked;

                _context.Vehiculos.Update(_vehiculoSeleccionado);
                await _context.SaveChangesAsync();

                MessageBox.Show("Vehículo actualizado exitosamente.", "Éxito", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await CargarVehiculos();
                CancelarOperacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar el vehículo: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_vehiculoSeleccionado == null) return;

            // Verificar si el vehículo tiene ventas
            var tieneVentas = await _context.Ventas.AnyAsync(v => v.VehiculoId == _vehiculoSeleccionado.Id);
            
            if (tieneVentas)
            {
                MessageBox.Show("No se puede eliminar este vehículo porque tiene ventas registradas.", 
                    "No se puede eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Está seguro de eliminar el vehículo {_vehiculoSeleccionado.Marca?.Nombre} {_vehiculoSeleccionado.Modelo}?",
                "Confirmar eliminación", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    _context.Vehiculos.Remove(_vehiculoSeleccionado);
                    await _context.SaveChangesAsync();

                    MessageBox.Show("Vehículo eliminado exitosamente.", "Éxito", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    await CargarVehiculos();
                    LimpiarFormulario();
                    btnActualizar.Enabled = false;
                    btnEliminar.Enabled = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar el vehículo: {ex.Message}", 
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            CancelarOperacion();
        }

        private async void btnActualizarLista_Click(object sender, EventArgs e)
        {
            await CargarVehiculos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CancelarOperacion()
        {
            _modoEdicion = false;
            HabilitarControles(false);
            
            btnNuevo.Enabled = true;
            btnGuardar.Enabled = false;
            btnActualizar.Enabled = _vehiculoSeleccionado != null;
            btnEliminar.Enabled = _vehiculoSeleccionado != null;
            btnCancelar.Enabled = false;
            
            // Restaurar bot�n editar
            btnActualizar.Text = "Editar"; // ? CAMBIO: Vuelve al nombre claro
            btnActualizar.BackColor = Color.LightYellow;
            btnActualizar.Click -= btnConfirmarActualizacion_Click;
            btnActualizar.Click += btnActualizar_Click;
            
            if (_vehiculoSeleccionado != null)
            {
                CargarVehiculoEnFormulario(_vehiculoSeleccionado);
            }
            else
            {
                LimpiarFormulario();
            }
        }

        private bool ValidarFormulario()
        {
            if (cmbMarca.SelectedValue == null)
            {
                MessageBox.Show("Por favor, seleccione una marca.", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMarca.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                MessageBox.Show("Por favor, ingrese el modelo.", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtModelo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbColor.Text))
            {
                MessageBox.Show("Por favor, ingrese o seleccione un color.", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbColor.Focus();
                return false;
            }

            if (nudPrecioCompra.Value <= 0)
            {
                MessageBox.Show("El precio de compra debe ser mayor a cero.", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPrecioCompra.Focus();
                return false;
            }

            if (nudPrecioVenta.Value <= 0)
            {
                MessageBox.Show("El precio de venta debe ser mayor a cero.", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPrecioVenta.Focus();
                return false;
            }

            return true;
        }
    }
}