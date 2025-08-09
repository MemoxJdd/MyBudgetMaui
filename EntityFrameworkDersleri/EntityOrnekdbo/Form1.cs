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
namespace EntityOrnekdbo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DbSinavOgrenciEntities db = new DbSinavOgrenciEntities();
        private void BtnDersListesi_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=MEMOX;Initial Catalog=DbSinavOgrenci;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("select * from tbldersler", conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void BtnOgrenciListele_Click(object sender, EventArgs e)
        {

            dataGridView1.DataSource=db.TBLOGRENCI.ToList();
            dataGridView1.Columns[3].Visible = false;
            dataGridView1.Columns[4].Visible = false;
        }

        private void BtnNotListesi_Click(object sender, EventArgs e)
        {
            var query = from item in db.TBLNOTLAR
                        select new {
                            item.NOTID,
                            item.TBLOGRENCI.AD,
                            item.TBLOGRENCI.SOYAD,
                          item.TBLDERSLER.DERSADI,
                          item.SINAV1,
                          item.SINAV2,
                          item.SINAV3,
                          item.ORTALAMA,
                          item.DURUM};
            dataGridView1.DataSource=query.ToList();
            
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            TBLOGRENCI t=new TBLOGRENCI();
            t.AD=txtOgrenciAd.Text;
            t.SOYAD=txtOgrenciSoyad.Text;
            db.TBLOGRENCI.Add(t);
            db.SaveChanges();
            MessageBox.Show("yeni kayıt eklendi");
            txtOgrenciAd.Clear();
            txtOgrenciSoyad.Clear();

        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int id=Convert.ToInt32(txtOgrenciId.Text);
            var x = db.TBLOGRENCI.Find(id);
            db.TBLOGRENCI.Remove(x);
            db.SaveChanges();
            MessageBox.Show("öğrenci Kaydı Silindi");
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtOgrenciId.Text);
            var x = db.TBLOGRENCI.Find(id);
            x.AD=txtOgrenciAd.Text;
            x.SOYAD = txtOgrenciSoyad.Text;
            x.FOTOGRAF = txtOgrenciFoto.Text;
            db.SaveChanges();
            MessageBox.Show("kayıt güncellendi");


        }

        private void Btnprosedur_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.NOTLISTESI();
        }

        private void BtnBul_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource=db.TBLOGRENCI.Where(x => x.AD==txtOgrenciAd.Text & x.SOYAD== txtOgrenciSoyad.Text).ToList();
        }

        private void TxtOgrenciAd_TextChanged(object sender, EventArgs e)
        {
            //linq sorgusu
            string aranan = txtOgrenciAd.Text;
            var degerler = from item in db.TBLOGRENCI
                           where item.AD.Contains(aranan)
                           select item;
            dataGridView1.DataSource=degerler.ToList();
        }

        private void TxtOgrenciSoyad_TextChanged(object sender, EventArgs e)
        {
            string aranan = txtOgrenciSoyad.Text;
            var degerler = from item in db.TBLOGRENCI
                           where item.SOYAD.Contains(aranan)
                           select item;
            dataGridView1.DataSource = degerler.ToList();
        }

        private void BtnLinqEntity_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                List<TBLOGRENCI> liste1 = db.TBLOGRENCI.OrderBy(p => p.AD).ToList();
                dataGridView1.DataSource=liste1;
            }

            if (radioButton2.Checked == true)
            {
                List<TBLOGRENCI> liste2 = db.TBLOGRENCI.OrderByDescending(p => p.AD).ToList();
                dataGridView1.DataSource = liste2;
            }
            if (radioButton3.Checked == true)
            {
                List<TBLOGRENCI> liste3 = db.TBLOGRENCI.OrderBy(p => p.AD).Take(3).ToList();
                dataGridView1.DataSource = liste3;
            }
            if (radioButton4.Checked == true)
            {
                List<TBLOGRENCI> liste4 = db.TBLOGRENCI.Where(p => p.ID==5).ToList();
                dataGridView1.DataSource = liste4;
            }
            if (radioButton5.Checked == true)
            {
                List<TBLOGRENCI> liste5 = db.TBLOGRENCI.Where(p => p.AD.StartsWith("a" )).ToList();
                dataGridView1.DataSource = liste5;
            }
            if (radioButton6.Checked == true)
            {
                List<TBLOGRENCI> liste6 = db.TBLOGRENCI.Where(p => p.AD.EndsWith("a")).ToList();
                dataGridView1.DataSource = liste6;
            }
            if (radioButton7.Checked == true)
            {
                bool deger=db.TBLKULUPLER.Any();
                MessageBox.Show(deger.ToString(),"Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Information);
                
            }
            if (radioButton8.Checked == true)
            {
                int toplam = db.TBLOGRENCI.Count();
                MessageBox.Show( toplam.ToString(), "Ögrenci Tablosundaki Kayıt Sayısı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            if (radioButton9.Checked == true)
            {
                var toplam = db.TBLNOTLAR.Sum(p => p.SINAV1);
                MessageBox.Show("1.Sınavda alınan notlar toplamı:"+" "+toplam.ToString());

            }
            if (radioButton10.Checked == true)
            {
                var ortalama = db.TBLNOTLAR.Average(p => p.SINAV1);

                MessageBox.Show("1.Sınavda alınan notlar ortalaması:" + " " + ortalama.ToString());

            }
            if (radioButton11.Checked == true)
            {
                var ortalama = db.TBLNOTLAR.Average(p => p.SINAV1);

                List<TBLNOTLAR> liste7 =  db.TBLNOTLAR.Where (p => p.SINAV1 > ortalama).ToList();
                dataGridView1.DataSource = liste7;
                dataGridView1.Columns[9].Visible = false;
                //dataGridView1.Columns[10].Visible = false;

            }

            if (radioButton12.Checked == true)
            {
                var enyuksek = db.TBLNOTLAR.Max(p => p.SINAV1);

                MessageBox.Show("1.Sınavda alınanEn Yüksek Not:" + " " + enyuksek.ToString());

            }
            if (radioButton13.Checked == true)
            {
                var endusuk = db.TBLNOTLAR.Min(p => p.SINAV1);

                MessageBox.Show("1.Sınavda alınanEn Düşük Not:" + " " + endusuk.ToString());
            }
            if (radioButton14.Checked == true)
            {
                var enYuksek = db.TBLNOTLAR.Max(p => p.SINAV1);
                List<NOTLISTESI_Result> liste8 = db.NOTLISTESI().Where(x => x.SINAV1 == enYuksek).ToList();
               dataGridView1.DataSource = liste8;
            }
           
        }

        private void Btnjoin_Click(object sender, EventArgs e)
        {
            var sorgu = from d1 in db.TBLNOTLAR
                        join d2 in db.TBLOGRENCI
                        on d1.OGR equals d2.ID
                        join d3 in db.TBLDERSLER
                        on d1.DERS equals d3.DERSID
                        select new
                        {
                            ÖĞRENCİ = d2.AD+" "+d2.SOYAD,
                            DERS=d3.DERSADI,
                            //SOYAD=d2.SOYAD,
                            SINAV1 = d1.SINAV1,
                            SINAV2 = d1.SINAV2,
                            SINAV3=d1.SINAV3,
                            ORTALAMA=d1.ORTALAMA
                        };
            dataGridView1.DataSource = sorgu.ToList();
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }
        Form2 form2 = new Form2();
        private void Form1_Load(object sender, EventArgs e)
        {
          
        }

        private void Button1_Click(object sender, EventArgs e)
        {

            form2.Show();
            this.Hide();

        }
    }
}
