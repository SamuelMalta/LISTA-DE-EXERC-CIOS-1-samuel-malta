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
    public partial class Form8 : Form
    {
        public Form8()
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
            int A1P1, A1P2, A1P3, A2P1, A2P2, A2P3, A3P1, A3P2, A3P3, A4P1, A4P2, A4P3, A5P1, A5P2, A5P3;
            double M1, M2, M3, M4, M5;

            A1P1 = int.Parse(textBox2.Text);
            A1P2 = int.Parse(textBox4.Text);
            A1P3 = int.Parse(textBox5.Text);

            A2P1 = int.Parse(textBox6.Text);
            A2P2 = int.Parse(textBox3.Text);
            A2P3 = int.Parse(textBox1.Text);

            A3P1 = int.Parse(textBox9.Text);
            A3P2 = int.Parse(textBox8.Text);
            A3P3 = int.Parse(textBox7.Text);

            A4P1 = int.Parse(textBox12.Text);
            A4P2 = int.Parse(textBox11.Text);
            A4P3 = int.Parse(textBox10.Text);

            A5P1 = int.Parse(textBox15.Text);
            A5P2 = int.Parse(textBox14.Text);
            A5P3 = int.Parse(textBox13.Text);

            M1 = (A1P1 + A1P2 + A1P3) / 3;
            M2 = (A2P1 + A2P2 + A2P3) / 3;
            M3 = (A3P1 + A3P2 + A3P3) / 3;
            M4 = (A4P1 + A4P2 + A4P3) / 3;
            M5 = (A5P1 + A5P2 + A5P3) / 3;


            label3.Text = M1.ToString("F2");
            label5.Text = M2.ToString("F2");
            label11.Text = M3.ToString("F2");
            label30.Text = M4.ToString("F2");
            label32.Text = M5.ToString("F2");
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
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            textBox13.Clear();
            textBox14.Clear();
            textBox15.Clear();

            label3.Text = "RESULTADO";
            label5.Text = "RESULTADO";
            label11.Text = "RESULTADO";
            label30.Text = "RESULTADO";
            label32.Text = "RESULTADO";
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

        private void label7_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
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
