using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;

namespace WindowsFormsArdunio4LedYakma
{
    public partial class Form1 : Form
    {
        String[] portListesi;
        bool baglanti_durumu = false;
        public Form1()
        {
            InitializeComponent();
        }
        void portlistele()
        {
            comboBox1.Items.Clear();
            portListesi = SerialPort.GetPortNames();
            foreach (String portadi in portListesi)
            {
                comboBox1.Items.Add(portadi);
                if (portListesi[0] != null) { 
                comboBox1.SelectedItem=portListesi[0];
                }

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            groupBox2.Enabled = false;
            portlistele();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (baglanti_durumu == false)
            {
                serialPort1.PortName = comboBox1.GetItemText(comboBox1.SelectedItem);
                serialPort1.BaudRate=9600;
                serialPort1.Open();
                comboBox1.Enabled = false;
                button2.Enabled = false;
                baglanti_durumu=true;
                button1.Text = "Bağlantı Kes";
                groupBox2.Enabled=true;
            }
            else
            {
                serialPort1.Close();
                baglanti_durumu=false;
                button1.Text = "Bağlan";
                comboBox1.Enabled = true;
                button2.Enabled=true;
                groupBox2.Enabled = false;

            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            portlistele();
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            serialPort1.Write("0");
            checkBox1.Checked=false;
            checkBox2.Checked=false;
            checkBox3.Checked=false;
            checkBox4.Checked=false;

        }

        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
                serialPort1.Write("1");
            else
                serialPort1.Write("2");
        }

        private void CheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
                serialPort1.Write("3");
            else
                serialPort1.Write("4");
        }

        private void CheckBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
                serialPort1.Write("5");
            else
                serialPort1.Write("6");
        }

        private void CheckBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
                serialPort1.Write("7");
            else
                serialPort1.Write("8");
        }
    }
}
