namespace PizzeriaLaToscana
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.ActiveControl = txtNombre;

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 1;
            rdbPersonal.Checked = false;
            grpExtras.Enabled = false;
            pnlResumen.Visible = false;
        }
        

        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e) // Validar cantidad de pizzas
        {


        }
        private void rdbTamano_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPersonal.Checked || rdbMediana.Checked || rdbFamiliar.Checked)
            {
                grpExtras.Enabled = true;
            }
            else
            {
                grpExtras.Enabled = false;
            }

        }

        private void nudCantidad_ValueChanged(object sender, EventArgs e)
        {
            if (nudCantidad.Value <= 0 || nudCantidad.Value > 20)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero y menor o igual a 20");
            }
        }

        private void grpExtras_Enter(object sender, EventArgs e)
        {

            if (rdbPersonal.Checked == false && rdbMediana.Checked == false && rdbFamiliar.Checked == false)
            {
                Enabled = false;
                MessageBox.Show("Debe seleccionar un tamaño de pizza");
            }
            else
            {
                Enabled = true;
            }
        }

        private void pnlResumen_Paint(object sender, PaintEventArgs e)
        {
            if (btnCalcular == null)
            {
                Visible = false;
                MessageBox.Show("Debe calcular el total antes de ver el resumen");
            }
            else
            {
                Visible = true;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar datos del cliente
            txtNombre.Clear();
            txtTelefono.Clear();

            // Reiniciar cantidad
            nudCantidad.Value = 1;

            // Desmarcar tamaño
            rdbPersonal.Checked = false;
            rdbMediana.Checked = false;
            rdbFamiliar.Checked = false;

            // Desmarcar ingredientes
            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;

            // Desmarcar entrega
            rdbLlevar.Checked = false;
            rdbDomicilio.Checked = false;
            rdbLocal.Checked = false;

            // Deshabilitar ingredientes
            grpExtras.Enabled = false;

            // Ocultar resumen
            pnlResumen.Visible = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Cerrar la aplicación
            DialogResult result = MessageBox.Show("Quieres salir de la aplicación?", "Salir", MessageBoxButtons.YesNoCancel);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validar datos del cliente y tipo de entrega
            if (txtNombre.Text == "" || txtTelefono.Text == "" || (rdbLlevar.Checked == false && rdbDomicilio.Checked == false && rdbLocal.Checked == false))
            {
                MessageBox.Show("Faltan datos: revisa el nombre, el teléfono y el tipo de entrega");
                return;
            }

            // Validar tamaño de pizza
            if (rdbPersonal.Checked == false && rdbMediana.Checked == false && rdbFamiliar.Checked == false)
            {
                MessageBox.Show("Debe seleccionar un tamaño de pizza");
                return;
            }

            // Validar cantidad
            if (nudCantidad.Value <= 0 || nudCantidad.Value > 20)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero y menor o igual a 20");
                return;
            }

            double precioTamano = 0;

            if (rdbPersonal.Checked)
            {
                precioTamano = 250;
            }
            else if (rdbMediana.Checked)
            {
                precioTamano = 450;
            }
            else if (rdbFamiliar.Checked)
            {
                precioTamano = 700;
            }

            double precioExtras = 0;

            if (chkQueso.Checked)
            {
                precioExtras += 80;
            }

            if (chkPepperoni.Checked)
            {
                precioExtras += 100;
            }

            if (chkVegetales.Checked)
            {
                precioExtras += 60;
            }

            double subtotal = (precioTamano + precioExtras) * (double)nudCantidad.Value;

            // Descuento 
            double descuento = 0;
            if (nudCantidad.Value >= 3)
            {
                descuento = subtotal * 0.10;
            }

            // Recargo 
            double recargo = 0;
            if (rdbDomicilio.Checked)
            {
                recargo = 100;
            }

            double total = subtotal - descuento + recargo;

            lblSubtotal.Text = "Subtotal: RD$ " + subtotal.ToString("N2");
            lblDescuento.Text = "Descuento: RD$ " + descuento.ToString("N2");
            lblRecargo.Text = "Recargo: RD$ " + recargo.ToString("N2");
            lblTotal.Text = "TOTAL A PAGAR: RD$ " + total.ToString("N2");

            // Mostrar el resumen
            pnlResumen.Visible = true;
        }

        private void rdbPersonal_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPersonal.Checked || rdbMediana.Checked || rdbFamiliar.Checked)
            {
                grpExtras.Enabled = true;
            }
            else
            {
                grpExtras.Enabled = false;
            }
        }

        private void rdbMediana_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPersonal.Checked || rdbMediana.Checked || rdbFamiliar.Checked)
            {
                grpExtras.Enabled = true;
            }
            else
            {
                grpExtras.Enabled = false;
            }
        }

        private void rdbFamiliar_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPersonal.Checked || rdbMediana.Checked || rdbFamiliar.Checked)
            {
                grpExtras.Enabled = true;
            }
            else
            {
                grpExtras.Enabled = false;
            }
        }
    }
}
