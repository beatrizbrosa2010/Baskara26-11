using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraB
{
    public partial class Form1 : Form
    {
        private object campoSelecionado;

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {
            txtA.Text = txtB.Text = txtC.Text = txtDelta.Text = txtX.Text = txtX3.Text = "";
            txtA.BackColor = txtB.BackColor = txtC.BackColor = SystemColors.Window;
            campoSelecionado = null;
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            string historico;
            MessageBox.Show(string.IsNullOrEmpty(historico) ? "Nenhum cálculo realizado." : historico);
           // MessageBox.Show(historico == "" ? "Nenhum cálculo relizado." : historico);
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
                if (txtA.Text == "" || textBox3.Text == "" || txtC.Text == "")
                {
                    MessageBox.Show("Preencha os valores de A, B e C.");
                    return;
                }

                double a = double.Parse(txtA.Text);
                double b = double.Parse(textBox3.Text);
                double c = double.Parse(txtC.Text);

                double delta = b * b - 4 * a * c;
                txtDelta.Text = delta.ToString();

                if (delta < 0)
                {
                    txtX.Text = "Não existe";
                    txtX3.Text = "Não existe";
                }
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                    txtX.Text = x1.ToString();
                    txtX3.Text = x2.ToString();

                string historico = $"A={a}, B={b}, C={c} | Δ={delta} | x'={x1} | x''={x2}\r\n";
                }
            }

        private void btn1_Click(object sender, EventArgs e)
        {

        }

        private object GetCampoSelecionado()
        {
            return campoSelecionado;
        }

        private void SelecionarCampo(TextBox campo, object campoSelecionado)
        {
            txtA.BackColor = SystemColors.Window;
            txtB.BackColor = SystemColors.Window;
            txtC.BackColor = SystemColors.Window;

            campoSelecionado = campo;
            campoSelecionado.BackColor = Color.Yellow;
        }

    }
}