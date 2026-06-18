using System;
using System.Windows.Forms;

namespace ServicioLavanderia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CargarServicios();
        }

        private void CargarServicios()
        {
            cmbServicio.Items.Add("Lavado");
            cmbServicio.Items.Add("Secado");
            cmbServicio.Items.Add("Planchado");
            cmbServicio.Items.Add("Lavado y Secado");

            cmbServicio.SelectedIndex = 0;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            string cliente = txtCliente.Text.Trim();
            string tipoServicio = cmbServicio.Text;
            double kilos;
            bool urgente = chckUrgente.Checked;

            if (cliente == "")
            {
                MessageBox.Show("Escribe el nombre del cliente.");
                txtCliente.Focus();
                return;
            }

            if (txtKilos.Text.Trim() == "")
            {
                MessageBox.Show("Escribe la cantidad de kilos.");
                txtKilos.Focus();
                return;
            }

            bool esNumero = double.TryParse(txtKilos.Text, out kilos);

            if (esNumero == false)
            {
                MessageBox.Show("Los kilos deben ser un número.");
                txtKilos.Focus();
                return;
            }

            if (kilos <= 0)
            {
                MessageBox.Show("Los kilos deben ser mayores a cero.");
                txtKilos.Focus();
                return;
            }

            ServicioLavanderia servicio = new ServicioLavanderia(cliente, tipoServicio, kilos, urgente);

            txtResultado.Text = servicio.CrearResumen();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LimpiarCampos()
        {
            txtCliente.Clear();
            txtKilos.Clear();
            txtResultado.Clear();
            chckUrgente.Checked = false;

            if (cmbServicio.Items.Count > 0)
            {
                cmbServicio.SelectedIndex = 0;
            }

            txtCliente.Focus();
        }
    }
}