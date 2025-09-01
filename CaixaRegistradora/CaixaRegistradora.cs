using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CaixaRegistradora
{
    public partial class Form1 : Form
    {

        string preco = "";
        double VCaixa;
        double subtotal;
        double pago;

        public Form1()
        {
            InitializeComponent();
   
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void label1_Click(object sender, EventArgs e)
        {
            //Label "Valor em caixa"
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label2_Click(object sender, EventArgs e)
        {
            //Label "Produto"
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            //TextBox do "Produto"
        }

        private void label3_Click(object sender, EventArgs e)
        {
            //Label "Entrada de preço"
        }
        private void label4_Click(object sender, EventArgs e)
        {
            //Label "Preço digitado pelo teclado virtual"
        }


        private void label5_Click(object sender, EventArgs e)
        {
            //Label "Toretto Drag Race"
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //botão "1"
            float valor;
            if (preco != "")

            {
                valor = float.Parse(preco);
                valor *= 100;
                preco = valor.ToString();
            }
            preco = preco + "1";
            valor = float.Parse(preco);
            valor /= 100;
            preco = valor.ToString();
            label4.Text = preco;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //botão "2"
            float valor;
            if (preco != "")

            {
                valor = float.Parse(preco);
                valor *= 100;
                preco = valor.ToString();
            }
            preco = preco + "2";
            valor = float.Parse(preco);
            valor /= 100;
            preco = valor.ToString();
            label4.Text = preco;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //botão "3"
            float valor;
            if (preco != "")

            {
                valor = float.Parse(preco);
                valor *= 100;
                preco = valor.ToString();
            }
            preco = preco + "3";
            valor = float.Parse(preco);
            valor /= 100;
            preco = valor.ToString();
            label4.Text = preco;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //botão "4"
            float valor;
            if (preco != "")

            {
                valor = float.Parse(preco);
                valor *= 100;
                preco = valor.ToString();
            }
            preco = preco + "4";
            valor = float.Parse(preco);
            valor /= 100;
            preco = valor.ToString();
            label4.Text = preco;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            //botão "5"
            float valor;
            if (preco != "")
           
            {
                valor = float.Parse(preco);
                valor *= 100;
                preco = valor.ToString();
            }
            preco = preco + "5";
            valor = float.Parse(preco);
            valor /= 100;
            preco = valor.ToString();
            label4.Text = preco;

        }

        private void button6_Click(object sender, EventArgs e)
        {
            //botão "6"
            float valor;
            if (preco != "")

            {
                valor = float.Parse(preco);
                valor *= 100;
                preco = valor.ToString();
            }
            preco = preco + "6";
            valor = float.Parse(preco);
            valor /= 100;
            preco = valor.ToString();
            label4.Text = preco;

        }

        private void button7_Click(object sender, EventArgs e)
        {
            //botão "7"
            float valor;
            if (preco != "")

            {
                valor = float.Parse(preco);
                valor *= 100;
                preco = valor.ToString();
            }
            preco = preco + "7";
            valor = float.Parse(preco);
            valor /= 100;
            preco = valor.ToString();
            label4.Text = preco;

        }

        private void button8_Click(object sender, EventArgs e)
        {
            //botão "8"
            float valor;
            if (preco != "")

            {
                valor = float.Parse(preco);
                valor *= 100;
                preco = valor.ToString();
            }
            preco = preco + "8";
            valor = float.Parse(preco);
            valor /= 100;
            preco = valor.ToString();
            label4.Text = preco;

        }

        private void button9_Click(object sender, EventArgs e)
        {
            //botão "9"
            float valor;
            if (preco != "")

            {
                valor = float.Parse(preco);
                valor *= 100;
                preco = valor.ToString();
            }
            preco = preco + "9";
            valor = float.Parse(preco);
            valor /= 100;
            preco = valor.ToString();
            label4.Text = preco;

        }
        private void button10_Click(object sender, EventArgs e)
        {
            //botão "-"
            float valor;
            if (preco != ""){
                
                valor = float.Parse(preco);
                valor *= 10;
                double Nvalor = Math.Truncate(valor);
                Nvalor /= 100;
                preco = Nvalor.ToString();
                if (preco == "0"){
                    preco = "";
                    label4.Text = "0,00";
                }else{
                    label4.Text = preco;
                }

            }

        }

        private void button11_Click(object sender, EventArgs e)
        {
            //botão "0"
            float valor;
            if (preco != "")

            {
                valor = float.Parse(preco);
                valor *= 100;
                preco = valor.ToString();
                preco = preco + "0";
                valor = float.Parse(preco);
                valor /= 100;
                preco = valor.ToString("0.00");
                label4.Text = preco;
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            //botão "C"
            preco = "";
            label4.Text = "0,00";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            //botão "Adicionar Produto"

            string produto = textBox2.Text.Trim();
            string saida = String.Format("- {0,-15} R${1}",produto, preco);
            
            if (textBox3.Text == ""){
                DateTime data = DateTime.Now;
                textBox3.Text = "=======================================================";
                textBox3.Text += Environment.NewLine + "LOJA DO DORING" + Environment.NewLine;
                textBox3.Text += Environment.NewLine + "Data: " + data.ToString("dd/MM/yyyy");
                textBox3.Text += Environment.NewLine + "Hora: " + data.ToString("HH:mm:ss");
                textBox3.Text += Environment.NewLine + "=======================================================" + Environment.NewLine;
                textBox3.Text += Environment.NewLine + "PRODUTOS:" + Environment.NewLine + Environment.NewLine;
            }

            textBox3.Text += saida + Environment.NewLine;

            subtotal += double.Parse(preco);
            
            preco = "";
            label4.Text = "0,00";
            textBox2.Text = "";

        }

        private void button14_Click(object sender, EventArgs e)
        {
            //botão "Finalizar Compra"
            textBox3.Text += Environment.NewLine;
            textBox3.Text += Environment.NewLine + "=======================================================";
            textBox3.Text += Environment.NewLine + String.Format("SUBTOTAL: {0,7:C2}", subtotal);
            label5.Visible = true;
            textBox4.Visible = true;
            button17.Visible = true;
            

        }

        private void button15_Click(object sender, EventArgs e)
        {
            //botão "Limpar/Nova Venda"
            if (pago < subtotal)
            {
                MessageBox.Show("O VALOR AINDA NÃO FOI PAGO");
            }
            else
            {
                VCaixa += subtotal;
                textBox1.Text = VCaixa.ToString();
                label5.Visible = false;
                textBox4.Visible = false;
                button17.Visible = false;
                pago = 0;
                subtotal = 0;
                textBox3.Text = "";
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            //Área de saída
        }

        private void button16_Click(object sender, EventArgs e)
        {
            //Botão "OK"

            VCaixa = double.Parse(textBox1.Text);
            textBox1.ReadOnly = true;
            button16.Visible = false;


        }

        private void label5_Click_1(object sender, EventArgs e)
        {
            //Label "Valor pago"


        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            //TextBox do "Valor pago"

        }

        private void button17_Click(object sender, EventArgs e)
        {

            pago += double.Parse(textBox4.Text);
            textBox3.Text += Environment.NewLine + String.Format("VALOR PAGO: {0,5:C2}", pago);
            if (pago < subtotal){

                MessageBox.Show("O VALOR PAGO FOI INSUFICIENTE, PEÇA AO CLIENTE PARA PAGAR O QUE FALTA");
                textBox4.Text = "";
                textBox3.Text += Environment.NewLine + String.Format("RESTANTE: {0,7:C2}", subtotal - pago);


            } else {

                textBox3.Text += Environment.NewLine + String.Format("TROCO: {0,10:C2}", pago - subtotal);
                textBox3.Text += Environment.NewLine + "VENDA FINALIZADA, TENHA UM ÓTIMO DIA!";

            }

        }
    }
}
