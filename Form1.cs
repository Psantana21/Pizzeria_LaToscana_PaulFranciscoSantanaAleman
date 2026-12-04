
using System;
using System.Windows.Forms;

namespace Pizzeria_LaToscana_PaulFranciscoSantanaAleman
{
    public partial class Form1 : Form
    {
        // Precios de las pizzas
        const decimal PERSONAL = 250m;
        const decimal MEDIANA = 450m;
        const decimal FAMILIAR = 700m;

        // Precios de los extras
        const decimal QUESO = 80m;
        const decimal PEPPERONI = 100m;
        const decimal VEGETALES = 60m;

        const decimal DESCUENTO = 0.05m;
        const decimal DOMICILIO = 150m;

        public Form1()
        {
            InitializeComponent();

            rbPersonal.CheckedChanged += Tamano_CheckedChanged;
            rbMediana.CheckedChanged += Tamano_CheckedChanged;
            rbFamiliar.CheckedChanged += Tamano_CheckedChanged;

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

            ReiniciarPedido();
        }

        private void Tamano_CheckedChanged(object sender, EventArgs e)
        {
            grpExtras.Enabled = rbPersonal.Checked ||
                                rbMediana.Checked ||
                                rbFamiliar.Checked;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            pnlResumen.Visible = false;

            // Validar los datos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Complete los datos del cliente.");
                return;
            }

            if (!rbPersonal.Checked &&
                !rbMediana.Checked &&
                !rbFamiliar.Checked)
            {
                MessageBox.Show("Seleccione un tamaño de pizza.");
                return;
            }

            decimal precio = 0m;
            decimal extras = 0m;
            decimal descuento = 0m;
            decimal recargo = 0m;

            // Seleccionar el precio
            if (rbPersonal.Checked)
                precio = PERSONAL;
            else if (rbMediana.Checked)
                precio = MEDIANA;
            else if (rbFamiliar.Checked)
                precio = FAMILIAR;

            // Sumar los extras
            if (chkQueso.Checked)
                extras += QUESO;

            if (chkPepperoni.Checked)
                extras += PEPPERONI;

            if (chkVegetales.Checked)
                extras += VEGETALES;

            decimal cantidad = nudCantidad.Value;
            decimal subtotal = (precio + extras) * cantidad;

            // Calcular descuento o recargo
            if (rbLlevar.Checked)
                descuento = subtotal * DESCUENTO;

            if (rbDomicilio.Checked)
                recargo = DOMICILIO;

            decimal total = subtotal - descuento + recargo;

            // Mostrar los resultados
            lblSubtotal.Text = $"RD$ {subtotal:N2}";
            lblDescuento.Text = $"RD$ {descuento:N2}";
            lblRecargo.Text = $"RD$ {recargo:N2}";
            lblTotal.Text = $"RD$ {total:N2}";

            pnlResumen.Visible = true;
        }

        private void ReiniciarPedido()
        {
            txtNombre.Clear();
            txtTelefono.Clear();

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 1;

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;

            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;

            rbLocal.Checked = true;

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

            txtNombre.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            ReiniciarPedido();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
