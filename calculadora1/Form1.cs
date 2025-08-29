using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //Variables
        String operador = "";
        double num1 = 0;
        double num2 = 0;
        double memoria = 0;

        private void btClear_Click(object sender, EventArgs e)
        {
            tbPantalla.Text = "0";
            operador = "";
            num1 = 0;
            num2 = 0;
        }

        private void btBorrar_Click(object sender, EventArgs e)
        {
            if (tbPantalla.TextLength == 1) tbPantalla.Text = "0";
            else tbPantalla.Text = tbPantalla.Text.Substring(0, tbPantalla.Text.Length - 1);
        }

        private void bt1_Click(object sender, EventArgs e)
        {
            if (tbPantalla.Text == "0") tbPantalla.Text = "";
            tbPantalla.Text = tbPantalla.Text + "1";
        }

        private void bt2_Click(object sender, EventArgs e)
        {
            if (tbPantalla.Text == "0") tbPantalla.Text = "";
            tbPantalla.Text = tbPantalla.Text + "2";
        }

        private void bt3_Click(object sender, EventArgs e)
        {
            if (tbPantalla.Text == "0") tbPantalla.Text = "";
            tbPantalla.Text = tbPantalla.Text + "3";
        }

        private void bt4_Click(object sender, EventArgs e)
        {
            if (tbPantalla.Text == "0") tbPantalla.Text = "";
            tbPantalla.Text = tbPantalla.Text + "4";
        }

        private void bt5_Click(object sender, EventArgs e)
        {
            if (tbPantalla.Text == "0") tbPantalla.Text = "";
            tbPantalla.Text = tbPantalla.Text + "5";
        }

        private void bt6_Click(object sender, EventArgs e)
        {
            if (tbPantalla.Text == "0") tbPantalla.Text = "";
            tbPantalla.Text = tbPantalla.Text + "6";
        }

        private void bt7_Click(object sender, EventArgs e)
        {
            if (tbPantalla.Text == "0") tbPantalla.Text = "";
            tbPantalla.Text = tbPantalla.Text + "7";
        }

        private void bt8_Click(object sender, EventArgs e)
        {
            if (tbPantalla.Text == "0") tbPantalla.Text = "";
            tbPantalla.Text = tbPantalla.Text + "8";
        }

        private void bt9_Click(object sender, EventArgs e)
        {
            if (tbPantalla.Text == "0") tbPantalla.Text = "";
            tbPantalla.Text = tbPantalla.Text + "9";
        }

        private void bt0_Click(object sender, EventArgs e)
        {
            tbPantalla.Text = tbPantalla.Text + "0";
        }

        private void btPunto_Click(object sender, EventArgs e)
        {
            tbPantalla.Text = tbPantalla.Text + ".";
        }

        private void btSuma_Click(object sender, EventArgs e)
        {
            operador = "+";
            num1 = Convert.ToDouble(tbPantalla.Text);
            tbPantalla.Text = "0";
        }

        private void btResta_Click(object sender, EventArgs e)
        {
            operador = "-";
            num1 = Convert.ToDouble(tbPantalla.Text);
            tbPantalla.Text = "0";
        }

        private void btMultiplicar_Click(object sender, EventArgs e)
        {
            operador = "*";
            num1 = Convert.ToDouble(tbPantalla.Text);
            tbPantalla.Text = "0";
        }

        private void btDividir_Click(object sender, EventArgs e)
        {
            operador = "/";
            num1 = Convert.ToDouble(tbPantalla.Text);
            tbPantalla.Text = "0";
        }

        private void btIgual_Click(object sender, EventArgs e)
        {
            num2 = Convert.ToDouble(tbPantalla.Text);
            double resultOperation = 0;
            switch (operador)
            {
                case "+":
                    resultOperation = num1 + num2;
                    break;
                case "-":
                    resultOperation = num1 - num2;
                    break;
                case "*":
                    resultOperation = num1 * num2;
                    break;
                case "/":
                    if (num2 != 0) 
                    {
                        resultOperation = num1 / num2;
                    }
                    else
                    {
                        MessageBox.Show("No se puede dividir por cero.");
                        return;
                    }
                    break;
                case "^":
                    resultOperation = Math.Pow(num1, num2);
                    break;
                default:
                    MessageBox.Show("Operación no válida.");
                    return;
            }
            tbPantalla.Text = resultOperation.ToString();
                      
        }

        private void btRaiz_Click(object sender, EventArgs e)
        {
            double numero = Convert.ToDouble(tbPantalla.Text);
            if (numero < 0)
            {
                MessageBox.Show("No se puede calcular la raíz de un número negativo.");
                return;
            }
            tbPantalla.Text = Math.Sqrt(numero).ToString();
        }

        private void btPotencia_Click(object sender, EventArgs e)
        {
            operador = "^";
            num1 = Convert.ToDouble(tbPantalla.Text);
            tbPantalla.Text = "0";
        }

        private void btNegPosi_Click(object sender, EventArgs e)
        {
            if (tbPantalla.Text != "0" && tbPantalla.Text.Length > 0)
            {
                if (tbPantalla.Text.StartsWith("-"))
                {
                    tbPantalla.Text = tbPantalla.Text.Substring(1);
                }
                else
                {
                    tbPantalla.Text = "-" + tbPantalla.Text;
                }
            }
        }

        private void btMmas_Click(object sender, EventArgs e)
        {
            try
            {
                double valorActual = Convert.ToDouble(tbPantalla.Text);
                memoria += valorActual; 
                MessageBox.Show($"Memoria actual: {memoria}");
            }
            catch
            {
                MessageBox.Show("Valor inválido en pantalla.");
            }
        }

        private void btMR_Click(object sender, EventArgs e)
        {
            tbPantalla.Text = memoria.ToString();
        }

        private void btMC_Click(object sender, EventArgs e)
        {
            memoria = 0;
            MessageBox.Show("Memoria borrada.");
        }

        private void btMmenos_Click(object sender, EventArgs e)
        {
            try
            {
                double valorActual = Convert.ToDouble(tbPantalla.Text);
                memoria -= valorActual; 
                MessageBox.Show($"Memoria actual: {memoria}");
            }
            catch
            {
                MessageBox.Show("Valor inválido en pantalla.");
            }
        }

        private void btPi_Click(object sender, EventArgs e)
        {
            try
            {
                double valorActual = Convert.ToDouble(new DataTable().Compute(tbPantalla.Text, ""));
                                
                double resultado = valorActual * Math.PI;
                tbPantalla.Text = resultado.ToString();
            }
            catch
            {
                MessageBox.Show("Expresión inválida para multiplicar por π.");
            }
        }

        private void btLog_Click(object sender, EventArgs e)
        {
            try
            {
                double valorActual = Convert.ToDouble(new DataTable().Compute(tbPantalla.Text, ""));

                if (valorActual <= 0)
                {
                    MessageBox.Show("No se puede calcular el logaritmo de cero o un número negativo.");
                    return;
                }

                double resultado = Math.Log10(valorActual);
                tbPantalla.Text = resultado.ToString();
            }
            catch
            {
                MessageBox.Show("Expresión inválida.");
            }
        }

        private void btSin_Click(object sender, EventArgs e)
        {
            try
            {
                double valorActual = Convert.ToDouble(new DataTable().Compute(tbPantalla.Text, ""));

                double radianes = valorActual * Math.PI / 180;

                double resultado = Math.Sin(radianes);

                tbPantalla.Text = resultado.ToString();
            }
            catch
            {
                MessageBox.Show("Expresión inválida.");
            }
        }

        private void btCos_Click(object sender, EventArgs e)
        {
            try
            {
                double valorActual = Convert.ToDouble(new DataTable().Compute(tbPantalla.Text, ""));

                double radianes = valorActual * Math.PI / 180;

                double resultado = Math.Cos(radianes);

                tbPantalla.Text = resultado.ToString();
            }
            catch
            {
                MessageBox.Show("Expresión inválida.");
            }
        }

        private void btTan_Click(object sender, EventArgs e)
        {
            try
            {
                double valorActual = Convert.ToDouble(new DataTable().Compute(tbPantalla.Text, ""));

                double radianes = valorActual * Math.PI / 180;

                double resultado = Math.Tan(radianes);

                tbPantalla.Text = resultado.ToString();
            }
            catch
            {
                MessageBox.Show("Expresión inválida.");
            }
        }
    }
}
