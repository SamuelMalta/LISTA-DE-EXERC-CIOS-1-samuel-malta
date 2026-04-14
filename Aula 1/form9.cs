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
    public partial class Form9 : Form
    {
        public Form9()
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
            double N, x1, x2, x3, x4, x5, x6, x7, x8, x9, x10;

            N = Convert.ToDouble(textBox3.Text);

            x1 = N * 1;
            x2 = N * 2;
            x3 = N * 3;
            x4 = N * 4;
            x5 = N * 5;
            x6 = N * 6;
            x7 = N * 7;
            x8 = N * 8;
            x9 = N * 9;
            x10 = N * 10;



            label8.Text = N + " * 1 = " + x1.ToString();
            label3.Text = N + " * 2 = " + x2.ToString();
            label5.Text = N + " * 3 = " + x3.ToString();
            label11.Text = N + " * 4 = " + x4.ToString();
            label13.Text = N + " * 5 = " + x5.ToString();
            label19.Text = N + " * 6 = " + x6.ToString();
            label23.Text = N + " * 7 = " + x7.ToString();
            label21.Text = N + " * 8 = " + x8.ToString();
            label15.Text = N + " * 9 = " + x9.ToString();
            label17.Text = N + " * 10 = " + x10.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox3.Clear();
            label8.Text = "";
            label3.Text = "";
            label5.Text = "";
            label11.Text = "";
            label13.Text = "";
            label19.Text = "";
            label23.Text = "";
            label21.Text = "";
            label15.Text = "";
            label17.Text ="";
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
            label3.Text = "";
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

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click_1(object sender, EventArgs e)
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
