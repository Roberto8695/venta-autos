namespace RegistroVentasAutos
{
    partial class FormTodasVentas
    {
        private System.ComponentModel.IContainer components = null;

        // ── Controles existentes (nombres conservados) ─────────────────────
        private System.Windows.Forms.DataGridView        dgvVentas;
        private System.Windows.Forms.Label               lblTitulo;
        private System.Windows.Forms.Button              btnCerrar;
        private System.Windows.Forms.Button              btnActualizar;
        private System.Windows.Forms.GroupBox            gbFiltros;
        private System.Windows.Forms.DateTimePicker      dtpDesde;
        private System.Windows.Forms.DateTimePicker      dtpHasta;
        private System.Windows.Forms.Label               lblDesde;
        private System.Windows.Forms.Label               lblHasta;
        private System.Windows.Forms.Button              btnFiltrar;
        private System.Windows.Forms.Button              btnLimpiarFiltros;
        private System.Windows.Forms.Label               lblTotalVentas;
        private System.Windows.Forms.Label               lblMontoTotal;
        private System.Windows.Forms.Panel               pnlResumen;
        private System.Windows.Forms.Label               lblGananciaTotal;
        private System.Windows.Forms.Label               lblPorcentajeGanancia;
        // ── Nuevo botón para ver detalle ──
        private System.Windows.Forms.Button              btnVerDetalle;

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
            // ── Instancias ─────────────────────────────────────────────────
            lstTitulo             = new System.Windows.Forms.Label();
            lblTitulo             = lstTitulo;
            dgvVentas             = new System.Windows.Forms.DataGridView();
            gbFiltros             = new System.Windows.Forms.GroupBox();
            btnLimpiarFiltros     = new System.Windows.Forms.Button();
            btnFiltrar            = new System.Windows.Forms.Button();
            dtpHasta              = new System.Windows.Forms.DateTimePicker();
            dtpDesde              = new System.Windows.Forms.DateTimePicker();
            lblHasta              = new System.Windows.Forms.Label();
            lblDesde              = new System.Windows.Forms.Label();
            btnActualizar         = new System.Windows.Forms.Button();
            btnCerrar             = new System.Windows.Forms.Button();
            btnVerDetalle         = new System.Windows.Forms.Button();
            lblTotalVentas        = new System.Windows.Forms.Label();
            lblMontoTotal         = new System.Windows.Forms.Label();
            pnlResumen            = new System.Windows.Forms.Panel();
            lblGananciaTotal      = new System.Windows.Forms.Label();
            lblPorcentajeGanancia = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            gbFiltros.SuspendLayout();
            pnlResumen.SuspendLayout();
            SuspendLayout();

            // ── Colores del tema (igual que el dashboard) ─────────────────
            var bgColor      = System.Drawing.Color.FromArgb(244, 246, 248);
            var headerColor  = System.Drawing.Color.FromArgb(21, 37, 66);
            var accentBlue   = System.Drawing.Color.FromArgb(41, 128, 185);
            var cardWhite    = System.Drawing.Color.White;
            var divider      = System.Drawing.Color.FromArgb(229, 231, 235);
            var textPrimary  = System.Drawing.Color.FromArgb(31, 41, 55);
            var textGray     = System.Drawing.Color.FromArgb(107, 114, 128);
            var fontUI       = new System.Drawing.Font("Segoe UI", 9F);
            var fontBold     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // ── lblTitulo (oculto — reemplazado por header moderno) ───────
            lblTitulo.Dock      = System.Windows.Forms.DockStyle.Top;
            lblTitulo.Font      = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitulo.Name      = "lblTitulo";
            lblTitulo.Size      = new System.Drawing.Size(1050, 45);
            lblTitulo.TabIndex  = 0;
            lblTitulo.Text      = "Todas las Ventas Registradas";
            lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblTitulo.Visible   = false;   // oculto; lo reemplaza el header moderno

            // ── gbFiltros ─────────────────────────────────────────────────
            gbFiltros.Controls.Add(btnLimpiarFiltros);
            gbFiltros.Controls.Add(btnFiltrar);
            gbFiltros.Controls.Add(dtpHasta);
            gbFiltros.Controls.Add(dtpDesde);
            gbFiltros.Controls.Add(lblHasta);
            gbFiltros.Controls.Add(lblDesde);
            gbFiltros.Font        = fontBold;
            gbFiltros.ForeColor   = textGray;
            gbFiltros.BackColor   = cardWhite;
            gbFiltros.Location    = new System.Drawing.Point(12, 72);
            gbFiltros.Name        = "gbFiltros";
            gbFiltros.Size        = new System.Drawing.Size(1026, 62);
            gbFiltros.TabIndex    = 1;
            gbFiltros.TabStop     = false;
            gbFiltros.Text        = "  Filtros por fecha";

            // lblDesde
            lblDesde.Font      = fontUI;
            lblDesde.ForeColor = textGray;
            lblDesde.Location  = new System.Drawing.Point(14, 26);
            lblDesde.Name      = "lblDesde";
            lblDesde.Size      = new System.Drawing.Size(50, 22);
            lblDesde.TabIndex  = 0;
            lblDesde.Text      = "Desde:";
            lblDesde.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // dtpDesde
            dtpDesde.Font     = fontUI;
            dtpDesde.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDesde.Location = new System.Drawing.Point(70, 26);
            dtpDesde.Name     = "dtpDesde";
            dtpDesde.Size     = new System.Drawing.Size(130, 22);
            dtpDesde.TabIndex = 1;

            // lblHasta
            lblHasta.Font      = fontUI;
            lblHasta.ForeColor = textGray;
            lblHasta.Location  = new System.Drawing.Point(218, 26);
            lblHasta.Name      = "lblHasta";
            lblHasta.Size      = new System.Drawing.Size(50, 22);
            lblHasta.TabIndex  = 2;
            lblHasta.Text      = "Hasta:";
            lblHasta.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // dtpHasta
            dtpHasta.Font     = fontUI;
            dtpHasta.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpHasta.Location = new System.Drawing.Point(274, 26);
            dtpHasta.Name     = "dtpHasta";
            dtpHasta.Size     = new System.Drawing.Size(130, 22);
            dtpHasta.TabIndex = 3;

            // btnFiltrar
            btnFiltrar.BackColor   = accentBlue;
            btnFiltrar.ForeColor   = System.Drawing.Color.White;
            btnFiltrar.FlatStyle   = System.Windows.Forms.FlatStyle.Flat;
            btnFiltrar.Font        = fontBold;
            btnFiltrar.Location    = new System.Drawing.Point(422, 24);
            btnFiltrar.Name        = "btnFiltrar";
            btnFiltrar.Size        = new System.Drawing.Size(90, 26);
            btnFiltrar.TabIndex    = 4;
            btnFiltrar.Text        = "🔍  Filtrar";
            btnFiltrar.Cursor      = System.Windows.Forms.Cursors.Hand;
            btnFiltrar.FlatAppearance.BorderSize = 0;
            btnFiltrar.Click      += new System.EventHandler(btnFiltrar_Click);

            // btnLimpiarFiltros
            btnLimpiarFiltros.FlatStyle   = System.Windows.Forms.FlatStyle.Flat;
            btnLimpiarFiltros.Font        = fontUI;
            btnLimpiarFiltros.ForeColor   = accentBlue;
            btnLimpiarFiltros.Location    = new System.Drawing.Point(522, 24);
            btnLimpiarFiltros.Name        = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size        = new System.Drawing.Size(110, 26);
            btnLimpiarFiltros.TabIndex    = 5;
            btnLimpiarFiltros.Text        = "✖  Limpiar";
            btnLimpiarFiltros.Cursor      = System.Windows.Forms.Cursors.Hand;
            btnLimpiarFiltros.FlatAppearance.BorderColor = accentBlue;
            btnLimpiarFiltros.FlatAppearance.BorderSize  = 1;
            btnLimpiarFiltros.Click      += new System.EventHandler(btnLimpiarFiltros_Click);

            // ── dgvVentas ─────────────────────────────────────────────────
            dgvVentas.AllowUserToAddRows              = false;
            dgvVentas.AllowUserToDeleteRows           = false;
            dgvVentas.AutoSizeColumnsMode             = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.ColumnHeadersHeightSizeMode     = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.ReadOnly                        = true;
            dgvVentas.SelectionMode                   = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.MultiSelect                     = false;
            dgvVentas.Dock                            = System.Windows.Forms.DockStyle.Fill;
            dgvVentas.Name                            = "dgvVentas";
            dgvVentas.TabIndex                        = 2;
            dgvVentas.Font                            = fontUI;
            dgvVentas.BackgroundColor                 = bgColor;
            dgvVentas.BorderStyle                     = System.Windows.Forms.BorderStyle.None;
            dgvVentas.GridColor                       = divider;
            dgvVentas.RowHeadersVisible               = false;
            dgvVentas.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvVentas.ColumnHeadersDefaultCellStyle.Font      = fontBold;
            dgvVentas.ColumnHeadersDefaultCellStyle.Padding   = new System.Windows.Forms.Padding(4);
            dgvVentas.DefaultCellStyle.BackColor              = cardWhite;
            dgvVentas.DefaultCellStyle.ForeColor              = textPrimary;
            dgvVentas.DefaultCellStyle.SelectionBackColor     = System.Drawing.Color.FromArgb(210, 230, 255);
            dgvVentas.DefaultCellStyle.SelectionForeColor     = textPrimary;
            dgvVentas.RowTemplate.Height                      = 30;
            dgvVentas.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvVentas_CellDoubleClick);

            // ── pnlResumen ────────────────────────────────────────────────
            pnlResumen.Controls.Add(lblGananciaTotal);
            pnlResumen.Controls.Add(lblPorcentajeGanancia);
            pnlResumen.Controls.Add(lblTotalVentas);
            pnlResumen.Controls.Add(lblMontoTotal);
            pnlResumen.Dock        = System.Windows.Forms.DockStyle.Bottom;
            pnlResumen.BackColor   = cardWhite;
            pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            pnlResumen.Name        = "pnlResumen";
            pnlResumen.Height      = 68;
            pnlResumen.TabIndex    = 3;
            pnlResumen.Paint      += (s, e) =>
            {
                using var p = new System.Drawing.Pen(divider, 1);
                e.Graphics.DrawLine(p, 0, 0, pnlResumen.Width, 0);
            };

            // lblTotalVentas
            lblTotalVentas.Font      = fontBold;
            lblTotalVentas.ForeColor = textPrimary;
            lblTotalVentas.Location  = new System.Drawing.Point(16, 10);
            lblTotalVentas.Name      = "lblTotalVentas";
            lblTotalVentas.Size      = new System.Drawing.Size(420, 22);
            lblTotalVentas.TabIndex  = 0;
            lblTotalVentas.Text      = "Total Ventas: 0 | Monto Ventas: Bs0,00";
            lblTotalVentas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblMontoTotal
            lblMontoTotal.Font      = fontUI;
            lblMontoTotal.ForeColor = textGray;
            lblMontoTotal.Location  = new System.Drawing.Point(16, 36);
            lblMontoTotal.Name      = "lblMontoTotal";
            lblMontoTotal.Size      = new System.Drawing.Size(420, 20);
            lblMontoTotal.TabIndex  = 1;
            lblMontoTotal.Text      = "Monto Compras: Bs0,00";
            lblMontoTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblGananciaTotal
            lblGananciaTotal.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblGananciaTotal.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96);
            lblGananciaTotal.Location  = new System.Drawing.Point(460, 8);
            lblGananciaTotal.Name      = "lblGananciaTotal";
            lblGananciaTotal.Size      = new System.Drawing.Size(380, 28);
            lblGananciaTotal.TabIndex  = 2;
            lblGananciaTotal.Text      = "Ganancia Total: Bs0,00";
            lblGananciaTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblPorcentajeGanancia
            lblPorcentajeGanancia.Font      = new System.Drawing.Font("Segoe UI", 9F);
            lblPorcentajeGanancia.ForeColor = textGray;
            lblPorcentajeGanancia.Location  = new System.Drawing.Point(460, 40);
            lblPorcentajeGanancia.Name      = "lblPorcentajeGanancia";
            lblPorcentajeGanancia.Size      = new System.Drawing.Size(380, 20);
            lblPorcentajeGanancia.TabIndex  = 3;
            lblPorcentajeGanancia.Text      = "Margen: 0,0%";
            lblPorcentajeGanancia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ── botones barra inferior ────────────────────────────────────
            // btnVerDetalle  
            btnVerDetalle.BackColor   = System.Drawing.Color.FromArgb(142, 68, 173);
            btnVerDetalle.ForeColor   = System.Drawing.Color.White;
            btnVerDetalle.FlatStyle   = System.Windows.Forms.FlatStyle.Flat;
            btnVerDetalle.Font        = fontBold;
            btnVerDetalle.Dock        = System.Windows.Forms.DockStyle.Bottom;
            btnVerDetalle.Height      = 38;
            btnVerDetalle.Name        = "btnVerDetalle";
            btnVerDetalle.TabIndex    = 6;
            btnVerDetalle.Text        = "🔎  Ver Detalle";
            btnVerDetalle.Cursor      = System.Windows.Forms.Cursors.Hand;
            btnVerDetalle.FlatAppearance.BorderSize = 0;
            btnVerDetalle.Click      += new System.EventHandler(btnVerDetalle_Click);

            // btnActualizar
            btnActualizar.BackColor   = accentBlue;
            btnActualizar.ForeColor   = System.Drawing.Color.White;
            btnActualizar.FlatStyle   = System.Windows.Forms.FlatStyle.Flat;
            btnActualizar.Font        = fontBold;
            btnActualizar.Dock        = System.Windows.Forms.DockStyle.Bottom;
            btnActualizar.Height      = 38;
            btnActualizar.Name        = "btnActualizar";
            btnActualizar.TabIndex    = 4;
            btnActualizar.Text        = "🔄  Actualizar";
            btnActualizar.Cursor      = System.Windows.Forms.Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.Click      += new System.EventHandler(btnActualizar_Click);

            // btnCerrar
            btnCerrar.FlatStyle   = System.Windows.Forms.FlatStyle.Flat;
            btnCerrar.Font        = fontUI;
            btnCerrar.ForeColor   = textGray;
            btnCerrar.Dock        = System.Windows.Forms.DockStyle.Bottom;
            btnCerrar.Height      = 38;
            btnCerrar.Name        = "btnCerrar";
            btnCerrar.TabIndex    = 5;
            btnCerrar.Text        = "✖  Cerrar";
            btnCerrar.Cursor      = System.Windows.Forms.Cursors.Hand;
            btnCerrar.FlatAppearance.BorderColor = divider;
            btnCerrar.FlatAppearance.BorderSize  = 1;
            btnCerrar.Click      += new System.EventHandler(btnCerrar_Click);

            // ── Header moderno (DockStyle.Top) ────────────────────────────
            var pnlHeader           = new System.Windows.Forms.Panel();
            pnlHeader.BackColor     = System.Drawing.Color.FromArgb(21, 37, 66);
            pnlHeader.Dock          = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Height        = 62;

            var lblH = new System.Windows.Forms.Label
            {
                Text      = "💰  Registro de Ventas",
                Font      = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.Transparent,
                AutoSize  = false,
                Dock      = System.Windows.Forms.DockStyle.Left,
                Width     = 420,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding   = new System.Windows.Forms.Padding(18, 0, 0, 0)
            };
            var lblSub = new System.Windows.Forms.Label
            {
                Text      = $"Consulta y filtrado de ventas  ·  {DateTime.Now:dd/MM/yyyy}",
                Font      = new System.Drawing.Font("Segoe UI", 8F),
                ForeColor = System.Drawing.Color.FromArgb(160, 190, 220),
                BackColor = System.Drawing.Color.Transparent,
                Dock      = System.Windows.Forms.DockStyle.Right,
                Width     = 340,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                Padding   = new System.Windows.Forms.Padding(0, 0, 18, 0)
            };
            pnlHeader.Controls.Add(lblH);
            pnlHeader.Controls.Add(lblSub);

            // ── Panel barra de botones inferiores (DockStyle.Bottom) ──────
            var pnlBotones = new System.Windows.Forms.Panel();
            pnlBotones.BackColor = cardWhite;
            pnlBotones.Dock      = System.Windows.Forms.DockStyle.Bottom;
            pnlBotones.Height    = 52;
            pnlBotones.Paint    += (s, e) =>
            {
                using var p = new System.Drawing.Pen(divider, 1);
                e.Graphics.DrawLine(p, 0, 0, pnlBotones.Width, 0);
            };

            var btnElim = new System.Windows.Forms.Button
            {
                Text      = "🗑️  Eliminar",
                Font      = fontBold,
                BackColor = System.Drawing.Color.FromArgb(231, 76, 60),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Location  = new System.Drawing.Point(12, 8),
                Size      = new System.Drawing.Size(120, 34),
                Cursor    = System.Windows.Forms.Cursors.Hand,
                Name      = "btnEliminarPanel"
            };
            btnElim.FlatAppearance.BorderSize = 0;
            btnElim.Click += new System.EventHandler(btnEliminar_Click);

            var btnAct2 = new System.Windows.Forms.Button
            {
                Text      = "🔄  Actualizar",
                Font      = fontBold,
                BackColor = accentBlue,
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Location  = new System.Drawing.Point(142, 8),
                Size      = new System.Drawing.Size(140, 34),
                Cursor    = System.Windows.Forms.Cursors.Hand,
                Name      = "btnActualizarPanel"
            };
            btnAct2.FlatAppearance.BorderSize = 0;
            btnAct2.Click += new System.EventHandler(btnActualizar_Click);

            var btnDet2 = new System.Windows.Forms.Button
            {
                Text      = "🔎  Ver Detalle",
                Font      = fontBold,
                BackColor = System.Drawing.Color.FromArgb(142, 68, 173),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Location  = new System.Drawing.Point(292, 8),
                Size      = new System.Drawing.Size(140, 34),
                Cursor    = System.Windows.Forms.Cursors.Hand,
                Name      = "btnVerDetallePanel"
            };
            btnDet2.FlatAppearance.BorderSize = 0;
            btnDet2.Click += new System.EventHandler(btnVerDetalle_Click);

            var btnCer2 = new System.Windows.Forms.Button
            {
                Text      = "✖  Cerrar",
                Font      = fontUI,
                ForeColor = textGray,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Anchor    = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top,
                Location  = new System.Drawing.Point(906, 8),
                Size      = new System.Drawing.Size(130, 34),
                Cursor    = System.Windows.Forms.Cursors.Hand,
                Name      = "btnCerrarPanel"
            };
            btnCer2.FlatAppearance.BorderColor = divider;
            btnCer2.FlatAppearance.BorderSize  = 1;
            btnCer2.Click += new System.EventHandler(btnCerrar_Click);

            pnlBotones.Controls.Add(btnElim);
            pnlBotones.Controls.Add(btnAct2);
            pnlBotones.Controls.Add(btnDet2);
            pnlBotones.Controls.Add(btnCer2);

            // ── Panel filtros container (con fondo blanco) ────────────────
            var pnlFiltrosContainer = new System.Windows.Forms.Panel
            {
                BackColor = cardWhite,
                Dock      = System.Windows.Forms.DockStyle.Top,
                Height    = 70
            };
            pnlFiltrosContainer.Paint += (s, e) =>
            {
                using var p = new System.Drawing.Pen(divider, 1);
                e.Graphics.DrawLine(p, 0, pnlFiltrosContainer.Height - 1,
                    pnlFiltrosContainer.Width, pnlFiltrosContainer.Height - 1);
            };
            gbFiltros.Dock = System.Windows.Forms.DockStyle.Fill;
            gbFiltros.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            pnlFiltrosContainer.Controls.Add(gbFiltros);

            // ── Panel central (grid + resumen) ────────────────────────────
            var pnlCenter = new System.Windows.Forms.Panel
            {
                Dock      = System.Windows.Forms.DockStyle.Fill,
                BackColor = bgColor,
                Padding   = new System.Windows.Forms.Padding(12, 8, 12, 8)
            };
            pnlCenter.Controls.Add(dgvVentas);
            pnlCenter.Controls.Add(pnlResumen);

            // ── Form ──────────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            BackColor           = bgColor;
            ClientSize          = new System.Drawing.Size(1050, 680);
            Font                = fontUI;
            FormBorderStyle     = System.Windows.Forms.FormBorderStyle.Sizable;
            MaximizeBox         = true;
            MinimizeBox         = true;
            MinimumSize         = new System.Drawing.Size(900, 550);
            Name                = "FormTodasVentas";
            StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            Text                = "Ventas — Auto Venta Gabriel";

            // Agregar en orden (último = Top docked primero)
            // Fill → Bottom → Top (cabecera arriba)
            Controls.Add(pnlCenter);           // Fill
            Controls.Add(pnlBotones);          // Bottom
            Controls.Add(pnlFiltrosContainer); // Top - filtros
            Controls.Add(pnlHeader);           // Top - header (último = más arriba)
            Controls.Add(lblTitulo);           // oculto

            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            gbFiltros.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            ResumeLayout(false);
        }

        // Campo auxiliar para evitar error de asignación antes de instancia
        private System.Windows.Forms.Label lstTitulo = null!;

        #endregion
    }
}