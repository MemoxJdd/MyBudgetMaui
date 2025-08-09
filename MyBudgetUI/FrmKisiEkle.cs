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
            KisileriYukle();
            var roller = new List<string> { "baba", "anne", "çocuk", "ortak", "Ticari" };
            cmbRol.DataSource = roller;
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.SelectedIndex = -1; // boş başlasın
        }
        private void KisileriYukle()
        {
            using (var db = new BudgetContext())
            {
                var kisiler = db.Kisiler
                                 .Select(k => new { k.Id, k.Ad, k.Rol })
                                 .OrderBy(k => k.Id)
                                 .ToList();
                dgvKisiler.DataSource = kisiler;
                dgvKisiler.Columns["Id"].Visible = false;
                dgvKisiler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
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
            btnGuncelle.Visible = false;
            btnSil.Visible =false;
            KisileriYukle();


        }




        private void btnGuncelle_Click(object sender, EventArgs e)
        {

        }

        private void btnSil_Click(object sender, EventArgs e)
        {

            if (dgvKisiler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek için bir kayıt seçin.");
                return;
            }

            int seciliId = (int)dgvKisiler.CurrentRow.Cells["Id"].Value;

            using (var db = new BudgetContext())
            {
                var kisi = db.Kisiler.FirstOrDefault(b => b.Id == seciliId);
                if (kisi != null)
                {
                    db.Kisiler.Remove(kisi);
                    db.SaveChanges();
                }
            }

            KisileriYukle();
            btnGuncelle.Visible = false;
            btnSil.Visible = false;
        }

        private void dgvKisiler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnGuncelle.Visible = true;
             btnSil.Visible = true;
        }
    }
}
