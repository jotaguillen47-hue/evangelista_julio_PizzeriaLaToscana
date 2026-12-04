namespace PizzeriaLaToscana
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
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
            pnlEncabezado = new Panel();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            grpTamano = new GroupBox();
            rdbMediana = new RadioButton();
            rdbFamiliar = new RadioButton();
            rdbPersonal = new RadioButton();
            grpExtras = new GroupBox();
            chkVegetales = new CheckBox();
            chkPepperoni = new CheckBox();
            chkQueso = new CheckBox();
            grpEntrega = new GroupBox();
            rdbDomicilio = new RadioButton();
            rdbLocal = new RadioButton();
            rdbLlevar = new RadioButton();
            pnlResumen = new Panel();
            lblTotal = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblSubtotal = new Label();
            grpCliente = new GroupBox();
            nudCantidad = new NumericUpDown();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            lblTelefono = new Label();
            lblCantidad = new Label();
            lblNombre = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            pnlEncabezado.SuspendLayout();
            grpTamano.SuspendLayout();
            grpExtras.SuspendLayout();
            grpEntrega.SuspendLayout();
            pnlResumen.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.AccessibleName = "";
            pnlEncabezado.BackColor = Color.Brown;
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(5, 6);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(786, 93);
            pnlEncabezado.TabIndex = 0;
            pnlEncabezado.Paint += pnlEncabezado_Paint;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Arial", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = SystemColors.ButtonHighlight;
            lblSubtitulo.Location = new Point(320, 47);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(154, 19);
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "Registro de pedidos";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ButtonHighlight;
            lblTitulo.Location = new Point(234, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(321, 38);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "PIZZERIA LA TOSCANA";
            // 
            // grpTamano
            // 
            grpTamano.Controls.Add(rdbMediana);
            grpTamano.Controls.Add(rdbFamiliar);
            grpTamano.Controls.Add(rdbPersonal);
            grpTamano.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpTamano.ForeColor = Color.Firebrick;
            grpTamano.Location = new Point(12, 280);
            grpTamano.Name = "grpTamano";
            grpTamano.Size = new Size(227, 120);
            grpTamano.TabIndex = 1;
            grpTamano.TabStop = false;
            grpTamano.Text = "Tamano";
            grpTamano.Enter += groupBox1_Enter;
            // 
            // rdbMediana
            // 
            rdbMediana.AutoSize = true;
            rdbMediana.ForeColor = Color.Black;
            rdbMediana.Location = new Point(6, 48);
            rdbMediana.Name = "rdbMediana";
            rdbMediana.Size = new Size(90, 24);
            rdbMediana.TabIndex = 2;
            rdbMediana.TabStop = true;
            rdbMediana.Text = "Mediana";
            rdbMediana.UseVisualStyleBackColor = true;
            rdbMediana.CheckedChanged += rdbMediana_CheckedChanged;
            // 
            // rdbFamiliar
            // 
            rdbFamiliar.AutoSize = true;
            rdbFamiliar.ForeColor = Color.Black;
            rdbFamiliar.Location = new Point(6, 73);
            rdbFamiliar.Name = "rdbFamiliar";
            rdbFamiliar.Size = new Size(84, 24);
            rdbFamiliar.TabIndex = 1;
            rdbFamiliar.TabStop = true;
            rdbFamiliar.Text = "Familiar";
            rdbFamiliar.UseVisualStyleBackColor = true;
            rdbFamiliar.CheckedChanged += rdbFamiliar_CheckedChanged;
            // 
            // rdbPersonal
            // 
            rdbPersonal.AutoSize = true;
            rdbPersonal.ForeColor = Color.Black;
            rdbPersonal.Location = new Point(6, 22);
            rdbPersonal.Name = "rdbPersonal";
            rdbPersonal.Size = new Size(88, 24);
            rdbPersonal.TabIndex = 0;
            rdbPersonal.TabStop = true;
            rdbPersonal.Text = "Personal";
            rdbPersonal.UseVisualStyleBackColor = true;
            rdbPersonal.CheckedChanged += rdbPersonal_CheckedChanged;
            // 
            // grpExtras
            // 
            grpExtras.Controls.Add(chkVegetales);
            grpExtras.Controls.Add(chkPepperoni);
            grpExtras.Controls.Add(chkQueso);
            grpExtras.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpExtras.ForeColor = Color.Firebrick;
            grpExtras.Location = new Point(289, 280);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(227, 120);
            grpExtras.TabIndex = 3;
            grpExtras.TabStop = false;
            grpExtras.Text = "Extras";
            grpExtras.Enter += grpExtras_Enter;
            // 
            // chkVegetales
            // 
            chkVegetales.AutoSize = true;
            chkVegetales.ForeColor = Color.Black;
            chkVegetales.Location = new Point(0, 74);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Size = new Size(96, 24);
            chkVegetales.TabIndex = 2;
            chkVegetales.Text = "Vegetales";
            chkVegetales.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            chkPepperoni.AutoSize = true;
            chkPepperoni.ForeColor = Color.Black;
            chkPepperoni.Location = new Point(0, 48);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(101, 24);
            chkPepperoni.TabIndex = 1;
            chkPepperoni.Text = "Pepperoni";
            chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // chkQueso
            // 
            chkQueso.AutoSize = true;
            chkQueso.ForeColor = Color.Black;
            chkQueso.Location = new Point(0, 23);
            chkQueso.Name = "chkQueso";
            chkQueso.Size = new Size(113, 24);
            chkQueso.TabIndex = 0;
            chkQueso.Text = "Queso extra";
            chkQueso.UseVisualStyleBackColor = true;
            // 
            // grpEntrega
            // 
            grpEntrega.Controls.Add(rdbDomicilio);
            grpEntrega.Controls.Add(rdbLocal);
            grpEntrega.Controls.Add(rdbLlevar);
            grpEntrega.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpEntrega.ForeColor = Color.Firebrick;
            grpEntrega.Location = new Point(564, 280);
            grpEntrega.Name = "grpEntrega";
            grpEntrega.Size = new Size(227, 120);
            grpEntrega.TabIndex = 3;
            grpEntrega.TabStop = false;
            grpEntrega.Text = "Entrega";
            // 
            // rdbDomicilio
            // 
            rdbDomicilio.AutoSize = true;
            rdbDomicilio.ForeColor = Color.Black;
            rdbDomicilio.Location = new Point(6, 48);
            rdbDomicilio.Name = "rdbDomicilio";
            rdbDomicilio.Size = new Size(107, 24);
            rdbDomicilio.TabIndex = 2;
            rdbDomicilio.TabStop = true;
            rdbDomicilio.Text = "A domicilio";
            rdbDomicilio.UseVisualStyleBackColor = true;
            // 
            // rdbLocal
            // 
            rdbLocal.AutoSize = true;
            rdbLocal.ForeColor = Color.Black;
            rdbLocal.Location = new Point(6, 73);
            rdbLocal.Name = "rdbLocal";
            rdbLocal.Size = new Size(99, 24);
            rdbLocal.TabIndex = 1;
            rdbLocal.TabStop = true;
            rdbLocal.Text = "En el local";
            rdbLocal.UseVisualStyleBackColor = true;
            // 
            // rdbLlevar
            // 
            rdbLlevar.AutoSize = true;
            rdbLlevar.ForeColor = Color.Black;
            rdbLlevar.Location = new Point(6, 22);
            rdbLlevar.Name = "rdbLlevar";
            rdbLlevar.Size = new Size(103, 24);
            rdbLlevar.TabIndex = 0;
            rdbLlevar.TabStop = true;
            rdbLlevar.Text = "Para llevar";
            rdbLlevar.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.MistyRose;
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Location = new Point(12, 419);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(783, 123);
            pnlResumen.TabIndex = 4;
            pnlResumen.Paint += pnlResumen_Paint;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.Maroon;
            lblTotal.Location = new Point(17, 84);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(320, 41);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "TOTAL A PAGAR: RD$";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecargo.Location = new Point(25, 64);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(69, 20);
            lblRecargo.TabIndex = 2;
            lblRecargo.Text = "Recargo:";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescuento.Location = new Point(25, 39);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(85, 20);
            lblDescuento.TabIndex = 1;
            lblDescuento.Text = "Descuento:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtotal.Location = new Point(25, 12);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(70, 20);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "Subtotal:";
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudCantidad);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(lblCantidad);
            grpCliente.Controls.Add(lblNombre);
            grpCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCliente.ForeColor = Color.Firebrick;
            grpCliente.Location = new Point(15, 116);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(776, 144);
            grpCliente.TabIndex = 5;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del Cliente";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(471, 107);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(117, 27);
            nudCantidad.TabIndex = 5;
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(95, 87);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(234, 27);
            txtTelefono.TabIndex = 4;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(162, 36);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(234, 27);
            txtNombre.TabIndex = 3;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTelefono.ForeColor = Color.Black;
            lblTelefono.Location = new Point(15, 87);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(72, 20);
            lblTelefono.TabIndex = 2;
            lblTelefono.Text = "Telefono:";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidad.ForeColor = Color.Black;
            lblCantidad.Location = new Point(390, 93);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(74, 20);
            lblCantidad.TabIndex = 1;
            lblCantidad.Text = "Cantidad:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.ForeColor = Color.Black;
            lblNombre.Location = new Point(15, 38);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(138, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre completo:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.MistyRose;
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(12, 560);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(783, 71);
            pnlBotones.TabIndex = 6;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(567, 12);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(196, 48);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(290, 12);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(196, 48);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalcular.Location = new Point(18, 12);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(196, 48);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1212, 738);
            Controls.Add(pnlBotones);
            Controls.Add(grpCliente);
            Controls.Add(pnlResumen);
            Controls.Add(grpEntrega);
            Controls.Add(grpExtras);
            Controls.Add(grpTamano);
            Controls.Add(pnlEncabezado);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            Name = "Form1";
            Text = "La Toscana - Pedidos";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpTamano.ResumeLayout(false);
            grpTamano.PerformLayout();
            grpExtras.ResumeLayout(false);
            grpExtras.PerformLayout();
            grpEntrega.ResumeLayout(false);
            grpEntrega.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblSubtitulo;
        private Label lblTitulo;
        private GroupBox grpTamano;
        private RadioButton rdbMediana;
        private RadioButton rdbFamiliar;
        private RadioButton rdbPersonal;
        private GroupBox grpExtras;
        private GroupBox grpEntrega;
        private RadioButton rdbDomicilio;
        private RadioButton rdbLocal;
        private RadioButton rdbLlevar;
        private Panel pnlResumen;
        private Label lblSubtotal;
        private Label lblTotal;
        private Label lblRecargo;
        private Label lblDescuento;
        private GroupBox grpCliente;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private Label lblTelefono;
        private Label lblCantidad;
        private Label lblNombre;
        private NumericUpDown nudCantidad;
        private Panel pnlBotones;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnCalcular;
        private CheckBox chkVegetales;
        private CheckBox chkPepperoni;
        private CheckBox chkQueso;
    }
}
