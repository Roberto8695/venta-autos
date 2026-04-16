using Microsoft.EntityFrameworkCore;
using RegistroVentasAutos.Data;
using RegistroVentasAutos.Models;

namespace RegistroVentasAutos
{
    public partial class FormTodasVentas : Form
    {
        private AppDbContext _context;
        private List<Venta> _ventas;

        public FormTodasVentas()
        {
            InitializeComponent();
            _context = new AppDbContext();
            
            InitializeForm();
            LoadVentas();
        }

        private void InitializeForm()
        {
            // Configurar fechas predeterminadas (�ltimo mes)
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpHasta.Value = DateTime.Now;
        }

        private async void LoadVentas(DateTime? fechaDesde = null, DateTime? fechaHasta = null)
        {
            try
            {
                var query = _context.Ventas
                    .Include(v => v.Vehiculo)
                        .ThenInclude(vh => vh.Marca)
                    .AsQueryable();

                // Aplicar filtros de fecha si se especifican
                if (fechaDesde.HasValue)
                {
                    query = query.Where(v => v.FechaVenta.Date >= fechaDesde.Value.Date);
                }

                if (fechaHasta.HasValue)
                {
                    query = query.Where(v => v.FechaVenta.Date <= fechaHasta.Value.Date);
                }

                _ventas = await query.OrderByDescending(v => v.FechaVenta).ToListAsync();

                // Configurar el DataGridView con informaci�n de ganancias
                dgvVentas.DataSource = _ventas.Select(v => new
                {
                    Id = v.Id,
                    Fecha = v.FechaVenta.ToString("dd/MM/yyyy"),
                    Cliente = v.NombreCliente,
                    Telefono = v.TelefonoCliente ?? "N/A",
                    Email = v.EmailCliente ?? "N/A",
                    Marca = v.Vehiculo.Marca.Nombre,
                    Modelo = v.Vehiculo.Modelo,
                    Ano = v.Vehiculo.Ano,
                    Placa = v.Vehiculo.Placa ?? "N/A",
                    Color = v.Vehiculo.Color,
                    PrecioCompra = v.Vehiculo.PrecioCompra.ToString("C"),
                    PrecioVenta = v.PrecioVenta.ToString("C"),
                    GananciaReal = v.GananciaReal.ToString("C"),
                    PorcentajeGanancia = v.PorcentajeGananciaReal.ToString("F1") + "%",
                    EstadoGanancia = v.EstadoGanancia,
                    FormaPago = v.FormaPago,
                    Notas = v.Notas ?? "Sin notas"
                }).ToList();

                // Configurar columnas
                ConfigurarColumnas();

                // Colorear filas seg�n ganancia
                for (int i = 0; i < dgvVentas.Rows.Count; i++)
                {
                    var venta = _ventas[i];
                    if (venta.GananciaReal > 0)
                    {
                        dgvVentas.Rows[i].DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                    else if (venta.GananciaReal < 0)
                    {
                        dgvVentas.Rows[i].DefaultCellStyle.BackColor = Color.LightCoral;
                    }
                    else
                    {
                        dgvVentas.Rows[i].DefaultCellStyle.BackColor = Color.LightYellow;
                    }
                }

                // Actualizar totales
                ActualizarTotales();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar las ventas: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dgvVentas.Columns.Count == 0) return;

            dgvVentas.Columns["Id"].Visible = false;
            dgvVentas.Columns["Fecha"].HeaderText = "Fecha";
            dgvVentas.Columns["Cliente"].HeaderText = "Cliente";
            dgvVentas.Columns["Telefono"].HeaderText = "Teléfono";
            dgvVentas.Columns["Email"].HeaderText = "Email";
            dgvVentas.Columns["Marca"].HeaderText = "Marca";
            dgvVentas.Columns["Modelo"].HeaderText = "Modelo";
            dgvVentas.Columns["Ano"].HeaderText = "Año";
            dgvVentas.Columns["Placa"].HeaderText = "Placa";
            dgvVentas.Columns["Color"].HeaderText = "Color";
            dgvVentas.Columns["PrecioCompra"].HeaderText = "Precio Compra";
            dgvVentas.Columns["PrecioVenta"].HeaderText = "Precio Venta";
            dgvVentas.Columns["GananciaReal"].HeaderText = "Ganancia";
            dgvVentas.Columns["PorcentajeGanancia"].HeaderText = "% Ganancia";
            dgvVentas.Columns["EstadoGanancia"].HeaderText = "Estado";
            dgvVentas.Columns["FormaPago"].HeaderText = "Forma de Pago";
            dgvVentas.Columns["Notas"].HeaderText = "Notas";

            // Ajustar anchos de columnas
            dgvVentas.Columns["Fecha"].FillWeight = 70;
            dgvVentas.Columns["Cliente"].FillWeight = 100;
            dgvVentas.Columns["Telefono"].FillWeight = 80;
            dgvVentas.Columns["Email"].FillWeight = 100;
            dgvVentas.Columns["Marca"].FillWeight = 70;
            dgvVentas.Columns["Modelo"].FillWeight = 80;
            dgvVentas.Columns["Ano"].FillWeight = 50;
            dgvVentas.Columns["Placa"].FillWeight = 70;
            dgvVentas.Columns["Color"].FillWeight = 60;
            dgvVentas.Columns["PrecioCompra"].FillWeight = 90;
            dgvVentas.Columns["PrecioVenta"].FillWeight = 90;
            dgvVentas.Columns["GananciaReal"].FillWeight = 90;
            dgvVentas.Columns["PorcentajeGanancia"].FillWeight = 80;
            dgvVentas.Columns["EstadoGanancia"].FillWeight = 80;
            dgvVentas.Columns["FormaPago"].FillWeight = 90;
            dgvVentas.Columns["Notas"].FillWeight = 100;
        }

        private void ActualizarTotales()
        {
            if (_ventas == null) 
            {
                lblTotalVentas.Text = "Total Ventas: 0 | Monto Ventas: $0.00";
                lblMontoTotal.Text = "Monto Compras: $0.00";
                lblGananciaTotal.Text = "Ganancia Total: $0.00";
                lblPorcentajeGanancia.Text = "Margen: 0.0%";
                return;
            }

            int totalVentas = _ventas.Count;
            decimal montoTotalVentas = _ventas.Sum(v => v.PrecioVenta);
            decimal montoTotalCompras = _ventas.Sum(v => v.Vehiculo.PrecioCompra);
            decimal gananciaTotal = montoTotalVentas - montoTotalCompras;
            decimal porcentajeMargen = montoTotalVentas > 0 ? (gananciaTotal / montoTotalVentas) * 100 : 0;

            // Contar ventas con ganancia positiva, negativa y sin ganancia
            int ventasConGanancia = _ventas.Count(v => v.GananciaReal > 0);
            int ventasConPerdida = _ventas.Count(v => v.GananciaReal < 0);
            int ventasSinGanancia = _ventas.Count(v => v.GananciaReal == 0);

            // Actualizar los labels
            lblTotalVentas.Text = $"Total Ventas: {totalVentas} | Monto Ventas: {montoTotalVentas:C}";
            lblMontoTotal.Text = $"Monto Compras: {montoTotalCompras:C} ";
            lblGananciaTotal.Text = $" Ganancia Total: {gananciaTotal:C}";
            lblPorcentajeGanancia.Text = $"Margen: {porcentajeMargen:F1}%";
            
            // Cambiar color seg�n ganancia total
            if (gananciaTotal > 0)
            {
                lblGananciaTotal.ForeColor = Color.Green;
                lblPorcentajeGanancia.ForeColor = Color.DarkGreen;
            }
            else if (gananciaTotal < 0)
            {
                lblGananciaTotal.ForeColor = Color.Red;
                lblPorcentajeGanancia.ForeColor = Color.DarkRed;
            }
            else
            {
                lblGananciaTotal.ForeColor = Color.Black;
                lblPorcentajeGanancia.ForeColor = Color.Black;
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser mayor a la fecha 'Hasta'.", 
                    "Validaci�n", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadVentas(dtpDesde.Value.Date, dtpHasta.Value.Date);
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpHasta.Value = DateTime.Now;
            LoadVentas();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            LoadVentas(dtpDesde.Value.Date, dtpHasta.Value.Date);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ── Ver detalle de venta ──────────────────────────────────────────

        private void btnVerDetalle_Click(object sender, EventArgs e)
        {
            AbrirDetalleSeleccionado();
        }

        private void dgvVentas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                AbrirDetalleSeleccionado();
        }

        private void AbrirDetalleSeleccionado()
        {
            try
            {
                if (dgvVentas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecciona una venta para ver su detalle.",
                        "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int rowIndex = dgvVentas.SelectedRows[0].Index;
                if (rowIndex < 0 || rowIndex >= _ventas.Count) return;

                var venta = _ventas[rowIndex];
                using var detalle = new FormDetalleVenta(venta);
                detalle.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir detalle: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvVentas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecciona una venta para eliminar.",
                        "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int rowIndex = dgvVentas.SelectedRows[0].Index;
                if (rowIndex < 0 || rowIndex >= _ventas.Count) return;

                var venta = _ventas[rowIndex];

                var diagResult = MessageBox.Show(
                    $"¿Estás seguro de que deseas eliminar la venta del vehículo {venta.Vehiculo.Marca.Nombre} {venta.Vehiculo.Modelo} a {venta.NombreCliente}?\n\nEsta acción devolverá el vehículo al stock.", 
                    "Confirmar Eliminación", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Warning);
                
                if (diagResult == DialogResult.Yes)
                {
                    // Devolver el vehiculo al stock
                    venta.Vehiculo.Disponible = true;
                    _context.Vehiculos.Update(venta.Vehiculo);

                    // Eliminar la venta
                    _context.Ventas.Remove(venta);
                    await _context.SaveChangesAsync();
                    
                    // Actualizar el form principal
                    if (this.Owner is Form1 form1)
                    {
                        await form1.RefreshMetricsAsync();
                    }

                    MessageBox.Show("Venta eliminada correctamente y el vehículo ha regresado al stock.", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    LoadVentas(dtpDesde.Value.Date, dtpHasta.Value.Date);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar la venta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}