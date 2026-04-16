namespace RegistroVentasAutos
{
    partial class FormGestionVehiculos
    {
        private System.ComponentModel.IContainer components = null;

        // ── Controles existentes (nombres conservados) ─────────────────────
        private System.Windows.Forms.DataGridView    dgvVehiculos;
        private System.Windows.Forms.GroupBox        gbDetalles;
        private System.Windows.Forms.GroupBox        gbBotones;
        private System.Windows.Forms.Label           lblTitulo;

        // Campos del formulario de detalle
        private System.Windows.Forms.ComboBox        cmbMarca;
        private System.Windows.Forms.TextBox         txtModelo;
        private System.Windows.Forms.NumericUpDown   nudAno;
        private System.Windows.Forms.ComboBox        cmbColor;
        private System.Windows.Forms.NumericUpDown   nudPrecioCompra;
        private System.Windows.Forms.NumericUpDown   nudPrecioVenta;
        private System.Windows.Forms.NumericUpDown   nudTipoCambio;
        private System.Windows.Forms.TextBox         txtPlaca;
        private System.Windows.Forms.TextBox         txtDescripcion;
        private System.Windows.Forms.CheckBox        chkDisponible;
        private System.Windows.Forms.Label           lblMarca;
        private System.Windows.Forms.Label           lblModelo;
        private System.Windows.Forms.Label           lblAno;
        private System.Windows.Forms.Label           lblColor;
        private System.Windows.Forms.Label           lblPrecioCompra;
        private System.Windows.Forms.Label           lblPrecioVenta;
        private System.Windows.Forms.Label           lblTipoCambio;
        private System.Windows.Forms.Label           lblPlaca;
        private System.Windows.Forms.Label           lblDescripcion;
        private System.Windows.Forms.Label           lblGanancia;
        private System.Windows.Forms.Label           lblResumenMoneda;

        // Botones de acción
        private System.Windows.Forms.Button          btnNuevo;
        private System.Windows.Forms.Button          btnGuardar;
        private System.Windows.Forms.Button          btnActualizar;
        private System.Windows.Forms.Button          btnEliminar;
        private System.Windows.Forms.Button          btnCancelar;
        private System.Windows.Forms.Button          btnCerrar;
        private System.Windows.Forms.Button          btnActualizarLista;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // ── Tema ───────────────────────────────────────────────────────
            var bgColor     = System.Drawing.Color.FromArgb(244, 246, 248);
            var headerColor = System.Drawing.Color.FromArgb(21, 37, 66);
            var cardWhite   = System.Drawing.Color.White;
            var divider     = System.Drawing.Color.FromArgb(229, 231, 235);
            var textPrimary = System.Drawing.Color.FromArgb(31, 41, 55);
            var textGray    = System.Drawing.Color.FromArgb(107, 114, 128);
            var accentBlue  = System.Drawing.Color.FromArgb(41, 128, 185);
            var accentGreen = System.Drawing.Color.FromArgb(39, 174, 96);
            var accentRed   = System.Drawing.Color.FromArgb(231, 76, 60);
            var accentAmber = System.Drawing.Color.FromArgb(230, 126, 34);
            var fontUI      = new System.Drawing.Font("Segoe UI", 9F);
            var fontBold    = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            var fontSmall   = new System.Drawing.Font("Segoe UI", 8F);

            // ── Instancias ──────────────────────────────────────────────────
            lblTitulo        = new System.Windows.Forms.Label();
            dgvVehiculos     = new System.Windows.Forms.DataGridView();
            gbDetalles       = new System.Windows.Forms.GroupBox();
            gbBotones        = new System.Windows.Forms.GroupBox();
            cmbMarca         = new System.Windows.Forms.ComboBox();
            txtModelo        = new System.Windows.Forms.TextBox();
            nudAno           = new System.Windows.Forms.NumericUpDown();
            cmbColor         = new System.Windows.Forms.ComboBox();
            nudPrecioCompra  = new System.Windows.Forms.NumericUpDown();
            nudPrecioVenta   = new System.Windows.Forms.NumericUpDown();
            nudTipoCambio    = new System.Windows.Forms.NumericUpDown();
            txtPlaca         = new System.Windows.Forms.TextBox();
            txtDescripcion   = new System.Windows.Forms.TextBox();
            chkDisponible    = new System.Windows.Forms.CheckBox();
            lblMarca         = new System.Windows.Forms.Label();
            lblModelo        = new System.Windows.Forms.Label();
            lblAno           = new System.Windows.Forms.Label();
            lblColor         = new System.Windows.Forms.Label();
            lblPrecioCompra  = new System.Windows.Forms.Label();
            lblPrecioVenta   = new System.Windows.Forms.Label();
            lblTipoCambio    = new System.Windows.Forms.Label();
            lblPlaca         = new System.Windows.Forms.Label();
            lblDescripcion   = new System.Windows.Forms.Label();
            lblGanancia      = new System.Windows.Forms.Label();
            lblResumenMoneda = new System.Windows.Forms.Label();
            btnNuevo         = new System.Windows.Forms.Button();
            btnGuardar       = new System.Windows.Forms.Button();
            btnActualizar    = new System.Windows.Forms.Button();
            btnEliminar      = new System.Windows.Forms.Button();
            btnCancelar      = new System.Windows.Forms.Button();
            btnCerrar        = new System.Windows.Forms.Button();
            btnActualizarLista = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAno).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioCompra).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioVenta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTipoCambio).BeginInit();
            SuspendLayout();

            // ──────────────────────────────────────────────────────────────
            //  lblTitulo  (oculto — reemplazado por header moderno)
            // ──────────────────────────────────────────────────────────────
            lblTitulo.Name    = "lblTitulo";
            lblTitulo.Visible = false;
            lblTitulo.Dock    = System.Windows.Forms.DockStyle.Top;
            lblTitulo.Text    = "AUTO VENTA GABRIEL - Gestión de Vehículos";

            // ──────────────────────────────────────────────────────────────
            //  HEADER  (DockStyle.Top)
            // ──────────────────────────────────────────────────────────────
            var pnlHeader = new System.Windows.Forms.Panel
            {
                BackColor = headerColor,
                Dock      = System.Windows.Forms.DockStyle.Top,
                Height    = 64
            };
            pnlHeader.Controls.Add(new System.Windows.Forms.Label
            {
                Text      = "🚗  Gestión de Vehículos",
                Font      = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.Transparent,
                Dock      = System.Windows.Forms.DockStyle.Left,
                Width     = 400,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding   = new System.Windows.Forms.Padding(18, 0, 0, 0)
            });
            pnlHeader.Controls.Add(new System.Windows.Forms.Label
            {
                Text      = "Administración de inventario automotriz",
                Font      = new System.Drawing.Font("Segoe UI", 8.5F),
                ForeColor = System.Drawing.Color.FromArgb(160, 190, 220),
                BackColor = System.Drawing.Color.Transparent,
                Dock      = System.Windows.Forms.DockStyle.Right,
                Width     = 320,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                Padding   = new System.Windows.Forms.Padding(0, 0, 18, 0)
            });

            // ──────────────────────────────────────────────────────────────
            //  PANEL DE DETALLE  (DockStyle.Right, 310px)
            // ──────────────────────────────────────────────────────────────
            var pnlRight = new System.Windows.Forms.Panel
            {
                BackColor = cardWhite,
                Dock      = System.Windows.Forms.DockStyle.Right,
                Width     = 310,
                Padding   = new System.Windows.Forms.Padding(0)
            };
            pnlRight.Paint += (s, e) =>
            {
                using var p = new System.Drawing.Pen(divider, 1);
                e.Graphics.DrawLine(p, 0, 0, 0, pnlRight.Height);
            };

            // ─ Sub-header del panel derecho
            var pnlRightHeader = new System.Windows.Forms.Panel
            {
                BackColor = System.Drawing.Color.FromArgb(37, 55, 90),
                Dock      = System.Windows.Forms.DockStyle.Top,
                Height    = 42
            };
            pnlRightHeader.Controls.Add(new System.Windows.Forms.Label
            {
                Text      = "📋  Detalles del Vehículo",
                Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.Transparent,
                Dock      = System.Windows.Forms.DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding   = new System.Windows.Forms.Padding(14, 0, 0, 0)
            });

            // ─ Área de scroll para los campos
            var pnlRightScroll = new System.Windows.Forms.Panel
            {
                AutoScroll = true,
                Dock       = System.Windows.Forms.DockStyle.Fill,
                BackColor  = cardWhite,
                Padding    = new System.Windows.Forms.Padding(0)
            };

            // ─ Configurar GroupBox gbDetalles (invisible, solo para no
            //   romper referencias en Form1.cs)
            gbDetalles.Name    = "gbDetalles";
            gbDetalles.Visible = false;
            gbDetalles.Controls.Add(cmbMarca);
            gbDetalles.Controls.Add(txtModelo);
            gbDetalles.Controls.Add(nudAno);
            gbDetalles.Controls.Add(cmbColor);
            gbDetalles.Controls.Add(nudPrecioCompra);
            gbDetalles.Controls.Add(nudPrecioVenta);
            gbDetalles.Controls.Add(nudTipoCambio);
            gbDetalles.Controls.Add(txtPlaca);
            gbDetalles.Controls.Add(txtDescripcion);
            gbDetalles.Controls.Add(chkDisponible);
            gbDetalles.Controls.Add(lblMarca);
            gbDetalles.Controls.Add(lblModelo);
            gbDetalles.Controls.Add(lblAno);
            gbDetalles.Controls.Add(lblColor);
            gbDetalles.Controls.Add(lblPrecioCompra);
            gbDetalles.Controls.Add(lblPrecioVenta);
            gbDetalles.Controls.Add(lblTipoCambio);
            gbDetalles.Controls.Add(lblPlaca);
            gbDetalles.Controls.Add(lblDescripcion);
            gbDetalles.Controls.Add(lblGanancia);
            gbDetalles.Controls.Add(lblResumenMoneda);
            gbDetalles.Text = "Detalles del Vehículo";

            // ─ Inicializar controles de edición (misma lógica/eventos)
            SetupFormControls();

            // ─ Construir formulario visual moderno dentro de pnlRightScroll
            int fy   = 12;   // Y acumulador
            int lw   = 110;  // Ancho del label
            int fw   = 162;  // Ancho del campo
            int lx   = 14;   // X del label
            int fx   = 132;  // X del campo
            int rowH = 44;   // Alto por fila

            // Helper para agregar una fila al scroll
            void AddRow(System.Windows.Forms.Label lbl, System.Windows.Forms.Control ctrl,
                        int extraCtrlH = 0)
            {
                lbl.Font      = fontSmall;
                lbl.ForeColor = textGray;
                lbl.BackColor = cardWhite;
                lbl.AutoSize  = false;
                lbl.Location  = new System.Drawing.Point(lx, fy + 4);
                lbl.Size      = new System.Drawing.Size(lw, 14);
                lbl.TextAlign = System.Drawing.ContentAlignment.TopLeft;

                ctrl.Font     = fontUI;
                ctrl.Location = new System.Drawing.Point(fx, fy);
                ctrl.Size     = new System.Drawing.Size(fw, extraCtrlH > 0 ? extraCtrlH : 24);

                pnlRightScroll.Controls.Add(lbl);
                pnlRightScroll.Controls.Add(ctrl);
                fy += extraCtrlH > 0 ? extraCtrlH + 10 : rowH;
            }

            // Separador visual entre secciones
            void AddSeparator(string titulo)
            {
                var lSep = new System.Windows.Forms.Label
                {
                    Text      = titulo,
                    Font      = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold),
                    ForeColor = accentBlue,
                    BackColor = System.Drawing.Color.FromArgb(237, 244, 252),
                    AutoSize  = false,
                    Location  = new System.Drawing.Point(0, fy),
                    Size      = new System.Drawing.Size(310, 20),
                    TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                    Padding   = new System.Windows.Forms.Padding(14, 0, 0, 0)
                };
                pnlRightScroll.Controls.Add(lSep);
                fy += 24;
            }

            // ─ Sección: Identificación
            AddSeparator("  IDENTIFICACIÓN");
            AddRow(lblMarca,   cmbMarca);
            AddRow(lblModelo,  txtModelo);
            AddRow(lblAno,     nudAno);

            // ─ Sección: Características
            AddSeparator("  CARACTERÍSTICAS");
            AddRow(lblColor,  cmbColor);
            AddRow(lblPlaca,  txtPlaca);

            // ─ Sección: Precios
            AddSeparator("  PRECIOS");
            AddRow(lblPrecioCompra, nudPrecioCompra);
            AddRow(lblPrecioVenta,  nudPrecioVenta);
            AddRow(lblTipoCambio,   nudTipoCambio);

            // Resumen de conversión de monedas
            lblResumenMoneda.Font      = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            lblResumenMoneda.ForeColor = System.Drawing.Color.FromArgb(20, 58, 93);
            lblResumenMoneda.BackColor = System.Drawing.Color.FromArgb(232, 244, 255);
            lblResumenMoneda.AutoSize  = false;
            lblResumenMoneda.Location  = new System.Drawing.Point(0, fy);
            lblResumenMoneda.Size      = new System.Drawing.Size(310, 100);
            lblResumenMoneda.Text      = "  VALORES EN DÓLARES (USD)\n\n  Compra:   $ 0.00\n  Venta:    $ 0.00\n  Ganancia: $ 0.00";
            lblResumenMoneda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblResumenMoneda.Padding    = new System.Windows.Forms.Padding(14, 0, 0, 0);
            pnlRightScroll.Controls.Add(lblResumenMoneda);
            fy += 108;

            // ─ lblGanancia (ancho completo)
            lblGanancia.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblGanancia.ForeColor = accentGreen;
            lblGanancia.BackColor = System.Drawing.Color.FromArgb(237, 252, 244);
            lblGanancia.AutoSize  = false;
            lblGanancia.Location  = new System.Drawing.Point(0, fy);
            lblGanancia.Size      = new System.Drawing.Size(310, 28);
            lblGanancia.Text      = "  Ganancia: Bs 0,00 (0,0%)";
            lblGanancia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            pnlRightScroll.Controls.Add(lblGanancia);
            fy += 36;

            // ─ Sección: Estado
            AddSeparator("  ESTADO");

            // chkDisponible moderno
            chkDisponible.Font     = fontUI;
            chkDisponible.ForeColor = textPrimary;
            chkDisponible.BackColor = cardWhite;
            chkDisponible.Location  = new System.Drawing.Point(lx, fy);
            chkDisponible.Size      = new System.Drawing.Size(140, 24);
            chkDisponible.Text      = "Disponible para venta";
            chkDisponible.Checked   = true;
            chkDisponible.Name      = "chkDisponible";
            pnlRightScroll.Controls.Add(chkDisponible);
            fy += 36;

            // ─ Descripción
            AddSeparator("  DESCRIPCIÓN / NOTAS");
            AddRow(lblDescripcion, txtDescripcion, 64);

            // ─ Botones de Acción (al fondo del panel derecho)
            gbBotones.Name      = "gbBotones";
            gbBotones.Text      = "Acciones";
            gbBotones.Visible   = false;   // oculto — usamos panel de botones moderno

            var pnlAcciones = new System.Windows.Forms.Panel
            {
                BackColor = cardWhite,
                Dock      = System.Windows.Forms.DockStyle.Bottom,
                Height    = 130,
                Padding   = new System.Windows.Forms.Padding(10, 8, 10, 8)
            };
            pnlAcciones.Paint += (s, e) =>
            {
                using var p = new System.Drawing.Pen(divider, 1);
                e.Graphics.DrawLine(p, 0, 0, pnlAcciones.Width, 0);
            };

            // ── Fila 1: Nuevo · Guardar
            int bw = 130, bh = 34, bx1 = 10, bx2 = 150, by1 = 10, by2 = 52;

            btnNuevo.Text      = "➕  Nuevo";
            btnNuevo.Name      = "btnNuevo";
            btnNuevo.Font      = fontBold;
            btnNuevo.BackColor = accentGreen;
            btnNuevo.ForeColor = System.Drawing.Color.White;
            btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevo.Location  = new System.Drawing.Point(bx1, by1);
            btnNuevo.Size      = new System.Drawing.Size(bw, bh);
            btnNuevo.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click    += new System.EventHandler(btnNuevo_Click);

            btnGuardar.Text      = "💾  Guardar";
            btnGuardar.Name      = "btnGuardar";
            btnGuardar.Font      = fontBold;
            btnGuardar.BackColor = accentBlue;
            btnGuardar.ForeColor = System.Drawing.Color.White;
            btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardar.Location  = new System.Drawing.Point(bx2, by1);
            btnGuardar.Size      = new System.Drawing.Size(bw, bh);
            btnGuardar.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click    += new System.EventHandler(btnGuardar_Click);

            // ── Fila 2: Editar · Eliminar
            btnActualizar.Text      = "✏️  Editar";
            btnActualizar.Name      = "btnActualizar";
            btnActualizar.Font      = fontBold;
            btnActualizar.BackColor = accentAmber;
            btnActualizar.ForeColor = System.Drawing.Color.White;
            btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnActualizar.Location  = new System.Drawing.Point(bx1, by2);
            btnActualizar.Size      = new System.Drawing.Size(bw, bh);
            btnActualizar.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.Click    += new System.EventHandler(btnActualizar_Click);

            btnEliminar.Text      = "🗑️  Eliminar";
            btnEliminar.Name      = "btnEliminar";
            btnEliminar.Font      = fontBold;
            btnEliminar.BackColor = accentRed;
            btnEliminar.ForeColor = System.Drawing.Color.White;
            btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminar.Location  = new System.Drawing.Point(bx2, by2);
            btnEliminar.Size      = new System.Drawing.Size(bw, bh);
            btnEliminar.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click    += new System.EventHandler(btnEliminar_Click);

            // ── Fila 3: Cancelar · Refrescar
            btnCancelar.Text      = "✖  Cancelar";
            btnCancelar.Name      = "btnCancelar";
            btnCancelar.Font      = fontUI;
            btnCancelar.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancelar.Location  = new System.Drawing.Point(bx1, 94);
            btnCancelar.Size      = new System.Drawing.Size(bw, 28);
            btnCancelar.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnCancelar.FlatAppearance.BorderColor = divider;
            btnCancelar.FlatAppearance.BorderSize  = 1;
            btnCancelar.Click    += new System.EventHandler(btnCancelar_Click);

            btnActualizarLista.Text      = "🔄  Refrescar";
            btnActualizarLista.Name      = "btnActualizarLista";
            btnActualizarLista.Font      = fontUI;
            btnActualizarLista.ForeColor = accentBlue;
            btnActualizarLista.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnActualizarLista.Location  = new System.Drawing.Point(bx2, 94);
            btnActualizarLista.Size      = new System.Drawing.Size(bw, 28);
            btnActualizarLista.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnActualizarLista.FlatAppearance.BorderColor = accentBlue;
            btnActualizarLista.FlatAppearance.BorderSize  = 1;
            btnActualizarLista.Click    += new System.EventHandler(btnActualizarLista_Click);

            pnlAcciones.Controls.Add(btnNuevo);
            pnlAcciones.Controls.Add(btnGuardar);
            pnlAcciones.Controls.Add(btnActualizar);
            pnlAcciones.Controls.Add(btnEliminar);
            pnlAcciones.Controls.Add(btnCancelar);
            pnlAcciones.Controls.Add(btnActualizarLista);

            // ── Ensamblar panel derecho
            pnlRight.Controls.Add(pnlRightScroll);   // Fill
            pnlRight.Controls.Add(pnlAcciones);       // Bottom
            pnlRight.Controls.Add(pnlRightHeader);    // Top

            // ──────────────────────────────────────────────────────────────
            //  BARRA INFERIOR con botón Cerrar
            // ──────────────────────────────────────────────────────────────
            var pnlBottomBar = new System.Windows.Forms.Panel
            {
                BackColor = cardWhite,
                Dock      = System.Windows.Forms.DockStyle.Bottom,
                Height    = 48
            };
            pnlBottomBar.Paint += (s, e) =>
            {
                using var p = new System.Drawing.Pen(divider, 1);
                e.Graphics.DrawLine(p, 0, 0, pnlBottomBar.Width, 0);
            };

            btnCerrar.Text      = "✖  Cerrar";
            btnCerrar.Name      = "btnCerrar";
            btnCerrar.Font      = fontBold;
            btnCerrar.BackColor = System.Drawing.Color.FromArgb(244, 246, 248);
            btnCerrar.ForeColor = textGray;
            btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCerrar.Anchor    = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
            btnCerrar.Location  = new System.Drawing.Point(1120, 7);
            btnCerrar.Size      = new System.Drawing.Size(140, 34);
            btnCerrar.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnCerrar.FlatAppearance.BorderColor = divider;
            btnCerrar.FlatAppearance.BorderSize  = 1;
            btnCerrar.Click    += new System.EventHandler(btnCerrar_Click);
            pnlBottomBar.Controls.Add(btnCerrar);

            // ──────────────────────────────────────────────────────────────
            //  GRID  (Fill — en panel central)
            // ──────────────────────────────────────────────────────────────
            dgvVehiculos.AllowUserToAddRows          = false;
            dgvVehiculos.AllowUserToDeleteRows       = false;
            dgvVehiculos.AutoSizeColumnsMode         = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehiculos.ReadOnly                    = true;
            dgvVehiculos.SelectionMode               = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.MultiSelect                 = false;
            dgvVehiculos.Dock                        = System.Windows.Forms.DockStyle.Fill;
            dgvVehiculos.Name                        = "dgvVehiculos";
            dgvVehiculos.TabIndex                    = 1;
            dgvVehiculos.Font                        = fontUI;
            dgvVehiculos.BackgroundColor             = bgColor;
            dgvVehiculos.BorderStyle                 = System.Windows.Forms.BorderStyle.None;
            dgvVehiculos.GridColor                   = divider;
            dgvVehiculos.RowHeadersVisible           = false;
            dgvVehiculos.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            dgvVehiculos.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvVehiculos.ColumnHeadersDefaultCellStyle.Font      = fontBold;
            dgvVehiculos.ColumnHeadersDefaultCellStyle.Padding   = new System.Windows.Forms.Padding(4);
            dgvVehiculos.DefaultCellStyle.BackColor              = cardWhite;
            dgvVehiculos.DefaultCellStyle.ForeColor              = textPrimary;
            dgvVehiculos.DefaultCellStyle.SelectionBackColor     = System.Drawing.Color.FromArgb(210, 230, 255);
            dgvVehiculos.DefaultCellStyle.SelectionForeColor     = textPrimary;
            dgvVehiculos.RowTemplate.Height                      = 30;
            dgvVehiculos.SelectionChanged += new System.EventHandler(dgvVehiculos_SelectionChanged);

            // ──────────────────────────────────────────────────────────────
            //  FORM
            // ──────────────────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            BackColor           = bgColor;
            ClientSize          = new System.Drawing.Size(1280, 720);
            Font                = fontUI;
            FormBorderStyle     = System.Windows.Forms.FormBorderStyle.Sizable;
            MaximizeBox         = true;
            MinimizeBox         = true;
            MinimumSize         = new System.Drawing.Size(1000, 550);
            Name                = "FormGestionVehiculos";
            StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text                = "Gestión de Vehículos — Auto Venta Gabriel";
            WindowState         = System.Windows.Forms.FormWindowState.Maximized;

            // Agregar al form: orden de adición decide el Z-Order y el Dock
            // El último añadido reclama su borde completo primero.
            Controls.Add(dgvVehiculos);    // Fill (añadido primero -> se queda con el resto)
            Controls.Add(pnlRight);        // Right (añadido segundo -> suelta el top/bottom)
            Controls.Add(pnlBottomBar);    // Bottom (añadido tercero -> toma todo el bottom)
            Controls.Add(pnlHeader);       // Top (añadido cuarto -> toma todo el top)
            Controls.Add(lblTitulo);       // oculto
            Controls.Add(gbDetalles);      // oculto (preserva refs internas)
            Controls.Add(gbBotones);       // oculto

            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAno).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioCompra).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioVenta).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTipoCambio).EndInit();
            ResumeLayout(false);
        }

        // ── Configuración de controles de edición (misma lógica que antes) ──
        private void SetupFormControls()
        {
            var fontUI = new System.Drawing.Font("Segoe UI", 9F);

            // cmbMarca
            cmbMarca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMarca.Font          = fontUI;
            cmbMarca.Name          = "cmbMarca";

            // txtModelo
            txtModelo.Font = fontUI;
            txtModelo.Name = "txtModelo";

            // nudAno
            nudAno.Font    = fontUI;
            nudAno.Minimum = 1990;
            nudAno.Maximum = 2030;
            nudAno.Value   = 2023;
            nudAno.Name    = "nudAno";

            // cmbColor
            cmbColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cmbColor.Font          = fontUI;
            cmbColor.Name          = "cmbColor";
            cmbColor.Items.AddRange(new object[]
            {
                "Blanco","Negro","Gris","Rojo","Azul","Verde","Amarillo","Naranja","Morado","Rosa"
            });

            // nudPrecioCompra
            nudPrecioCompra.DecimalPlaces       = 2;
            nudPrecioCompra.Font                = fontUI;
            nudPrecioCompra.Maximum             = 1_000_000;
            nudPrecioCompra.ThousandsSeparator  = true;
            nudPrecioCompra.Name                = "nudPrecioCompra";
            nudPrecioCompra.ValueChanged       += new System.EventHandler(CalcularGanancia);

            // nudPrecioVenta
            nudPrecioVenta.DecimalPlaces        = 2;
            nudPrecioVenta.Font                 = fontUI;
            nudPrecioVenta.Maximum              = 1_000_000;
            nudPrecioVenta.ThousandsSeparator   = true;
            nudPrecioVenta.Name                 = "nudPrecioVenta";
            nudPrecioVenta.ValueChanged        += new System.EventHandler(CalcularGanancia);

            // nudTipoCambio
            nudTipoCambio.DecimalPlaces         = 2;
            nudTipoCambio.Font                  = fontUI;
            nudTipoCambio.Minimum               = 0.01M;
            nudTipoCambio.Maximum               = 1000M;
            nudTipoCambio.Increment             = 0.10M;
            nudTipoCambio.Value                 = 7M;
            nudTipoCambio.ThousandsSeparator    = true;
            nudTipoCambio.Name                  = "nudTipoCambio";
            nudTipoCambio.ValueChanged         += new System.EventHandler(nudTipoCambio_ValueChanged);

            // txtPlaca
            txtPlaca.Font = fontUI;
            txtPlaca.Name = "txtPlaca";

            // txtDescripcion
            txtDescripcion.Font       = fontUI;
            txtDescripcion.Multiline  = true;
            txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtDescripcion.Name       = "txtDescripcion";

            // chkDisponible (ya configurado en InitializeComponent)
            chkDisponible.Name = "chkDisponible";

            // Labels — solo Name, texto y TextAlign; Layout se asigna en AddRow
            lblMarca.Name       = "lblMarca";       lblMarca.Text       = "Marca";
            lblModelo.Name      = "lblModelo";      lblModelo.Text      = "Modelo";
            lblAno.Name         = "lblAno";         lblAno.Text         = "Año";
            lblColor.Name       = "lblColor";       lblColor.Text       = "Color";
            lblPrecioCompra.Name = "lblPrecioCompra"; lblPrecioCompra.Text = "Precio Compra";
            lblPrecioVenta.Name = "lblPrecioVenta"; lblPrecioVenta.Text = "Precio Venta";
            lblTipoCambio.Name = "lblTipoCambio"; lblTipoCambio.Text = "Tipo Cambio (Bs/USD)";
            lblPlaca.Name       = "lblPlaca";       lblPlaca.Text       = "Placa";
            lblDescripcion.Name = "lblDescripcion"; lblDescripcion.Text = "Descripción";
            lblGanancia.Name    = "lblGanancia";
            lblResumenMoneda.Name = "lblResumenMoneda";
        }

        private void SetupButtons() { /* Implementación en InitializeComponent */ }

        #endregion
    }
}