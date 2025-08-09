using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace SiteYonetimEntityFramework
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        UyeDal _uyeDal=new UyeDal();
        private void Form1_Load(object sender, EventArgs e)
        {
            Goster();
        }

        private void Goster()
        {
            dgwuyeEkle.DataSource = _uyeDal.GetAll();
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            _uyeDal.Add(new Uye
            {
DaireId=Convert.ToInt32(tbxdaireId.Text),
KategoriId=Convert.ToInt32(tbxkategoriId.Text),
UyeAdSoyad=tbxadSoyad.Text,
AidatTurId=Convert.ToInt32(tbxaidatTurId.Text),
Telefon=tbxtelefon.Text,
IlkTarih=Convert.ToDateTime(tbxilkTarih.Text),
SonTarih=Convert.ToDateTime(tbxilkTarih.Text)  


            });
            MessageBox.Show("eklendi");
            Goster();
        }
    }
}
