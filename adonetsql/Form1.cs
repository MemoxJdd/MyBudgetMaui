using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace adonetsql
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
            UyeGoster();
        }

        private void UyeGoster()
        {
            dgwUyeler.DataSource = _uyeDal.GetAll();
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            _uyeDal.Add(new Uye
            {
                KategoriId = Convert.ToInt32(tbxKategoriId.Text),
                DaireId = Convert.ToInt32(tbxDaireId.Text),
                UyeAdSoyad = tbxAdSoyad.Text,
                AidatTurId = Convert.ToInt32(tbxAidatTurId.Text),
                Telefon=tbxTelefon.Text,



            });
            MessageBox.Show("Uye Eklendi");
            UyeGoster();

        }
    }
}
