using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Aula_1
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int N1, N2, N3, N4, SOMA;

            N1 = int.Parse(textBox1.Text);
            N2 = int.Parse(textBox2.Text);
            N3 = int.Parse(textBox3.Text);
            N4 = int.Parse(textBox4.Text);

            if(N1 > 0)
            {
                N1 = N1 - (N1 * 2);
            };

            if (N2 > 0)
            {
                N2 = N2 - (N2 * 2);
            };

            if (N3 > 0)
            {
                N3 = N3 - (N3 * 2);
            };

            if (N4 > 0)
            {
                N4 = N4 - (N4 * 2);
            };

            SOMA = N1 + N2 + N3 + N4;

            label10.Text = SOMA.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            label10.Text = "RESULTADO";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            formMenu formMenu = new formMenu();
            formMenu.FormClosed += (s, args) => this.Show();
            this.Hide();
            formMenu.Show();
        }
    }
}
