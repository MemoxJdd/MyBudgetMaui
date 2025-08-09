using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Budget;
using Budget.Entities;

namespace MyBudgetUI
{
    public partial class FrmKisiEkle : Form
    {
        public FrmKisiEkle()
        {
            InitializeComponent();
        }

        private void FrmKisiGiris_Load(object sender, EventArgs e)
        {
            var roller = new List<string> { "baba", "anne", "çocuk", "ortak","Ticari" };
            cmbRol.DataSource = roller;
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.SelectedIndex = -1; // boş başlasın
        }



        private void btnEkle_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string rol = cmbRol.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(rol))
            {
                MessageBox.Show("Lütfen hem ad hem rol giriniz.");
                return;
            }

            using (var db = new BudgetContext())
            {
                var kisi = new Kisi
                {
                    Ad = ad,
                    Rol = rol
                };

                db.Kisiler.Add(kisi);
                db.SaveChanges();
            }

            MessageBox.Show("Kişi başarıyla eklendi.");
            txtAd.Clear();
            cmbRol.SelectedIndex = -1;
            txtAd.Focus();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            var frm = new FrmOdemeGiris ();
            frm.ShowDialog();
        }
    }
}
