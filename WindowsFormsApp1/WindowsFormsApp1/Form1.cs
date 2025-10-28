using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                int a = int.Parse(textBox1.Text);
                int b = int.Parse(textBox2.Text);
                int res = a + b;
                label.Text = "resultat: " + res.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("molq vuvedete validni chisla", "greshka");
            }
            catch (Exception ex)
            {
                MessageBox.Show("vuznikna grshka\n" + ex.Message, "greska");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {

                int a = int.Parse(textBox1.Text);
                int b = int.Parse(textBox2.Text);
                int res = a - b;
                label.Text = "resultat: " + res.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("molq vuvedete validni chisla", "greshka");
            }
            catch (Exception ex)
            {
                MessageBox.Show("vuznikna grshka\n" + ex.Message, "greska");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {

            int a = int.Parse(textBox1.Text);
            int b = int.Parse(textBox2.Text);
            int res = a * b;
            label.Text = "resultat: " + res.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("molq vuvedete validni chisla", "greshka");
            }
            catch (Exception ex)
            {
                MessageBox.Show("vuznikna grshka\n" + ex.Message, "greska");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {

                int a = int.Parse(textBox1.Text);
                int b = int.Parse(textBox2.Text);
                if (a == 0 || b == 0)
                {
                    label.Text = "na nula ne se deli";
                }
                else
                {
                    int res = a / b;
                    label.Text = "resultat: " + res.ToString();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("molq vuvedete validni chisla", "greshka");
            }
            catch (Exception ex)
            {
                MessageBox.Show("vuznikna grshka\n" + ex.Message, "greska");
            }

        }
    }
}
