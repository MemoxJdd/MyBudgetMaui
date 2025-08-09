using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EntityOrnekdbo
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        DbSinavOgrenciEntities db =new DbSinavOgrenciEntities();
        private void Button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                var degerler = db.TBLNOTLAR.Where(x => x.SINAV1 < 50);
                dgw2.DataSource=degerler.ToList();
            }
            if (radioButton2.Checked == true)
            {
                var degerler = db.TBLOGRENCI.Where(x => x.AD=="Ali");
                dgw2.DataSource = degerler.ToList();
            }
            if (radioButton3.Checked == true)
            {
                var degerler = db.TBLOGRENCI.Where(x => x.AD == tbxAdSoyad.Text ||  x.SOYAD == tbxAdSoyad.Text);
                dgw2.DataSource = degerler.ToList();
            }
            if (radioButton4.Checked == true)
            {
                var degerler = db.TBLOGRENCI.Select(x => new {soyadı=x.SOYAD });
                dgw2.DataSource = degerler.ToList();
            }
           
            if (radioButton5.Checked == true)
            {
                var degerler = db.TBLOGRENCI.Select(x => new {
                    Ad = x.AD.ToUpper(),
                    Soyad = x.SOYAD.ToLower()
                });
                dgw2.DataSource = degerler.ToList();
            }
            if (radioButton6.Checked == true)
            {
                var degerler = db.TBLNOTLAR.Select(x => new
                {
                 ÖğgreniAd = x.OGR,
                 ortalaması=x.ORTALAMA,
                    dersi = x.DERS,
                 durumu =x.DURUM== true ? "Geçti":"Kaldı"
                 
                   
                });
            dgw2.DataSource = degerler.ToList();
        }
            if (radioButton7.Checked == true)
            {
                var degerler = db.TBLOGRENCI.Select(x => new {
                    Ad = x.AD.ToUpper(),
                    Soyad = x.SOYAD.ToLower()
                }).Where(x => x.Ad != "Ali");
                dgw2.DataSource = degerler.ToList();
            }
            if (radioButton8.Checked == true)
            {
                var degerler = db.TBLNOTLAR.SelectMany(x => db.TBLOGRENCI.Where(y => y.ID == x.OGR), (x, y) => new
                {
                         y.AD,
                        x.ORTALAMA,
                        DURUMU = x.DURUM == true ? "Geçti" : "Kaldı"
                });               
                  
                dgw2.DataSource = degerler.ToList();
            }
            if (radioButton9.Checked == true)
            {
                var degerler = db.TBLOGRENCI.OrderBy(x => x.ID).Take(3);
                dgw2.DataSource = degerler.ToList();
            }
            if (radioButton10.Checked == true)
            {
                var degerler = db.TBLOGRENCI.OrderByDescending(x => x.ID).Take(3);
                dgw2.DataSource = degerler.ToList();
            }
            if (radioButton11.Checked == true)
            {
                var degerler = db.TBLOGRENCI.OrderBy(x => x.AD);
                dgw2.DataSource = degerler.ToList();
            }
            if (radioButton12.Checked == true)
            {
                var degerler = db.TBLOGRENCI.OrderBy(x => x.ID).Skip(5);
                dgw2.DataSource = degerler.ToList();
            }
            if (radioButton12.Checked == true)
            {
                var degerler = db.TBLOGRENCI.OrderBy(x => x.ID).Skip(5);
                dgw2.DataSource = degerler.ToList();
            }

        }
      
    }
}
