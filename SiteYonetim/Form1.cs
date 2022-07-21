using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SiteYonetim
{
    public partial class Form1 : Form
    {
       
        public Form1()
        {
            InitializeComponent();
        }
        UyeDal _uyeDal = new UyeDal();
        private void Form1_Load(object sender, EventArgs e)
        {
           dgwUyeler.DataSource=_uyeDal.GetAll();
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            _uyeDal.Add(new Uye
            {
                UyeAdSoyad=tbxName.Text,
                Telefon=Convert.ToChar(tbxTelefon.Text),
              DaireId=Convert.ToInt32(tbxDaireId),
              //IlkTarih=Convert.ToDateTime(tbxIlkTarih),
              //SonTarih=Convert.ToDateTime(tbxSonTarih)
              
              
            });

        }
    }
}
