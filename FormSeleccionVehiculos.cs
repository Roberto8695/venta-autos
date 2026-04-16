using Microsoft.EntityFrameworkCore;
using RegistroVentasAutos.Data;
using RegistroVentasAutos.Models;

namespace RegistroVentasAutos
{
    public partial class FormSeleccionVehiculos : Form
    {
        private readonly int _marcaId;
        private readonly string _nombreMarca;
        private AppDbContext _context;
        private List<Vehiculo> _vehiculos;

        public FormSeleccionVehiculos(int marcaId, string nombreMarca)
        {
            InitializeComponent();
            _marcaId = marcaId;
            _nombreMarca = nombreMarca;
            _context = new AppDbContext();
            
            lblTitulo.Text = $"Vehículos de {_nombreMarca}";
            LoadVehiculos();
        }

        private async void LoadVehiculos()
        {
            try
            {
                _vehiculos = await _context.Vehiculos
                    .Where(v => v.MarcaId == _marcaId && v.Disponible)
                    .OrderBy(v => v.Modelo)
                    .ToListAsync();

                // Configurar el DataGridView
                dgvVehiculos.DataSource = _vehiculos.Select(v => new
                {
                    Id = v.Id,
                    Modelo = v.Modelo,
                    Ano = v.Ano,
                    Placa = v.Placa ?? "N/A",
                    Color = v.Color,
                    PrecioCompra = v.PrecioCompra.ToString("C"),
                    PrecioVenta = v.PrecioVenta.ToString("C"),
                    GananciaPotencial = v.GananciaPotencial.ToString("C"),
                    PorcentajeGanancia = v.PorcentajeGanancia.ToString("F1") + "%",
                    Descripcion = v.Descripcion ?? "Sin descripción"
                }).ToList();

                // Configurar columnas
                dgvVehiculos.Columns["Id"].Visible = false;
                dgvVehiculos.Columns["Modelo"].HeaderText = "Modelo";
                dgvVehiculos.Columns["Ano"].HeaderText = "Año";
                dgvVehiculos.Columns["Placa"].HeaderText = "Placa";
                dgvVehiculos.Columns["Color"].HeaderText = "Color";
                dgvVehiculos.Columns["PrecioCompra"].HeaderText = "Precio Compra";
                dgvVehiculos.Columns["PrecioVenta"].HeaderText = "Precio Venta";
                dgvVehiculos.Columns["GananciaPotencial"].HeaderText = "Ganancia Potencial";
                dgvVehiculos.Columns["PorcentajeGanancia"].HeaderText = "% Ganancia";
                dgvVehiculos.Columns["Descripcion"].HeaderText = "Descripción";

                // Configurar anchos de columnas
                dgvVehiculos.Columns["Modelo"].FillWeight = 100;
                dgvVehiculos.Columns["Ano"].FillWeight = 60;
                dgvVehiculos.Columns["Placa"].FillWeight = 90;
                dgvVehiculos.Columns["Color"].FillWeight = 80;
                dgvVehiculos.Columns["PrecioCompra"].FillWeight = 100;
                dgvVehiculos.Columns["PrecioVenta"].FillWeight = 100;
                dgvVehiculos.Columns["GananciaPotencial"].FillWeight = 120;
                dgvVehiculos.Columns["PorcentajeGanancia"].FillWeight = 90;
                dgvVehiculos.Columns["Descripcion"].FillWeight = 150;

                // Colorear filas según ganancia
                for (int i = 0; i < dgvVehiculos.Rows.Count; i++)
                {
                    var vehiculo = _vehiculos[i];
                    if (vehiculo.GananciaPotencial > 0)
                    {
                        dgvVehiculos.Rows[i].DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                    else if (vehiculo.GananciaPotencial < 0)
                    {
                        dgvVehiculos.Rows[i].DefaultCellStyle.BackColor = Color.LightCoral;
                    }
                    else
                    {
                        dgvVehiculos.Rows[i].DefaultCellStyle.BackColor = Color.LightYellow;
                    }
                }

                btnVender.Enabled = _vehiculos.Any();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los vehículos: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVender_Click(object sender, EventArgs e)
        {
            if (dgvVehiculos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione un vehículo para vender.", 
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedRow = dgvVehiculos.SelectedRows[0];
            int vehiculoId = (int)selectedRow.Cells["Id"].Value;
            
            var vehiculo = _vehiculos.FirstOrDefault(v => v.Id == vehiculoId);
            if (vehiculo != null)
            {
                var formVenta = new FormRegistroVenta(vehiculo);
                if (formVenta.ShowDialog() == DialogResult.OK)
                {
                    // Recargar la lista de vehículos después de una venta exitosa
                    LoadVehiculos();
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}