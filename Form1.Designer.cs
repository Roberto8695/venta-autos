namespace RegistroVentasAutos
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo = null!;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1 = null!;
        private System.Windows.Forms.Button[] btnMarcas = null!;
        private System.Windows.Forms.Button btnRuat = null!;
        private System.Windows.Forms.MenuStrip menuStrip1 = null!;
        private System.Windows.Forms.ToolStripMenuItem ventasToolStripMenuItem = null!;
        private System.Windows.Forms.ToolStripMenuItem verTodasLasVentasToolStripMenuItem = null!;
        private System.Windows.Forms.ToolStripMenuItem gestionToolStripMenuItem = null!;
        private System.Windows.Forms.ToolStripMenuItem gestionVehiculosToolStripMenuItem = null!;
        private System.Windows.Forms.ToolStripMenuItem gestionMarcasToolStripMenuItem = null!;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            menuStrip1 = new MenuStrip();
            ventasToolStripMenuItem = new ToolStripMenuItem();
            verTodasLasVentasToolStripMenuItem = new ToolStripMenuItem();
            gestionToolStripMenuItem = new ToolStripMenuItem();
            gestionVehiculosToolStripMenuItem = new ToolStripMenuItem();
            gestionMarcasToolStripMenuItem = new ToolStripMenuItem();
            btnRuat = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.FromArgb(41, 128, 185);
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 24);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Padding = new Padding(0, 20, 0, 20);
            lblTitulo.Size = new Size(1200, 90);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "AUTO VENTA GABRIEL";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Click += lblTitulo_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.FromArgb(240, 240, 240);
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 114);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(20);
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1200, 586);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { ventasToolStripMenuItem, gestionToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1200, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // ventasToolStripMenuItem
            // 
            ventasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { verTodasLasVentasToolStripMenuItem });
            ventasToolStripMenuItem.Name = "ventasToolStripMenuItem";
            ventasToolStripMenuItem.Size = new Size(53, 20);
            ventasToolStripMenuItem.Text = "Ventas";
            // 
            // verTodasLasVentasToolStripMenuItem
            // 
            verTodasLasVentasToolStripMenuItem.Name = "verTodasLasVentasToolStripMenuItem";
            verTodasLasVentasToolStripMenuItem.Size = new Size(176, 22);
            verTodasLasVentasToolStripMenuItem.Text = "Ver todas las ventas";
            verTodasLasVentasToolStripMenuItem.Click += verTodasLasVentasToolStripMenuItem_Click;
            // 
            // gestionToolStripMenuItem
            // 
            gestionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gestionVehiculosToolStripMenuItem, gestionMarcasToolStripMenuItem });
            gestionToolStripMenuItem.Name = "gestionToolStripMenuItem";
            gestionToolStripMenuItem.Size = new Size(59, 20);
            gestionToolStripMenuItem.Text = "Gestión";
            // 
            // gestionVehiculosToolStripMenuItem
            // 
            gestionVehiculosToolStripMenuItem.Name = "gestionVehiculosToolStripMenuItem";
            gestionVehiculosToolStripMenuItem.Size = new Size(183, 22);
            gestionVehiculosToolStripMenuItem.Text = "Gestión de Vehículos";
            gestionVehiculosToolStripMenuItem.Click += gestionVehiculosToolStripMenuItem_Click;
            // 
            // gestionMarcasToolStripMenuItem
            // 
            gestionMarcasToolStripMenuItem.Name = "gestionMarcasToolStripMenuItem";
            gestionMarcasToolStripMenuItem.Size = new Size(183, 22);
            gestionMarcasToolStripMenuItem.Text = "Gestión de Marcas";
            gestionMarcasToolStripMenuItem.Click += gestionMarcasToolStripMenuItem_Click;
            // 
            // btnRuat
            // 
            btnRuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRuat.BackColor = Color.White;
            btnRuat.Cursor = Cursors.Hand;
            btnRuat.FlatAppearance.BorderColor = Color.FromArgb(0, 123, 191);
            btnRuat.FlatAppearance.BorderSize = 2;
            btnRuat.FlatStyle = FlatStyle.Flat;
            btnRuat.Location = new Point(1020, 44);
            btnRuat.Name = "btnRuat";
            btnRuat.Size = new Size(160, 50);
            btnRuat.TabIndex = 4;
            btnRuat.UseVisualStyleBackColor = false;
            btnRuat.Click += btnRuat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1200, 700);
            Controls.Add(btnRuat);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(lblTitulo);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(1000, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AUTO VENTA GABRIEL";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}