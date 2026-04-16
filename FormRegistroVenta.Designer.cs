namespace RegistroVentasAutos
{
    partial class FormRegistroVenta
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox gbVehiculo;
        private System.Windows.Forms.GroupBox gbCliente;
        private System.Windows.Forms.GroupBox gbVenta;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.Label lblAno;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.Label labelPlaca;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.Label lblPrecioOriginal;
        private System.Windows.Forms.TextBox txtNombreCliente;
        private System.Windows.Forms.TextBox txtTelefonoCliente;
        private System.Windows.Forms.TextBox txtEmailCliente;
        private System.Windows.Forms.TextBox txtPrecioVenta;
        private System.Windows.Forms.ComboBox cmbFormaPago;
        private System.Windows.Forms.TextBox txtNotas;
        private System.Windows.Forms.Button btnGuardarVenta;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.DateTimePicker dtpFechaVenta;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private Label lblPrecioVenta;
        private Label lblFechaVenta;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbVehiculo = new System.Windows.Forms.GroupBox();
            this.lblPrecioOriginal = new System.Windows.Forms.Label();
            this.lblColor = new System.Windows.Forms.Label();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.labelPlaca = new System.Windows.Forms.Label();
            this.lblAno = new System.Windows.Forms.Label();
            this.lblModelo = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbCliente = new System.Windows.Forms.GroupBox();
            this.txtEmailCliente = new System.Windows.Forms.TextBox();
            this.txtTelefonoCliente = new System.Windows.Forms.TextBox();
            this.txtNombreCliente = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.gbVenta = new System.Windows.Forms.GroupBox();
            this.txtNotas = new System.Windows.Forms.TextBox();
            this.cmbFormaPago = new System.Windows.Forms.ComboBox();
            this.txtPrecioVenta = new System.Windows.Forms.TextBox();
            this.dtpFechaVenta = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblPrecioVenta = new System.Windows.Forms.Label();
            this.lblFechaVenta = new System.Windows.Forms.Label();
            this.btnGuardarVenta = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.gbVehiculo.SuspendLayout();
            this.gbCliente.SuspendLayout();
            this.gbVenta.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // gbVehiculo
            // 
            this.gbVehiculo.Controls.Add(this.labelPlaca);
            this.gbVehiculo.Controls.Add(this.lblPrecioOriginal);
            this.gbVehiculo.Controls.Add(this.lblColor);
            this.gbVehiculo.Controls.Add(this.lblPlaca);
            this.gbVehiculo.Controls.Add(this.lblAno);
            this.gbVehiculo.Controls.Add(this.lblModelo);
            this.gbVehiculo.Controls.Add(this.label4);
            this.gbVehiculo.Controls.Add(this.label3);
            this.gbVehiculo.Controls.Add(this.label2);
            this.gbVehiculo.Controls.Add(this.label1);
            this.gbVehiculo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.gbVehiculo.Location = new System.Drawing.Point(12, 12);
            this.gbVehiculo.Name = "gbVehiculo";
            this.gbVehiculo.Size = new System.Drawing.Size(560, 150);
            this.gbVehiculo.TabIndex = 0;
            this.gbVehiculo.TabStop = false;
            this.gbVehiculo.Text = "Información del Vehículo";
            
            // 
            // lblPrecioOriginal
            // 
            this.lblPrecioOriginal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPrecioOriginal.Location = new System.Drawing.Point(350, 78);
            this.lblPrecioOriginal.Name = "lblPrecioOriginal";
            this.lblPrecioOriginal.Size = new System.Drawing.Size(200, 40);
            this.lblPrecioOriginal.TabIndex = 7;
            this.lblPrecioOriginal.Text = "$0.00";
            
            // 
            // lblPlaca
            // 
            this.lblPlaca.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPlaca.Location = new System.Drawing.Point(80, 110);
            this.lblPlaca.Name = "lblPlaca";
            this.lblPlaca.Size = new System.Drawing.Size(200, 20);
            this.lblPlaca.TabIndex = 8;
            this.lblPlaca.Text = "N/A";
            
            // 
            // lblColor
            // 
            this.lblColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblColor.Location = new System.Drawing.Point(350, 50);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(200, 20);
            this.lblColor.TabIndex = 6;
            this.lblColor.Text = "Color";
            
            // 
            // lblAno
            // 
            this.lblAno.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblAno.Location = new System.Drawing.Point(80, 80);
            this.lblAno.Name = "lblAno";
            this.lblAno.Size = new System.Drawing.Size(200, 20);
            this.lblAno.TabIndex = 5;
            this.lblAno.Text = "2023";
            
            // 
            // lblModelo
            // 
            this.lblModelo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblModelo.Location = new System.Drawing.Point(80, 50);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(200, 20);
            this.lblModelo.TabIndex = 4;
            this.lblModelo.Text = "Modelo";
            
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label4.Location = new System.Drawing.Point(280, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Precio:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label3.Location = new System.Drawing.Point(290, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Color:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label2.Location = new System.Drawing.Point(20, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Año:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            // 
            // labelPlaca
            // 
            this.labelPlaca.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.labelPlaca.Location = new System.Drawing.Point(20, 110);
            this.labelPlaca.Name = "labelPlaca";
            this.labelPlaca.Size = new System.Drawing.Size(60, 20);
            this.labelPlaca.TabIndex = 9;
            this.labelPlaca.Text = "Placa:";
            this.labelPlaca.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label1.Location = new System.Drawing.Point(20, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Modelo:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            // 
            // gbCliente
            // 
            this.gbCliente.Controls.Add(this.txtEmailCliente);
            this.gbCliente.Controls.Add(this.txtTelefonoCliente);
            this.gbCliente.Controls.Add(this.txtNombreCliente);
            this.gbCliente.Controls.Add(this.label7);
            this.gbCliente.Controls.Add(this.label6);
            this.gbCliente.Controls.Add(this.label5);
            this.gbCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.gbCliente.Location = new System.Drawing.Point(12, 180);
            this.gbCliente.Name = "gbCliente";
            this.gbCliente.Size = new System.Drawing.Size(560, 140);
            this.gbCliente.TabIndex = 1;
            this.gbCliente.TabStop = false;
            this.gbCliente.Text = "Datos del Cliente";
            
            // 
            // txtEmailCliente
            // 
            this.txtEmailCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtEmailCliente.Location = new System.Drawing.Point(120, 100);
            this.txtEmailCliente.Name = "txtEmailCliente";
            this.txtEmailCliente.Size = new System.Drawing.Size(420, 21);
            this.txtEmailCliente.TabIndex = 5;
            
            // 
            // txtTelefonoCliente
            // 
            this.txtTelefonoCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtTelefonoCliente.Location = new System.Drawing.Point(120, 70);
            this.txtTelefonoCliente.Name = "txtTelefonoCliente";
            this.txtTelefonoCliente.Size = new System.Drawing.Size(200, 21);
            this.txtTelefonoCliente.TabIndex = 4;
            
            // 
            // txtNombreCliente
            // 
            this.txtNombreCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNombreCliente.Location = new System.Drawing.Point(120, 40);
            this.txtNombreCliente.Name = "txtNombreCliente";
            this.txtNombreCliente.Size = new System.Drawing.Size(420, 21);
            this.txtNombreCliente.TabIndex = 3;
            
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label7.Location = new System.Drawing.Point(20, 100);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 20);
            this.label7.TabIndex = 2;
            this.label7.Text = "Email:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label6.Location = new System.Drawing.Point(20, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 20);
            this.label6.TabIndex = 1;
            this.label6.Text = "Teléfono:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label5.Location = new System.Drawing.Point(20, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Nombre:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            // 
            // gbVenta
            // 
            this.gbVenta.Controls.Add(this.txtNotas);
            this.gbVenta.Controls.Add(this.cmbFormaPago);
            this.gbVenta.Controls.Add(this.txtPrecioVenta);
            this.gbVenta.Controls.Add(this.dtpFechaVenta);
            this.gbVenta.Controls.Add(this.label9);
            this.gbVenta.Controls.Add(this.label8);
            this.gbVenta.Controls.Add(this.lblPrecioVenta);
            this.gbVenta.Controls.Add(this.lblFechaVenta);
            this.gbVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.gbVenta.Location = new System.Drawing.Point(12, 340);
            this.gbVenta.Name = "gbVenta";
            this.gbVenta.Size = new System.Drawing.Size(560, 180);
            this.gbVenta.TabIndex = 2;
            this.gbVenta.TabStop = false;
            this.gbVenta.Text = "Datos de la Venta";
            
            // 
            // txtNotas
            // 
            this.txtNotas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNotas.Location = new System.Drawing.Point(120, 110);
            this.txtNotas.Multiline = true;
            this.txtNotas.Name = "txtNotas";
            this.txtNotas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotas.Size = new System.Drawing.Size(420, 60);
            this.txtNotas.TabIndex = 7;
            
            // 
            // cmbFormaPago
            // 
            this.cmbFormaPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFormaPago.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbFormaPago.FormattingEnabled = true;
            this.cmbFormaPago.Items.AddRange(new object[] {
            "Efectivo",
            "Tarjeta de Crédito",
            "Tarjeta de Débito",
            "Transferencia",
            "Qr",
            "Financiado"});
            this.cmbFormaPago.Location = new System.Drawing.Point(380, 70);
            this.cmbFormaPago.Name = "cmbFormaPago";
            this.cmbFormaPago.Size = new System.Drawing.Size(160, 23);
            this.cmbFormaPago.TabIndex = 6;
            
            // 
            // txtPrecioVenta
            // 
            this.txtPrecioVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtPrecioVenta.Location = new System.Drawing.Point(120, 70);
            this.txtPrecioVenta.Name = "txtPrecioVenta";
            this.txtPrecioVenta.Size = new System.Drawing.Size(150, 21);
            this.txtPrecioVenta.TabIndex = 5;
            
            // 
            // dtpFechaVenta
            // 
            this.dtpFechaVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpFechaVenta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaVenta.Location = new System.Drawing.Point(120, 40);
            this.dtpFechaVenta.Name = "dtpFechaVenta";
            this.dtpFechaVenta.Size = new System.Drawing.Size(200, 21);
            this.dtpFechaVenta.TabIndex = 4;
            
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label9.Location = new System.Drawing.Point(20, 110);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(100, 20);
            this.label9.TabIndex = 3;
            this.label9.Text = "Notas:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.TopRight;
            
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label8.Location = new System.Drawing.Point(280, 70);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 20);
            this.label8.TabIndex = 2;
            this.label8.Text = "Forma de Pago:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            // 
            // lblPrecioVenta
            // 
            this.lblPrecioVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPrecioVenta.Location = new System.Drawing.Point(20, 70);
            this.lblPrecioVenta.Name = "lblPrecioVenta";
            this.lblPrecioVenta.Size = new System.Drawing.Size(100, 20);
            this.lblPrecioVenta.TabIndex = 1;
            this.lblPrecioVenta.Text = "Precio de Venta:";
            this.lblPrecioVenta.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            // 
            // lblFechaVenta
            // 
            this.lblFechaVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFechaVenta.Location = new System.Drawing.Point(20, 40);
            this.lblFechaVenta.Name = "lblFechaVenta";
            this.lblFechaVenta.Size = new System.Drawing.Size(100, 20);
            this.lblFechaVenta.TabIndex = 0;
            this.lblFechaVenta.Text = "Fecha:";
            this.lblFechaVenta.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            
            // 
            // btnGuardarVenta
            // 
            this.btnGuardarVenta.BackColor = System.Drawing.Color.LightGreen;
            this.btnGuardarVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardarVenta.Location = new System.Drawing.Point(12, 540);
            this.btnGuardarVenta.Name = "btnGuardarVenta";
            this.btnGuardarVenta.Size = new System.Drawing.Size(150, 40);
            this.btnGuardarVenta.TabIndex = 3;
            this.btnGuardarVenta.Text = "Guardar Venta";
            this.btnGuardarVenta.UseVisualStyleBackColor = false;
            this.btnGuardarVenta.Click += new System.EventHandler(this.btnGuardarVenta_Click);
            
            // 
            // btnCancelar
            // 
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCancelar.Location = new System.Drawing.Point(422, 540);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(150, 40);
            this.btnCancelar.TabIndex = 4;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            
            // 
            // FormRegistroVenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 601);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardarVenta);
            this.Controls.Add(this.gbVenta);
            this.Controls.Add(this.gbCliente);
            this.Controls.Add(this.gbVehiculo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormRegistroVenta";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registro de Venta";
            this.gbVehiculo.ResumeLayout(false);
            this.gbCliente.ResumeLayout(false);
            this.gbCliente.PerformLayout();
            this.gbVenta.ResumeLayout(false);
            this.gbVenta.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}