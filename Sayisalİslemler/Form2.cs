using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sayisalİslemler
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            int sayi1;
            int sayi2;
            double us;
            sayi1=Convert.ToInt32(textBox1.Text);
            sayi2=Convert.ToInt32(textBox2.Text);   

            us = Math.Pow(sayi1, sayi2);
            label3.Text = Convert.ToString(us);
        }

        private void Button2_Click(object sender, EventArgs e)
        {
           
        }
    }
}
