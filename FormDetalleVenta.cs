using RegistroVentasAutos.Models;
using System.Drawing;
using System.Windows.Forms;

namespace RegistroVentasAutos
{
    /// <summary>
    /// Vista de detalle completo de una venta — diseño moderno.
    /// Solo lectura, sin lógica de negocio.
    /// </summary>
    public class FormDetalleVenta : Form
    {
        private readonly Venta _venta;

        private static readonly Color BgColor     = Color.FromArgb(244, 246, 248);
        private static readonly Color HeaderColor  = Color.FromArgb(21, 37, 66);
        private static readonly Color CardBg       = Color.White;
        private static readonly Color Divider      = Color.FromArgb(229, 231, 235);
        private static readonly Color TextPrimary  = Color.FromArgb(31, 41, 55);
        private static readonly Color TextGray     = Color.FromArgb(107, 114, 128);
        private static readonly Color AccentBlue   = Color.FromArgb(41, 128, 185);
        private static readonly Color AccentGreen  = Color.FromArgb(39, 174, 96);
        private static readonly Color AccentRed    = Color.FromArgb(231, 76, 60);
        private static readonly Font  FontUI       = new Font("Segoe UI", 9.5F);
        private static readonly Font  FontBold     = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private static readonly Font  FontSection  = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        private const decimal TipoCambioUsdDefault = 7m;
        private decimal _tipoCambioUsd = TipoCambioUsdDefault;

        // Ancho útil del contenido (form 660 - padding 20*2 - scrollbar 18)
        private const int FORM_W  = 660;
        private const int INNER_W = 600;   // ancho real de cada card/sección
        private const int PAD_X   = 18;    // margen lateral

        public FormDetalleVenta(Venta venta)
        {
            _venta = venta;
            BuildUI();
        }

        private void BuildUI()
        {
            Text            = $"Detalle de Venta  #{_venta.Id}";
            BackColor       = BgColor;
            Font            = FontUI;
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
            ClientSize      = new Size(FORM_W, 640);

            SuspendLayout();

            // ── Header ────────────────────────────────────────────────────
            var pnlHeader = new Panel
            {
                BackColor = HeaderColor,
                Dock      = DockStyle.Top,
                Height    = 72
            };

            pnlHeader.Controls.Add(new Label
            {
                Text      = $"🧾  Detalle de Venta  ·  #{_venta.Id}",
                Font      = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Dock      = DockStyle.Left,
                Width     = 380,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(PAD_X, 0, 0, 0)
            });

            pnlHeader.Controls.Add(new Label
            {
                Text      = $"📅  {_venta.FechaVenta:ddd, dd MMMM yyyy}",
                Font      = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(160, 190, 220),
                BackColor = Color.Transparent,
                Dock      = DockStyle.Right,
                Width     = 240,
                TextAlign = ContentAlignment.MiddleRight,
                Padding   = new Padding(0, 0, PAD_X, 0)
            });

            // ── Barra inferior ────────────────────────────────────────────
            var pnlBottom = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 56,
                BackColor = CardBg
            };
            pnlBottom.Paint += (s, e) =>
            {
                using var p = new Pen(Divider, 1);
                e.Graphics.DrawLine(p, 0, 0, pnlBottom.Width, 0);
            };

            var btnCerrar = new Button
            {
                Text      = "  ✖  Cerrar",
                Font      = FontBold,
                BackColor = AccentBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size      = new Size(150, 36),
                Location  = new Point(FORM_W - 170, 10),
                Cursor    = Cursors.Hand,
                Anchor    = AnchorStyles.Right | AnchorStyles.Top
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Click += (s, e) => Close();
            pnlBottom.Controls.Add(btnCerrar);

            // ── Panel de scroll (contiene todas las secciones) ────────────
            var pnlScroll = new Panel
            {
                Dock       = DockStyle.Fill,
                AutoScroll = true,
                BackColor  = BgColor,
                Padding    = new Padding(PAD_X, PAD_X, 0, PAD_X)
            };

            // Acumulador Y para posicionar controles dentro del scroll
            int y = 0;

            // ── Tipo de cambio editable ──────────────────────────────────
            var pnlTipoCambio = new Panel
            {
                BackColor = CardBg,
                Location = new Point(0, y),
                Size = new Size(INNER_W, 44)
            };

            pnlTipoCambio.Controls.Add(new Label
            {
                Text = "Tipo de cambio (Bs/USD):",
                Font = FontBold,
                ForeColor = TextPrimary,
                BackColor = Color.Transparent,
                AutoSize = false,
                Location = new Point(14, 12),
                Size = new Size(180, 20),
                TextAlign = ContentAlignment.MiddleLeft
            });

            var nudTipoCambio = new NumericUpDown
            {
                DecimalPlaces = 2,
                Minimum = 0.01M,
                Maximum = 1000M,
                Increment = 0.10M,
                Value = _tipoCambioUsd,
                Font = FontUI,
                Location = new Point(196, 10),
                Size = new Size(110, 24),
                ThousandsSeparator = true
            };
            nudTipoCambio.ValueChanged += (_, _) =>
            {
                if (nudTipoCambio.Value <= 0)
                {
                    return;
                }

                _tipoCambioUsd = nudTipoCambio.Value;
                Controls.Clear();
                BuildUI();
            };
            pnlTipoCambio.Controls.Add(nudTipoCambio);

            pnlTipoCambio.Paint += (s, e) =>
            {
                using var p = new Pen(Divider, 1);
                e.Graphics.DrawRectangle(p, 0, 0, pnlTipoCambio.Width - 1, pnlTipoCambio.Height - 1);
            };

            pnlScroll.Controls.Add(pnlTipoCambio);
            y += pnlTipoCambio.Height + 12;

            // ── 1. Card de ganancia destacada ─────────────────────────────
            decimal ganancia = _venta.GananciaReal;
            Color   gaColor  = ganancia > 0 ? AccentGreen : ganancia < 0 ? AccentRed : TextGray;
            string  gaIcono  = ganancia > 0 ? "📈" : ganancia < 0 ? "📉" : "➡️";
            string  gaLabel  = ganancia > 0 ? "Ganancia positiva" : ganancia < 0 ? "Pérdida" : "Sin ganancia";

            var cardGanancia = CrearCardDestacada(
                gaIcono, gaLabel,
                FormatearMontoDual(Math.Abs(ganancia)),
                $"Porcentaje: {_venta.PorcentajeGananciaReal:F1}%   ·   Precio venta: {FormatearMontoDual(_venta.PrecioVenta)}",
                gaColor, INNER_W);

            cardGanancia.Location = new Point(0, y);
            pnlScroll.Controls.Add(cardGanancia);
            y += cardGanancia.Height + 16;

            // ── 2. Datos del cliente ───────────────────────────────────────
            y = AgregarSeccion(pnlScroll, "👤  Datos del Cliente", y, INNER_W);

            y = AgregarGrilla(pnlScroll, new[]
            {
                ("Nombre completo", _venta.NombreCliente       ?? "—"),
                ("Teléfono",        _venta.TelefonoCliente      ?? "No registrado"),
                ("Email",           _venta.EmailCliente         ?? "No registrado"),
                ("Forma de pago",   _venta.FormaPago            ?? "—"),
            }, y, INNER_W);
            y += 16;

            // ── 3. Datos del vehículo ──────────────────────────────────────
            var vh = _venta.Vehiculo;
            y = AgregarSeccion(pnlScroll, "🚗  Datos del Vehículo", y, INNER_W);

            y = AgregarGrilla(pnlScroll, new[]
            {
                ("Marca",          vh?.Marca?.Nombre ?? "—"),
                ("Modelo",         vh?.Modelo        ?? "—"),
                ("Año",            vh?.Ano.ToString() ?? "—"),
                ("Color",          vh?.Color         ?? "—"),
                ("Placa",          vh?.Placa         ?? "N/A"),
                ("Precio de compra", vh != null ? FormatearMontoDual(vh.PrecioCompra) : "—"),
            }, y, INNER_W);
            y += 16;

            // ── 4. Resumen financiero ──────────────────────────────────────
            y = AgregarSeccion(pnlScroll, "💰  Resumen Financiero", y, INNER_W);

            y = AgregarGrilla(pnlScroll, new[]
            {
                ("Precio de venta",  FormatearMontoDual(_venta.PrecioVenta)),
                ("Precio de compra", vh != null ? FormatearMontoDual(vh.PrecioCompra) : "—"),
                ("Ganancia neta",    FormatearMontoDual(ganancia)),
                ("% de ganancia",    $"{_venta.PorcentajeGananciaReal:F1}%"),
                ("Tipo de cambio",   $"1 USD = Bs {_tipoCambioUsd:N2}"),
                ("Estado",           _venta.EstadoGanancia ?? "—"),
                ("Fecha de venta",   _venta.FechaVenta.ToString("dd/MM/yyyy HH:mm")),
            }, y, INNER_W);
            y += 16;

            // ── 5. Notas (si existen) ─────────────────────────────────────
            if (!string.IsNullOrWhiteSpace(_venta.Notas) && _venta.Notas != "Sin notas")
            {
                y = AgregarSeccion(pnlScroll, "📝  Notas", y, INNER_W);

                var txtNotas = new RichTextBox
                {
                    Text        = _venta.Notas,
                    Font        = FontUI,
                    ForeColor   = TextGray,
                    BackColor   = CardBg,
                    ReadOnly    = true,
                    BorderStyle = BorderStyle.None,
                    ScrollBars  = RichTextBoxScrollBars.None,
                    Location    = new Point(0, y),
                    Size        = new Size(INNER_W, 70),
                    Padding     = new Padding(10)
                };
                pnlScroll.Controls.Add(txtNotas);
                y += 86;
            }

            // Ajustar alto del contenedor virtual del scroll
            pnlScroll.AutoScrollMinSize = new Size(0, y + PAD_X);

            // ── Ensamblar en el form ──────────────────────────────────────
            // Fill → Bottom → luego Top (último = más arriba)
            Controls.Add(pnlScroll);
            Controls.Add(pnlBottom);
            Controls.Add(pnlHeader);

            ResumeLayout(false);
        }

        // ══════════════════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════════════════

        /// <summary>Card grande con acento de color lateral.</summary>
        private static Panel CrearCardDestacada(
            string ico, string tit, string val, string sub, Color acento, int w)
        {
            var card = new Panel
            {
                Location    = new Point(0, 0),
                Size        = new Size(w, 96),
                BackColor   = CardBg
            };

            // Barra lateral de acento (5px)
            card.Controls.Add(new Panel
            {
                BackColor = acento, Dock = DockStyle.Left, Width = 5
            });

            // Icono
            card.Controls.Add(new Label
            {
                Text      = ico,
                Font      = new Font("Segoe UI", 24F),
                ForeColor = acento,
                BackColor = Color.Transparent,
                AutoSize  = false,
                Location  = new Point(18, 10),
                Size      = new Size(48, 48),
                TextAlign = ContentAlignment.MiddleCenter
            });

            // Título pequeño
            card.Controls.Add(new Label
            {
                Text      = tit,
                Font      = new Font("Segoe UI", 8F),
                ForeColor = TextGray,
                BackColor = Color.Transparent,
                AutoSize  = false,
                Location  = new Point(76, 14),
                Size      = new Size(w - 90, 16),
                TextAlign = ContentAlignment.MiddleLeft
            });

            // Valor grande
            card.Controls.Add(new Label
            {
                Text      = val,
                Font      = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = acento,
                BackColor = Color.Transparent,
                AutoSize  = false,
                Location  = new Point(74, 28),
                Size      = new Size(w - 88, 36),
                TextAlign = ContentAlignment.MiddleLeft
            });

            // Subtítulo en la parte baja
            card.Controls.Add(new Label
            {
                Text      = sub,
                Font      = new Font("Segoe UI", 8F),
                ForeColor = TextGray,
                BackColor = Color.Transparent,
                AutoSize  = false,
                Location  = new Point(76, 70),
                Size      = new Size(w - 88, 18),
                TextAlign = ContentAlignment.MiddleLeft
            });

            card.Paint += PintarBorde;
            return card;
        }

        /// <summary>Agrega una etiqueta de sección (título) y retorna la Y siguiente.</summary>
        private int AgregarSeccion(Panel parent, string titulo, int y, int w)
        {
            var lbl = new Label
            {
                Text        = titulo,
                Font        = FontSection,
                ForeColor   = TextPrimary,
                BackColor   = Color.Transparent,
                AutoSize    = false,
                Location    = new Point(0, y),
                Size        = new Size(w, 30),
                TextAlign   = ContentAlignment.MiddleLeft
            };
            parent.Controls.Add(lbl);
            return y + 34;
        }

        /// <summary>
        /// Agrega una grilla de datos en 2 columnas y retorna la Y siguiente.
        /// Cada fila tiene: label pequeño arriba + valor bold abajo.
        /// </summary>
        private int AgregarGrilla(Panel parent, (string label, string valor)[] campos, int y, int w)
        {
            const int ROW_H  = 50;  // altura por fila en px (suficiente para label + valor)
            const int COL_P  = 16;  // padding interno horizontal por celda
            int       colW   = w / 2;
            int       filas  = (int)Math.Ceiling(campos.Length / 2.0);
            int       totalH = filas * ROW_H;

            var pnlGrilla = new Panel
            {
                BackColor   = CardBg,
                Location    = new Point(0, y),
                Size        = new Size(w, totalH),
                BorderStyle = BorderStyle.None
            };

            for (int i = 0; i < campos.Length; i++)
            {
                int col  = i % 2;
                int fila = i / 2;
                int px   = col * colW + COL_P;
                int py   = fila * ROW_H;

                // Label descriptivo pequeño
                pnlGrilla.Controls.Add(new Label
                {
                    Text      = campos[i].label,
                    Font      = new Font("Segoe UI", 7.5F),
                    ForeColor = TextGray,
                    BackColor = CardBg,
                    AutoSize  = false,
                    Location  = new Point(px, py + 7),
                    Size      = new Size(colW - COL_P * 2, 16),
                    TextAlign = ContentAlignment.MiddleLeft
                });

                // Valor principal en bold
                pnlGrilla.Controls.Add(new Label
                {
                    Text      = campos[i].valor,
                    Font      = FontBold,
                    ForeColor = TextPrimary,
                    BackColor = CardBg,
                    AutoSize  = false,
                    Location  = new Point(px, py + 24),
                    Size      = new Size(colW - COL_P * 2, 20),
                    TextAlign = ContentAlignment.MiddleLeft
                });
            }

            // Dibujar bordes y separadores
            pnlGrilla.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using var penBorde = new Pen(Divider, 1);

                // Borde exterior
                g.DrawRectangle(penBorde, 0, 0, pnlGrilla.Width - 1, pnlGrilla.Height - 1);

                // Separador vertical entre columnas
                g.DrawLine(penBorde, colW, 4, colW, pnlGrilla.Height - 4);

                // Separadores horizontales entre filas
                for (int r = 1; r < filas; r++)
                    g.DrawLine(penBorde, 4, r * ROW_H, pnlGrilla.Width - 4, r * ROW_H);
            };

            parent.Controls.Add(pnlGrilla);
            return y + totalH + 6;
        }

        private static void PintarBorde(object? s, PaintEventArgs e)
        {
            if (s is not Panel p) return;
            using var pen = new Pen(Divider, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
        }

        private string FormatearMontoDual(decimal montoBs)
        {
            var montoUsd = _tipoCambioUsd > 0 ? montoBs / _tipoCambioUsd : 0;
            return $"Bs {montoBs:N2}    ||    USD $ {montoUsd:N2}";
        }
    }
}
