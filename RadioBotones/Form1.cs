namespace RadioBotones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void rdb20descuento_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            if (txtnombre.Text == "" || txtmonto.Text == "")
            {
                MessageBox.Show("Complete todos los campos para continuar", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double monto = double.Parse(txtmonto.Text);
            double pagar = 0;
            string tipo = "";
            double total = 0;

            if (rdb10descuento.Checked)
            {
                tipo = "Descuento de 10%";
                pagar = monto * 0.10;
                total = monto - pagar;
            }

            else if (rdb20descuento.Checked)
            {
                tipo = "Descuento de 20%";
                pagar = monto * 0.20;
                total = monto - pagar;
            }

            else if (rdbsindescuento.Checked)
            {
                tipo = "Sin descuento";
                pagar = monto;
                total = pagar;
            }
                

            

            else
            {
                MessageBox.Show("Seleccione el descuento", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
            MessageBox.Show("El cliente: " + txtnombre.Text + "\nEs del tipo: " + tipo +
                "\nCon un monto original de pagar de: " + txtmonto.Text 
                 + "\nCon un total a pagar de: " + total + " Lempiras", "Total a pagar",
                 MessageBoxButtons.OK, MessageBoxIcon.Information);
            
                

            

        }

        private void rdbsindescuento_CheckedChanged(object sender, EventArgs e)
        {
            
        }
    }
}
