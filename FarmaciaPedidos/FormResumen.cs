namespace FarmaciaPedidos
{
    public partial class FormResumen : Form
    {
        public FormResumen(string distribuidor,
                           string medicamento,
                           string tipo,
                           int cantidad,
                           bool principal,
                           bool secundaria)
        {
            InitializeComponent();

            this.Text = "Pedido al distribuidor " + distribuidor;

            lblPedido.Text = cantidad + " unidades del " +
                             tipo + " " + medicamento;

            string direccion = "";

            if (principal)
            {
                direccion += "Calle de la Rosa n.28";
            }

            if (secundaria)
            {
                if (direccion != "")
                {
                    direccion += " y ";
                }

                direccion += "Calle Alcazabilla n.3";
            }

            lblDireccion.Text =
                "Para la farmacia situada en " + direccion;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Pedido enviado");
        }
    }
}