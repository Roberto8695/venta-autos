using RegistroVentasAutos.Data;
using RegistroVentasAutos.Models;

namespace RegistroVentasAutos
{
    public partial class FormRegistroVenta : Form
    {
        private readonly Vehiculo _vehiculo;
        private AppDbContext _context;

        public FormRegistroVenta(Vehiculo vehiculo)
        {
            InitializeComponent();
            _vehiculo = vehiculo;
            _context = new AppDbContext();
            
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Mostrar información del vehículo
            lblModelo.Text = _vehiculo.Modelo;
            lblAno.Text = _vehiculo.Ano.ToString();
            lblPlaca.Text = _vehiculo.Placa ?? "N/A";
            lblColor.Text = _vehiculo.Color;
            lblPrecioOriginal.Text = $"Compra: {_vehiculo.PrecioCompra:C}\nSugerido: {_vehiculo.PrecioVenta:C}";

            // Configurar valores predeterminados
            dtpFechaVenta.Value = DateTime.Now;
            txtPrecioVenta.Text = _vehiculo.PrecioVenta.ToString("F2");
            cmbFormaPago.SelectedIndex = 0; // Efectivo por defecto

            // Agregar evento para calcular ganancia en tiempo real
            txtPrecioVenta.TextChanged += CalcularGanancia;

            // Enfocar el campo de nombre del cliente
            txtNombreCliente.Focus();
            
            // Calcular ganancia inicial
            CalcularGanancia(null, null);
        }

        private void CalcularGanancia(object sender, EventArgs e)
        {
            try
            {
                if (decimal.TryParse(txtPrecioVenta.Text, out decimal precioVenta))
                {
                    decimal ganancia = precioVenta - _vehiculo.PrecioCompra;
                    decimal porcentaje = _vehiculo.PrecioCompra > 0 ? (ganancia / _vehiculo.PrecioCompra) * 100 : 0;
                    
                    // Mostrar la ganancia en el label del precio (reutilizamos un label o creamos uno nuevo)
                    this.Text = $"Registro de Venta - Ganancia: {ganancia:C} ({porcentaje:F1}%)";
                    
                    // Cambiar color del formulario según ganancia
                    if (ganancia > 0)
                    {
                        txtPrecioVenta.BackColor = Color.LightGreen;
                    }
                    else if (ganancia < 0)
                    {
                        txtPrecioVenta.BackColor = Color.LightCoral;
                    }
                    else
                    {
                        txtPrecioVenta.BackColor = Color.White;
                    }
                }
                else
                {
                    txtPrecioVenta.BackColor = Color.White;
                    this.Text = "Registro de Venta";
                }
            }
            catch
            {
                txtPrecioVenta.BackColor = Color.White;
                this.Text = "Registro de Venta";
            }
        }

        private void btnGuardarVenta_Click(object sender, EventArgs e)
        {
            if (ValidarDatos())
            {
                try
                {
                    var venta = new Venta
                    {
                        VehiculoId = _vehiculo.Id,
                        FechaVenta = dtpFechaVenta.Value,
                        NombreCliente = txtNombreCliente.Text.Trim(),
                        TelefonoCliente = string.IsNullOrWhiteSpace(txtTelefonoCliente.Text) ? null : txtTelefonoCliente.Text.Trim(),
                        EmailCliente = string.IsNullOrWhiteSpace(txtEmailCliente.Text) ? null : txtEmailCliente.Text.Trim(),
                        PrecioVenta = decimal.Parse(txtPrecioVenta.Text),
                        FormaPago = cmbFormaPago.SelectedItem?.ToString() ?? "Efectivo",
                        Notas = string.IsNullOrWhiteSpace(txtNotas.Text) ? null : txtNotas.Text.Trim()
                    };

                    _context.Ventas.Add(venta);

                    // Marcar el vehículo como no disponible
                    _vehiculo.Disponible = false;
                    _context.Vehiculos.Update(_vehiculo);

                    _context.SaveChanges();

                    MessageBox.Show("¡Venta registrada exitosamente!", "Éxito", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar la venta: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidarDatos()
        {
            // Validar nombre del cliente
            if (string.IsNullOrWhiteSpace(txtNombreCliente.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre del cliente.", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCliente.Focus();
                return false;
            }

            // Validar precio de venta
            if (!decimal.TryParse(txtPrecioVenta.Text, out decimal precioVenta) || precioVenta <= 0)
            {
                MessageBox.Show("Por favor, ingrese un precio de venta válido.", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioVenta.Focus();
                return false;
            }

            // Validar email si se proporcionó
            if (!string.IsNullOrWhiteSpace(txtEmailCliente.Text))
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(txtEmailCliente.Text);
                    if (addr.Address != txtEmailCliente.Text.Trim())
                    {
                        throw new FormatException();
                    }
                }
                catch
                {
                    MessageBox.Show("Por favor, ingrese un email válido o déjelo vacío.", "Validación", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmailCliente.Focus();
                    return false;
                }
            }

            // Validar fecha
            if (dtpFechaVenta.Value > DateTime.Now)
            {
                MessageBox.Show("La fecha de venta no puede ser futura.", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaVenta.Focus();
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}