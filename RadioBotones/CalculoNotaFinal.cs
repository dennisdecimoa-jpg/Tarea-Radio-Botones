using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RadioBotones
{
    public partial class CalculoNotaFinal : Form
    {
        public CalculoNotaFinal()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            if (txtacumulativo.Text =="" || txtestudiante.Text =="" || txtexamen.Text =="")
            {
                MessageBox.Show("Debe rellenar todos los campos", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double acumulativo = Convert.ToDouble(txtacumulativo.Text);
            double examen = Convert.ToDouble(txtexamen.Text);
            double nfinal = acumulativo + examen;
            string tipo = "";
            string aprobado = "";
            



            if (nfinal >= 60)
            {
                aprobado = "Aprobado";
            }

            else if (nfinal < 60)
            {
                aprobado = "Desaprobado";
            }
                    

            


            if (rbtdistancia.Checked)
            {
                tipo = "Distancia";
            }

            else if (rbtpresencial.Checked)
            {
                tipo = "Presencial";
            }

            MessageBox.Show("Nombre del estudiante: " + txtestudiante.Text + "\nJornada: " + tipo +
               "\nNota final:  " + nfinal + "\nResultado: " + aprobado, "Pasaste o no",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
