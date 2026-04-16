namespace RegistroVentasAutos
{
    partial class FormGestionMarcas
    {
        private System.ComponentModel.IContainer components = null;

        // ── Controles existentes (nombres conservados) ─────────────────────
        private System.Windows.Forms.Label       lblTitulo      = null!;
        private System.Windows.Forms.DataGridView dgvMarcas     = null!;
        private System.Windows.Forms.GroupBox    gbDetalle      = null!;
        private System.Windows.Forms.Label       lblNombre      = null!;
        private System.Windows.Forms.TextBox     txtNombre      = null!;
        private System.Windows.Forms.Label       lblDescripcion = null!;
        private System.Windows.Forms.TextBox     txtDescripcion = null!;
        private System.Windows.Forms.Label       lblLogo        = null!;
        private System.Windows.Forms.ComboBox    cmbLogo        = null!;
        private System.Windows.Forms.Button      btnSeleccionarLogo = null!;
        private System.Windows.Forms.Button      btnAgregarLogo  = null!;
        private System.Windows.Forms.Panel       pnlListaLogos  = null!;
        private System.Windows.Forms.ListView    lvLogos        = null!;
        private System.Windows.Forms.ColumnHeader colLogoNombre = null!;
        private System.Windows.Forms.ImageList   imageListLogos = null!;
        private System.Windows.Forms.PictureBox  picLogoPreview = null!;
        private System.Windows.Forms.GroupBox    gbBotones      = null!;
        private System.Windows.Forms.Button      btnNuevo       = null!;
        private System.Windows.Forms.Button      btnGuardar     = null!;
        private System.Windows.Forms.Button      btnEditar      = null!;
        private System.Windows.Forms.Button      btnEliminar    = null!;
        private System.Windows.Forms.Button      btnCancelar    = null!;
        private System.Windows.Forms.Button      btnCerrar      = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ── Tema (igual que el dashboard) ─────────────────────────────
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

            // ── Instancias ─────────────────────────────────────────────────
            components        = new System.ComponentModel.Container();
            imageListLogos    = new System.Windows.Forms.ImageList(components);
            colLogoNombre     = new System.Windows.Forms.ColumnHeader();
            lblTitulo         = new System.Windows.Forms.Label();
            dgvMarcas         = new System.Windows.Forms.DataGridView();
            gbDetalle         = new System.Windows.Forms.GroupBox();
            lblNombre         = new System.Windows.Forms.Label();
            txtNombre         = new System.Windows.Forms.TextBox();
            lblDescripcion    = new System.Windows.Forms.Label();
            txtDescripcion    = new System.Windows.Forms.TextBox();
            lblLogo           = new System.Windows.Forms.Label();
            cmbLogo           = new System.Windows.Forms.ComboBox();
            btnSeleccionarLogo = new System.Windows.Forms.Button();
            btnAgregarLogo    = new System.Windows.Forms.Button();
            pnlListaLogos     = new System.Windows.Forms.Panel();
            lvLogos           = new System.Windows.Forms.ListView();
            picLogoPreview    = new System.Windows.Forms.PictureBox();
            gbBotones         = new System.Windows.Forms.GroupBox();
            btnNuevo          = new System.Windows.Forms.Button();
            btnGuardar        = new System.Windows.Forms.Button();
            btnEditar         = new System.Windows.Forms.Button();
            btnEliminar       = new System.Windows.Forms.Button();
            btnCancelar       = new System.Windows.Forms.Button();
            btnCerrar         = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)dgvMarcas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLogoPreview).BeginInit();
            SuspendLayout();

            // ── imageListLogos ─────────────────────────────────────────────
            imageListLogos.ColorDepth        = System.Windows.Forms.ColorDepth.Depth32Bit;
            imageListLogos.ImageSize         = new System.Drawing.Size(80, 48);
            imageListLogos.TransparentColor  = System.Drawing.Color.Transparent;

            // ── colLogoNombre ──────────────────────────────────────────────
            colLogoNombre.Text  = "Logo";
            colLogoNombre.Width = 300;

            // ── lblTitulo (oculto — reemplazado por header moderno) ────────
            lblTitulo.Name    = "lblTitulo";
            lblTitulo.Visible = false;
            lblTitulo.Text    = "Gestión de Marcas";
            lblTitulo.Dock    = System.Windows.Forms.DockStyle.Top;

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
                Text      = "🔖  Gestión de Marcas",
                Font      = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.Transparent,
                Dock      = System.Windows.Forms.DockStyle.Left,
                Width     = 380,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding   = new System.Windows.Forms.Padding(18, 0, 0, 0)
            });
            pnlHeader.Controls.Add(new System.Windows.Forms.Label
            {
                Text      = "Administración de marcas y logos",
                Font      = new System.Drawing.Font("Segoe UI", 8.5F),
                ForeColor = System.Drawing.Color.FromArgb(160, 190, 220),
                BackColor = System.Drawing.Color.Transparent,
                Dock      = System.Windows.Forms.DockStyle.Right,
                Width     = 300,
                TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                Padding   = new System.Windows.Forms.Padding(0, 0, 18, 0)
            });

            // ──────────────────────────────────────────────────────────────
            //  PANEL DERECHO  (DockStyle.Right, 320px)
            // ──────────────────────────────────────────────────────────────
            var pnlRight = new System.Windows.Forms.Panel
            {
                BackColor = cardWhite,
                Dock      = System.Windows.Forms.DockStyle.Right,
                Width     = 320
            };
            pnlRight.Paint += (s, e) =>
            {
                using var p = new System.Drawing.Pen(divider, 1);
                e.Graphics.DrawLine(p, 0, 0, 0, pnlRight.Height);
            };

            // Sub-header del panel derecho
            var pnlRH = new System.Windows.Forms.Panel
            {
                BackColor = System.Drawing.Color.FromArgb(37, 55, 90),
                Dock      = System.Windows.Forms.DockStyle.Top,
                Height    = 42
            };
            pnlRH.Controls.Add(new System.Windows.Forms.Label
            {
                Text      = "📋  Datos de la Marca",
                Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.Transparent,
                Dock      = System.Windows.Forms.DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding   = new System.Windows.Forms.Padding(14, 0, 0, 0)
            });

            // ─ gbDetalle (invisible, preserva referencias en .cs) ─────────
            gbDetalle.Name    = "gbDetalle";
            gbDetalle.Visible = false;
            gbDetalle.Text    = "Datos de la marca";
            gbDetalle.Controls.Add(lblNombre);
            gbDetalle.Controls.Add(txtNombre);
            gbDetalle.Controls.Add(lblDescripcion);
            gbDetalle.Controls.Add(txtDescripcion);
            gbDetalle.Controls.Add(lblLogo);
            gbDetalle.Controls.Add(cmbLogo);
            gbDetalle.Controls.Add(btnSeleccionarLogo);
            gbDetalle.Controls.Add(btnAgregarLogo);
            gbDetalle.Controls.Add(pnlListaLogos);
            gbDetalle.Controls.Add(picLogoPreview);

            // ─ Panel scroll para los campos ───────────────────────────────
            var pnlFields = new System.Windows.Forms.Panel
            {
                AutoScroll = true,
                Dock       = System.Windows.Forms.DockStyle.Fill,
                BackColor  = cardWhite,
                Padding    = new System.Windows.Forms.Padding(16, 14, 16, 0)
            };

            int fy = 14;
            int fw = 272;  // ancho de campo
            int fx = 16;   // x del campo

            // Helper: agrega separador de sección
            void AddSep(string titulo)
            {
                pnlFields.Controls.Add(new System.Windows.Forms.Label
                {
                    Text      = titulo,
                    Font      = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold),
                    ForeColor = accentBlue,
                    BackColor = System.Drawing.Color.FromArgb(237, 244, 252),
                    AutoSize  = false,
                    Location  = new System.Drawing.Point(0, fy),
                    Size      = new System.Drawing.Size(320, 20),
                    TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                    Padding   = new System.Windows.Forms.Padding(14, 0, 0, 0)
                });
                fy += 24;
            }

            // ─ Sección NOMBRE
            AddSep("  IDENTIFICACIÓN");

            lblNombre.Name      = "lblNombre";
            lblNombre.Text      = "Nombre de la Marca";
            lblNombre.Font      = fontSmall;
            lblNombre.ForeColor = textGray;
            lblNombre.BackColor = cardWhite;
            lblNombre.AutoSize  = false;
            lblNombre.Location  = new System.Drawing.Point(fx, fy);
            lblNombre.Size      = new System.Drawing.Size(fw, 14);
            pnlFields.Controls.Add(lblNombre);
            fy += 16;

            txtNombre.Name      = "txtNombre";
            txtNombre.Font      = fontUI;
            txtNombre.Location  = new System.Drawing.Point(fx, fy);
            txtNombre.Size      = new System.Drawing.Size(fw, 24);
            txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlFields.Controls.Add(txtNombre);
            fy += 36;

            // ─ Sección DESCRIPCIÓN
            AddSep("  DESCRIPCIÓN");

            lblDescripcion.Name      = "lblDescripcion";
            lblDescripcion.Text      = "Descripción breve";
            lblDescripcion.Font      = fontSmall;
            lblDescripcion.ForeColor = textGray;
            lblDescripcion.BackColor = cardWhite;
            lblDescripcion.AutoSize  = false;
            lblDescripcion.Location  = new System.Drawing.Point(fx, fy);
            lblDescripcion.Size      = new System.Drawing.Size(fw, 14);
            pnlFields.Controls.Add(lblDescripcion);
            fy += 16;

            txtDescripcion.Name        = "txtDescripcion";
            txtDescripcion.Font        = fontUI;
            txtDescripcion.Multiline   = true;
            txtDescripcion.ScrollBars  = System.Windows.Forms.ScrollBars.Vertical;
            txtDescripcion.Location    = new System.Drawing.Point(fx, fy);
            txtDescripcion.Size        = new System.Drawing.Size(fw, 60);
            txtDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlFields.Controls.Add(txtDescripcion);
            fy += 72;

            // ─ Sección LOGO
            AddSep("  LOGO");

            lblLogo.Name      = "lblLogo";
            lblLogo.Text      = "Selecciona un logo";
            lblLogo.Font      = fontSmall;
            lblLogo.ForeColor = textGray;
            lblLogo.BackColor = cardWhite;
            lblLogo.AutoSize  = false;
            lblLogo.Location  = new System.Drawing.Point(fx, fy);
            lblLogo.Size      = new System.Drawing.Size(fw, 14);
            pnlFields.Controls.Add(lblLogo);
            fy += 16;

            // Botón selector
            btnSeleccionarLogo.Name      = "btnSeleccionarLogo";
            btnSeleccionarLogo.Text      = "📂  Seleccionar logo";
            btnSeleccionarLogo.Font      = fontUI;
            btnSeleccionarLogo.ForeColor = accentBlue;
            btnSeleccionarLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSeleccionarLogo.Location  = new System.Drawing.Point(fx, fy);
            btnSeleccionarLogo.Size      = new System.Drawing.Size(fw, 28);
            btnSeleccionarLogo.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnSeleccionarLogo.FlatAppearance.BorderColor = accentBlue;
            btnSeleccionarLogo.FlatAppearance.BorderSize  = 1;
            btnSeleccionarLogo.Click += btnSeleccionarLogo_Click;
            pnlFields.Controls.Add(btnSeleccionarLogo);
            fy += 36;

            // Botón para subir logo local
            btnAgregarLogo.Name      = "btnAgregarLogo";
            btnAgregarLogo.Text      = "⬆  Añadir logo";
            btnAgregarLogo.Font      = fontUI;
            btnAgregarLogo.ForeColor = accentBlue;
            btnAgregarLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAgregarLogo.Location  = new System.Drawing.Point(fx, fy);
            btnAgregarLogo.Size      = new System.Drawing.Size(fw, 28);
            btnAgregarLogo.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnAgregarLogo.FlatAppearance.BorderColor = accentBlue;
            btnAgregarLogo.FlatAppearance.BorderSize  = 1;
            btnAgregarLogo.Click += btnAgregarLogo_Click;
            pnlFields.Controls.Add(btnAgregarLogo);
            fy += 34;

            // cmbLogo (oculto — sincronización interna)
            cmbLogo.Name          = "cmbLogo";
            cmbLogo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbLogo.Location      = new System.Drawing.Point(fx, fy);
            cmbLogo.Size          = new System.Drawing.Size(fw, 24);
            cmbLogo.Visible       = false;
            cmbLogo.SelectedIndexChanged += cmbLogo_SelectedIndexChanged;
            pnlFields.Controls.Add(cmbLogo);

            // Panel desplegable lista logos
            lvLogos.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { colLogoNombre });
            lvLogos.FullRowSelect       = true;
            lvLogos.GridLines           = true;
            lvLogos.HeaderStyle         = System.Windows.Forms.ColumnHeaderStyle.None;
            lvLogos.HideSelection       = false;
            lvLogos.MultiSelect         = false;
            lvLogos.SmallImageList      = imageListLogos;
            lvLogos.Name                = "lvLogos";
            lvLogos.Size                = new System.Drawing.Size(fw, 120);
            lvLogos.Location            = new System.Drawing.Point(0, 0);
            lvLogos.TabIndex            = 6;
            lvLogos.UseCompatibleStateImageBehavior = false;
            lvLogos.View                = System.Windows.Forms.View.Details;
            lvLogos.Font                = fontUI;
            lvLogos.SelectedIndexChanged += lvLogos_SelectedIndexChanged;

            pnlListaLogos.Name        = "pnlListaLogos";
            pnlListaLogos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlListaLogos.Controls.Add(lvLogos);
            pnlListaLogos.Location    = new System.Drawing.Point(fx, fy);
            pnlListaLogos.Size        = new System.Drawing.Size(fw, 122);
            pnlListaLogos.Visible     = false;
            pnlListaLogos.BackColor   = cardWhite;
            pnlFields.Controls.Add(pnlListaLogos);
            fy += 130;

            // Preview logo
            picLogoPreview.Name        = "picLogoPreview";
            picLogoPreview.BackColor   = bgColor;
            picLogoPreview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            picLogoPreview.Location    = new System.Drawing.Point(fx, fy);
            picLogoPreview.Size        = new System.Drawing.Size(fw, 90);
            picLogoPreview.SizeMode    = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picLogoPreview.TabStop     = false;
            pnlFields.Controls.Add(picLogoPreview);
            fy += 100;

            pnlFields.AutoScrollMinSize = new System.Drawing.Size(0, fy);

            // ─ Panel de acciones (fondo del panel derecho) ────────────────
            var pnlAcciones = new System.Windows.Forms.Panel
            {
                BackColor = cardWhite,
                Dock      = System.Windows.Forms.DockStyle.Bottom,
                Height    = 142
            };
            pnlAcciones.Paint += (s, e) =>
            {
                using var p = new System.Drawing.Pen(divider, 1);
                e.Graphics.DrawLine(p, 0, 0, pnlAcciones.Width, 0);
            };

            int bw = 135, bh = 34, bx1 = 10, bx2 = 155, by1 = 10, by2 = 52;

            btnNuevo.Name      = "btnNuevo";
            btnNuevo.Text      = "➕  Nuevo";
            btnNuevo.Font      = fontBold;
            btnNuevo.BackColor = accentGreen;
            btnNuevo.ForeColor = System.Drawing.Color.White;
            btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevo.Location  = new System.Drawing.Point(bx1, by1);
            btnNuevo.Size      = new System.Drawing.Size(bw, bh);
            btnNuevo.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Click    += btnNuevo_Click;

            btnGuardar.Name      = "btnGuardar";
            btnGuardar.Text      = "💾  Guardar";
            btnGuardar.Font      = fontBold;
            btnGuardar.BackColor = accentBlue;
            btnGuardar.ForeColor = System.Drawing.Color.White;
            btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardar.Location  = new System.Drawing.Point(bx2, by1);
            btnGuardar.Size      = new System.Drawing.Size(bw, bh);
            btnGuardar.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click    += btnGuardar_Click;

            btnEditar.Name      = "btnEditar";
            btnEditar.Text      = "✏️  Editar";
            btnEditar.Font      = fontBold;
            btnEditar.BackColor = accentAmber;
            btnEditar.ForeColor = System.Drawing.Color.White;
            btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEditar.Location  = new System.Drawing.Point(bx1, by2);
            btnEditar.Size      = new System.Drawing.Size(bw, bh);
            btnEditar.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Click    += btnEditar_Click;

            btnCancelar.Name      = "btnCancelar";
            btnCancelar.Text      = "✖  Cancelar";
            btnCancelar.Font      = fontUI;
            btnCancelar.ForeColor = textGray;
            btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancelar.Location  = new System.Drawing.Point(bx2, by2);
            btnCancelar.Size      = new System.Drawing.Size(bw, bh);
            btnCancelar.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnCancelar.FlatAppearance.BorderColor = divider;
            btnCancelar.FlatAppearance.BorderSize  = 1;
            btnCancelar.Click    += btnCancelar_Click;

            btnEliminar.Name      = "btnEliminar";
            btnEliminar.Text      = "🗑  Eliminar";
            btnEliminar.Font      = fontBold;
            btnEliminar.BackColor = accentRed;
            btnEliminar.ForeColor = System.Drawing.Color.White;
            btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminar.Location  = new System.Drawing.Point(bx1, 94);
            btnEliminar.Size      = new System.Drawing.Size(bw * 2 + 10, bh);
            btnEliminar.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click    += btnEliminar_Click;

            // gbBotones (oculto — preserva referencias)
            gbBotones.Name    = "gbBotones";
            gbBotones.Visible = false;
            gbBotones.Text    = "Acciones";
            gbBotones.Controls.Add(btnNuevo);
            gbBotones.Controls.Add(btnGuardar);
            gbBotones.Controls.Add(btnEditar);
            gbBotones.Controls.Add(btnEliminar);
            gbBotones.Controls.Add(btnCancelar);
            gbBotones.Controls.Add(btnCerrar);

            pnlAcciones.Controls.Add(btnNuevo);
            pnlAcciones.Controls.Add(btnGuardar);
            pnlAcciones.Controls.Add(btnEditar);
            pnlAcciones.Controls.Add(btnEliminar);
            pnlAcciones.Controls.Add(btnCancelar);

            // ─ Ensamblar panel derecho ─────────────────────────────────────
            pnlRight.Controls.Add(pnlFields);    // Fill
            pnlRight.Controls.Add(pnlAcciones);  // Bottom
            pnlRight.Controls.Add(pnlRH);        // Top

            // ──────────────────────────────────────────────────────────────
            //  BARRA INFERIOR (Cerrar)
            // ──────────────────────────────────────────────────────────────
            var pnlBottom = new System.Windows.Forms.Panel
            {
                BackColor = cardWhite,
                Dock      = System.Windows.Forms.DockStyle.Bottom,
                Height    = 48
            };
            pnlBottom.Paint += (s, e) =>
            {
                using var p = new System.Drawing.Pen(divider, 1);
                e.Graphics.DrawLine(p, 0, 0, pnlBottom.Width, 0);
            };

            btnCerrar.Name      = "btnCerrar";
            btnCerrar.Text      = "✖  Cerrar";
            btnCerrar.Font      = fontBold;
            btnCerrar.ForeColor = textGray;
            btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCerrar.Anchor    = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
            btnCerrar.Location  = new System.Drawing.Point(1010, 7);
            btnCerrar.Size      = new System.Drawing.Size(140, 34);
            btnCerrar.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnCerrar.FlatAppearance.BorderColor = divider;
            btnCerrar.FlatAppearance.BorderSize  = 1;
            btnCerrar.Click    += btnCerrar_Click;
            pnlBottom.Controls.Add(btnCerrar);

            // ──────────────────────────────────────────────────────────────
            //  GRID  (Fill)
            // ──────────────────────────────────────────────────────────────
            dgvMarcas.Name                            = "dgvMarcas";
            dgvMarcas.AllowUserToAddRows              = false;
            dgvMarcas.AllowUserToDeleteRows           = false;
            dgvMarcas.AutoSizeColumnsMode             = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvMarcas.ColumnHeadersHeightSizeMode     = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMarcas.ReadOnly                        = true;
            dgvMarcas.SelectionMode                   = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvMarcas.MultiSelect                     = false;
            dgvMarcas.Dock                            = System.Windows.Forms.DockStyle.Fill;
            dgvMarcas.TabIndex                        = 1;
            dgvMarcas.Font                            = fontUI;
            dgvMarcas.BackgroundColor                 = bgColor;
            dgvMarcas.BorderStyle                     = System.Windows.Forms.BorderStyle.None;
            dgvMarcas.GridColor                       = divider;
            dgvMarcas.RowHeadersVisible               = false;
            dgvMarcas.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            dgvMarcas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvMarcas.ColumnHeadersDefaultCellStyle.Font      = fontBold;
            dgvMarcas.ColumnHeadersDefaultCellStyle.Padding   = new System.Windows.Forms.Padding(6);
            dgvMarcas.DefaultCellStyle.BackColor              = cardWhite;
            dgvMarcas.DefaultCellStyle.ForeColor              = textPrimary;
            dgvMarcas.DefaultCellStyle.SelectionBackColor     = System.Drawing.Color.FromArgb(210, 230, 255);
            dgvMarcas.DefaultCellStyle.SelectionForeColor     = textPrimary;
            dgvMarcas.RowTemplate.Height                      = 34;
            dgvMarcas.SelectionChanged += dgvMarcas_SelectionChanged;

            // ── Form ───────────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            BackColor           = bgColor;
            ClientSize          = new System.Drawing.Size(1180, 680);
            Font                = fontUI;
            FormBorderStyle     = System.Windows.Forms.FormBorderStyle.Sizable;
            MaximizeBox         = true;
            MinimizeBox         = true;
            MinimumSize         = new System.Drawing.Size(900, 520);
            Name                = "FormGestionMarcas";
            StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text                = "Gestión de Marcas — Auto Venta Gabriel";

            // Agregar: Fill → Bottom → Right → Top (encabezado arriba)
            Controls.Add(dgvMarcas);    // Fill
            Controls.Add(pnlBottom);    // Bottom
            Controls.Add(pnlRight);     // Right
            Controls.Add(pnlHeader);    // Top
            Controls.Add(lblTitulo);    // oculto
            Controls.Add(gbDetalle);    // oculto
            Controls.Add(gbBotones);    // oculto

            ((System.ComponentModel.ISupportInitialize)dgvMarcas).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLogoPreview).EndInit();
            ResumeLayout(false);
        }
    }
}
