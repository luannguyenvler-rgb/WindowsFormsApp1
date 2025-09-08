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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            string hoTenDayDu = textBox1.Text.Trim();


            if (string.IsNullOrEmpty(hoTenDayDu))
            {
                return;
            }
            string ho = "";
            string ten = "";
            if (hoTenDayDu.LastIndexOf(' ') != -1)
            {
                 ho = hoTenDayDu.Substring(0, hoTenDayDu.IndexOf(' ')).Trim();
                 ten = hoTenDayDu.Substring(hoTenDayDu.LastIndexOf(' ')).Trim();
            }
            else
            {
                ten = hoTenDayDu;
            }
                textBox2.Text = ho;
            textBox3.Text = ten;
        }
    }
}
