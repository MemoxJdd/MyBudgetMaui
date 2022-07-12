using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoubleAritmetikOrnek
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
       
        private void Button1_Click(object sender, EventArgs e)
        {
            double sayi1, sayi2, sonuc;
            sayi1=Convert.ToDouble(textBox1.Text);
            sayi2=Convert.ToDouble(textBox2.Text);
            sonuc = sayi1 + sayi2;
            lblSonuc.Text=Convert.ToString(sonuc);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
