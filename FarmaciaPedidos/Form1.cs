namespace FarmaciaPedidos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbTipo.Items.Add("Analgésico");
            cmbTipo.Items.Add("Analéptico");
            cmbTipo.Items.Add("Anestésico");
            cmbTipo.Items.Add("Antiácido");
            cmbTipo.Items.Add("Antidepresivo");
            cmbTipo.Items.Add("Antibióticos");

        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMedicamento.Text))
            {
                MessageBox.Show("Ingrese el nombre del medicamento");
                return;
            }

            if (cmbTipo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el tipo de medicamento");
                return;
            }

            int cantidad;

            if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida");
                return;
            }

            if (!rbCofarma.Checked &&
                !rbEmpsephar.Checked &&
                !rbCemefar.Checked)
            {
                MessageBox.Show("Seleccione un distribuidor");
                return;
            }

            if (!chkPrincipal.Checked &&
                !chkSecundaria.Checked)
            {
                MessageBox.Show("Seleccione una sucursal");
                return;
            }

            string distribuidor = "";

            if (rbCofarma.Checked)
            {
                distribuidor = "Cofarma";
            }
            else if (rbEmpsephar.Checked)
            {
                distribuidor = "Empsephar";
            }
            else if (rbCemefar.Checked)
            {
                distribuidor = "Cemefar";
            }

            FormResumen resumen = new FormResumen(
                distribuidor,
                txtMedicamento.Text,
                cmbTipo.SelectedItem.ToString(),
                cantidad,
                chkPrincipal.Checked,
                chkSecundaria.Checked
            );

            resumen.ShowDialog();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtMedicamento.Clear();
            txtCantidad.Clear();

            cmbTipo.SelectedIndex = -1;

            rbCofarma.Checked = false;
            rbEmpsephar.Checked = false;
            rbCemefar.Checked = false;

            chkPrincipal.Checked = false;
            chkSecundaria.Checked = false;
        }
    }
}