using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using RegistroVentasAutos.Data;

namespace RegistroVentasAutos
{
    /// <summary>
    /// Extensión visual de Form1 — SOLO apariencia + actualización de métricas.
    /// Sin cambios en lógica de negocio existente.
    /// </summary>
    public partial class Form1
    {
        // ── Paleta ───────────────────────────────────────────────────────
        private static class MC
        {
            public static readonly Color SidebarBg     = Color.FromArgb(21, 37, 66);
            public static readonly Color SidebarTop    = Color.FromArgb(13, 24, 46);
            public static readonly Color SidebarActive = Color.FromArgb(52, 152, 219);
            public static readonly Color ContentBg     = Color.FromArgb(244, 246, 248);
            public static readonly Color HeaderBg      = Color.White;
            public static readonly Color Divider       = Color.FromArgb(229, 231, 235);
            public static readonly Color CardBg        = Color.White;
            public static readonly Color TextPrimary   = Color.FromArgb(31, 41, 55);
            public static readonly Color TextGray      = Color.FromArgb(107, 114, 128);
            public static readonly Color MetBlue       = Color.FromArgb(41, 128, 185);
            public static readonly Color MetRed        = Color.FromArgb(231, 76, 60);
            public static readonly Color MetGreen      = Color.FromArgb(39, 174, 96);
            public static readonly Color MetPurple     = Color.FromArgb(142, 68, 173);
        }

        // ── Controles nuevos ─────────────────────────────────────────────
        private Panel        pnlSidebar    = null!;
        private Panel        pnlHeader     = null!;
        private Panel        pnlMetricas   = null!;
        private Panel        pnlContent    = null!;
        private Label        lblFechaHora  = null!;
        private List<Panel>  panelMetricas = new();
        private Button?      sidebarActivo = null;

        // ══════════════════════════════════════════════════════════════════
        //  PUNTO DE ENTRADA
        // ══════════════════════════════════════════════════════════════════
        public void ApplyModernDesign()
        {
            try
            {
                SuspendLayout();

                if (menuStrip1 != null) menuStrip1.Visible = false;
                if (lblTitulo  != null) lblTitulo.Visible  = false;
                if (btnRuat    != null) btnRuat.Visible    = false;

                this.BackColor = MC.ContentBg;
                this.Font      = new Font("Segoe UI", 9F);

                // El orden de agregado al form importa:
                // pnlContent (Fill) primero → pnlSidebar (Left) segundo.
                // WinForms acopla primero el de mayor índice; así sidebar
                // ocupa la izquierda y el contenido llena el resto.
                CrearPanelContenido();
                CrearSidebar();

                // Dentro de pnlContent el orden también importa.
                // DockStyle.Top: el último agregado aparece ARRIBA.
                // → agregar métricas antes que header para que header quede arriba.
                CrearMetricas();
                CrearHeader();

                ConfigurarGridMarcas();

                var tReloj = new System.Windows.Forms.Timer { Interval = 30000 };
                tReloj.Tick += (s, e) => ActualizarFecha();
                tReloj.Start();

                this.Resize += (s, e) => RecalcMetricas();
                this.Shown  += (s, e) => RecalcMetricas();

                ResumeLayout(true);
                PerformLayout();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ModernDesign] {ex.Message}");
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  1. PANEL DE CONTENIDO
        // ══════════════════════════════════════════════════════════════════
        private void CrearPanelContenido()
        {
            pnlContent = new Panel
            {
                Name      = "pnlContent",
                Dock      = DockStyle.Fill,
                BackColor = MC.ContentBg
            };

            if (tableLayoutPanel1 != null)
            {
                this.Controls.Remove(tableLayoutPanel1);
                tableLayoutPanel1.Dock            = DockStyle.Fill;
                tableLayoutPanel1.BackColor       = MC.ContentBg;
                tableLayoutPanel1.Padding         = new Padding(12, 8, 12, 12);
                tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
                pnlContent.Controls.Add(tableLayoutPanel1);  // índice 0 → Fill
            }

            this.Controls.Add(pnlContent);   // agregado PRIMERO al form
        }

        // ══════════════════════════════════════════════════════════════════
        //  2. SIDEBAR
        // ══════════════════════════════════════════════════════════════════
        private void CrearSidebar()
        {
            pnlSidebar = new Panel
            {
                Name      = "pnlSidebar",
                Dock      = DockStyle.Left,
                Width     = 185,
                BackColor = MC.SidebarBg
            };

            // ── Versión (Bottom) — agregada primera para quedar abajo
            pnlSidebar.Controls.Add(new Label
            {
                Text      = "v1.0 · Auto Venta Gabriel",
                Font      = new Font("Segoe UI", 7F),
                ForeColor = Color.FromArgb(80, 100, 130),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock      = DockStyle.Bottom,
                Height    = 28,
                BackColor = Color.Transparent
            });

            // ── Accesos RUAT/CRPVA de alto contraste y fácil acceso
            var btnLinkCrpvaSidebar = CrearBotonAccesoRuat("CRPVA");
            btnLinkCrpvaSidebar.Name = "btnLinkCrpvaSidebar";
            btnLinkCrpvaSidebar.Click += btnCrpva_Click;

            var btnLinkRuatSidebar = CrearBotonAccesoRuat("RUAT");
            btnLinkRuatSidebar.Name = "btnLinkRuatSidebar";
            btnLinkRuatSidebar.Click += btnRuat_Click;

            // Se agregan con DockStyle.Bottom.
            // Para que RUAT quede arriba y CRPVA abajo:
            pnlSidebar.Controls.Add(new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 1,
                BackColor = Color.FromArgb(40, 60, 90)
            });
            pnlSidebar.Controls.Add(btnLinkRuatSidebar); // RUAT DOCK.BOTTOM (se va abajo)
            pnlSidebar.Controls.Add(new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 1,
                BackColor = Color.FromArgb(40, 60, 90)
            });
            pnlSidebar.Controls.Add(btnLinkCrpvaSidebar); // CRPVA DOCK.BOTTOM (se pone ENCIMA de RUAT)

            // ── Botones de navegación
            // Se agregan en orden INVERSO al visual deseado porque
            // DockStyle.Top: último agregado = más arriba.
            // Visual: Inicio → Ventas → Vehículos → Marcas → Reportes → Config
            // Agregado: Config → Reportes → Marcas → Vehículos → Ventas → Inicio (último=arriba)
            var items = new (string ico, string lbl, Action? fn)[]
            {
                ("🏠", "Inicio",    null),
                ("💰", "Ventas",    () => verTodasLasVentasToolStripMenuItem_Click(this, EventArgs.Empty)),
                ("🚗", "Vehículos", () => gestionVehiculosToolStripMenuItem_Click(this, EventArgs.Empty)),
                ("🔖", "Marcas",    () => gestionMarcasToolStripMenuItem_Click(this, EventArgs.Empty)),
            };

            for (int i = items.Length - 1; i >= 0; i--)
            {
                var (ico, lbl, fn) = items[i];
                var btn = CrearBotonSidebar(ico, lbl);

                if (lbl == "Inicio") { AplicarActivo(btn); sidebarActivo = btn; }

                var fnLocal = fn;
                btn.Click += (s, e) =>
                {
                    if (sidebarActivo != null) AplicarInactivo(sidebarActivo);
                    AplicarActivo(btn);
                    sidebarActivo = btn;
                    fnLocal?.Invoke();
                };
                pnlSidebar.Controls.Add(btn);
            }

            // ── Separador entre logo y botones
            pnlSidebar.Controls.Add(new Panel
            {
                Dock = DockStyle.Top, Height = 1,
                BackColor = Color.FromArgb(40, 60, 90)
            });

            // ── Cabecera (agregada AL FINAL → índice más alto → aparece ARRIBA)
            var pnlLogo = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 72,
                BackColor = MC.SidebarTop
            };
            pnlLogo.Controls.Add(new Label
            {
                Text      = "AUTO VENTA GABRIEL",
                Font      = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock      = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding   = new Padding(4)
            });
            pnlSidebar.Controls.Add(pnlLogo);   // último → arriba

            // Sidebar al form DESPUÉS de pnlContent (índice superior → acopla Left primero)
            this.Controls.Add(pnlSidebar);
        }

        private Button CrearBotonAccesoRuat(string texto)
        {
            var btn = new Button
            {
                Text      = texto,
                Font      = new Font("Montserrat", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(13, 24, 46),
                BackColor = Color.FromArgb(255, 255, 255),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.BottomCenter,
                ImageAlign = ContentAlignment.TopCenter,
                TextImageRelation = TextImageRelation.ImageAboveText,
                Dock      = DockStyle.Bottom,
                Height    = 62,
                Cursor    = Cursors.Hand,
                Padding   = new Padding(6, 4, 4, 6)
            };

            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Color.FromArgb(0, 92, 122);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 189, 45);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(236, 153, 0);

            var rutaLogo = Path.Combine(AppContext.BaseDirectory, "Resources", "ruat.png");
            if (File.Exists(rutaLogo))
            {
                using var imagenOriginal = Image.FromFile(rutaLogo);
                btn.Image = RedimensionarImagen(imagenOriginal, 86, 86);
            }

            return btn;
        }

        private Button CrearBotonSidebar(string ico, string txt)
        {
            var btn = new Button
            {
                Text      = $"  {ico}  {txt}",
                Font      = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(160, 185, 220),
                BackColor = MC.SidebarBg,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock      = DockStyle.Top,
                Height    = 46,
                Cursor    = Cursors.Hand,
                Padding   = new Padding(6, 0, 0, 0),
                Name      = $"btnNav{txt.Replace(" ", "")}"
            };
            btn.FlatAppearance.BorderSize           = 0;
            btn.FlatAppearance.MouseOverBackColor   = Color.FromArgb(37, 60, 105);
            btn.FlatAppearance.MouseDownBackColor   = Color.FromArgb(52, 152, 219);
            btn.MouseEnter += (s, e) => { if (btn != sidebarActivo) btn.ForeColor = Color.White; };
            btn.MouseLeave += (s, e) => { if (btn != sidebarActivo) btn.ForeColor = Color.FromArgb(160, 185, 220); };
            return btn;
        }

        private static void AplicarActivo(Button b)
        {
            b.BackColor = MC.SidebarActive;
            b.ForeColor = Color.White;
            b.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
        }
        private static void AplicarInactivo(Button b)
        {
            b.BackColor = MC.SidebarBg;
            b.ForeColor = Color.FromArgb(160, 185, 220);
            b.Font      = new Font("Segoe UI", 10F);
        }

        // ══════════════════════════════════════════════════════════════════
        //  3. MÉTRICAS
        // ══════════════════════════════════════════════════════════════════
        private void CrearMetricas()
        {
            pnlMetricas = new Panel
            {
                Name      = "pnlMetricas",
                Dock      = DockStyle.Top,
                Height    = 110,
                BackColor = MC.ContentBg,
                Padding   = new Padding(12, 8, 12, 8)
            };
            panelMetricas.Clear();

            var defs = new (string ico, string tit, Color col)[]
            {
                ("💰", "Ventas del Día",  MC.MetBlue),
                ("📅", "Ventas del Mes",  MC.MetRed),
                ("🚗", "Autos en Stock",  MC.MetGreen),
                ("👥", "Clientes",        MC.MetPurple),
            };

            foreach (var d in defs)
            {
                var c = CrearCardMetrica(d.ico, d.tit, d.col);
                pnlMetricas.Controls.Add(c);
                panelMetricas.Add(c);
            }

            pnlContent.Controls.Add(pnlMetricas);   // índice 1 en pnlContent
        }

        private Panel CrearCardMetrica(string ico, string tit, Color acento)
        {
            var card = new Panel { BackColor = MC.CardBg, BorderStyle = BorderStyle.None };

            card.Controls.Add(new Panel { BackColor = acento, Dock = DockStyle.Top, Height = 4 });

            card.Controls.Add(new Label
            {
                Text = ico, Font = new Font("Segoe UI", 15F),
                ForeColor = acento, BackColor = Color.Transparent,
                AutoSize = false, Location = new Point(10, 12),
                Size = new Size(32, 32), TextAlign = ContentAlignment.MiddleCenter
            });
            card.Controls.Add(new Label
            {
                Text = tit, Font = new Font("Segoe UI", 7.5F),
                ForeColor = MC.TextGray, BackColor = Color.Transparent,
                AutoSize = false, Location = new Point(48, 12),
                Size = new Size(120, 14), TextAlign = ContentAlignment.MiddleLeft
            });
            var lblVal = new Label
            {
                Text = "—", Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = MC.TextPrimary, BackColor = Color.Transparent,
                AutoSize = false, Location = new Point(46, 26),
                Size = new Size(120, 36), TextAlign = ContentAlignment.MiddleLeft,
                Tag = "valor"
            };
            card.Controls.Add(lblVal);

            card.Paint += (s, e) =>
            {
                using var p = new Pen(MC.Divider, 1);
                e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
            };
            return card;
        }

        private void RecalcMetricas()
        {
            if (pnlMetricas == null || panelMetricas.Count == 0) return;
            int gap = 10, mx = 12;
            int w = Math.Max(130, (pnlMetricas.Width - mx * 2 - gap * (panelMetricas.Count - 1)) / panelMetricas.Count);
            int x = mx;
            foreach (var c in panelMetricas)
            {
                c.Size     = new Size(w, pnlMetricas.Height - 18);
                c.Location = new Point(x, 8);
                foreach (Control ctrl in c.Controls)
                    if (ctrl is Label l && l.Tag?.ToString() == "valor")
                        l.Size = new Size(w - 54, 36);
                x += w + gap;
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  4. HEADER (sin logo RUAT — ese va en el sidebar)
        // ══════════════════════════════════════════════════════════════════
        private void CrearHeader()
        {
            pnlHeader = new Panel
            {
                Name      = "pnlHeader",
                Dock      = DockStyle.Top,
                Height    = 72,
                BackColor = MC.HeaderBg,
                Padding   = new Padding(18, 0, 18, 0)
            };

            var pnlCenterHeader = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 8)
            };

            // Título y subtítulo centrados
            var lblTituloHeader = new Label
            {
                Text = "AUTO VENTA GABRIEL",
                Font = new Font("Segoe UI", 26F, FontStyle.Bold),
                ForeColor = MC.TextPrimary,
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblSubtituloHeader = new Label
            {
                Text = "Sistema de gestión comercial automotriz",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = MC.TextGray,
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlCenterHeader.Controls.Add(lblSubtituloHeader);
            pnlCenterHeader.Controls.Add(lblTituloHeader);

            // Panel derecho: fecha + usuario
            var pnlRight = new Panel
            {
                Dock = DockStyle.Right, Width = 235,
                BackColor = Color.Transparent
            };
            lblFechaHora = new Label
            {
                Font      = new Font("Segoe UI", 8.5F),
                ForeColor = MC.TextGray,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight,
                Dock      = DockStyle.Fill,
                Padding   = new Padding(0, 0, 8, 0)
            };
            ActualizarFecha();
            pnlRight.Controls.Add(lblFechaHora);
            pnlHeader.Controls.Add(pnlRight);
            pnlHeader.Controls.Add(pnlCenterHeader);

            // Línea divisoria inferior
            pnlHeader.Controls.Add(new Panel
            {
                Dock = DockStyle.Bottom, Height = 1,
                BackColor = MC.Divider
            });

            // Agregado AL FINAL a pnlContent → índice más alto → aparece ARRIBA
            pnlContent.Controls.Add(pnlHeader);
        }

        private void ActualizarFecha()
        {
            if (lblFechaHora == null) return;
            lblFechaHora.Text = $"📅  {DateTime.Now:ddd, dd MMM yyyy}\n👤  Administrador";
        }

        // ══════════════════════════════════════════════════════════════════
        //  5. GRID DE MARCAS
        // ══════════════════════════════════════════════════════════════════
        private void ConfigurarGridMarcas()
        {
            if (tableLayoutPanel1 == null) return;

            tableLayoutPanel1.BackColor       = MC.ContentBg;
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
            tableLayoutPanel1.Padding         = new Padding(10, 8, 10, 10);

            foreach (Control c in tableLayoutPanel1.Controls)
                if (c is Button b) EstilizarBotonMarca(b);

            tableLayoutPanel1.ControlAdded += (s, e) =>
            {
                if (e.Control is Button b) EstilizarBotonMarca(b);
            };
        }

        private static void EstilizarBotonMarca(Button btn)
        {
            btn.FlatStyle                = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 2;
            btn.Margin                   = new Padding(8);
            btn.Font                     = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor                   = Cursors.Hand;
            btn.ImageAlign               = ContentAlignment.MiddleCenter;
            btn.TextAlign                = ContentAlignment.BottomCenter;
            btn.TextImageRelation        = TextImageRelation.ImageAboveText;
        }

        // ══════════════════════════════════════════════════════════════════
        //  6. MÉTRICAS REALES DESDE LA BASE DE DATOS
        // ══════════════════════════════════════════════════════════════════

        /// <summary>
        /// Consulta la BD y actualiza los 4 gadgets de métricas.
        /// Llámalo desde Form1.cs después de cualquier operación que
        /// pueda cambiar ventas, stock o clientes.
        /// </summary>
        public async Task RefreshMetricsAsync()
        {
            try
            {
                if (_context == null || panelMetricas.Count < 4) return;

                var hoy = DateTime.Today;
                var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);

                // Consultas asíncronas
                int ventasHoy  = await _context.Ventas
                    .CountAsync(v => v.FechaVenta.Date == hoy);

                int ventasMes  = await _context.Ventas
                    .CountAsync(v => v.FechaVenta >= inicioMes);

                int stock      = await _context.Vehiculos
                    .CountAsync(v => v.Disponible);

                // Clientes únicos (por nombre) — ajustar si hay entidad Cliente
                int clientes   = await _context.Ventas
                    .Select(v => v.NombreCliente)
                    .Distinct()
                    .CountAsync();

                // Actualizar UI en el hilo principal
                if (this.InvokeRequired)
                    this.Invoke(() => SetMetricValues(ventasHoy, ventasMes, stock, clientes));
                else
                    SetMetricValues(ventasHoy, ventasMes, stock, clientes);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RefreshMetrics] {ex.Message}");
            }
        }

        private void SetMetricValues(int dia, int mes, int stock, int clientes)
        {
            var vals = new[] { dia, mes, stock, clientes };
            for (int i = 0; i < Math.Min(vals.Length, panelMetricas.Count); i++)
                foreach (Control c in panelMetricas[i].Controls)
                    if (c is Label l && l.Tag?.ToString() == "valor")
                        l.Text = vals[i].ToString();
        }

        /// <summary>
        /// Versión síncrona de compatibilidad (no bloquea UI usando Task.Run).
        /// </summary>
        public void UpdateMetrics(int ventasHoy = 0, int ventasMes = 0,
                                  int stock = 0, int clientes = 0)
            => SetMetricValues(ventasHoy, ventasMes, stock, clientes);
    }
}
