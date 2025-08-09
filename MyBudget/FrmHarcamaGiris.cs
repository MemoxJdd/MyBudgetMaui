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

namespace MyBudget
{
    public partial class FrmHarcamaGiris : Form
    {
        public FrmHarcamaGiris()
        {
            InitializeComponent();
        }

        private void FrmHarcamaGiris_Load(object sender, EventArgs e)
        {
            using (var db = new BudgetContext())
            {
                cmbKisi.DataSource = db.Kisiler.ToList();
                cmbKisi.DisplayMember = "Ad";
                cmbKisi.ValueMember = "Id";

                cmbKart.DataSource = db.KrediKartlari.ToList();
                cmbKart.DisplayMember = "KartAdi";
                cmbKart.ValueMember = "Id";
            }

            dtpTarih.Value = DateTime.Today;
            nudTaksitSayisi.Minimum = 1;
            nudTaksitSayisi.Value = 1;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new BudgetContext())
                {
                    var harcama = new Harcama
                    {
                        KartId = (int)cmbKart.SelectedValue,
                        KisiId = (int)cmbKisi.SelectedValue,
                        Tarih = dtpTarih.Value,
                        Tutar = decimal.Parse(txtTutar.Text),
                        Aciklama = txtAciklama.Text,
                        TaksitSayisi = (int)nudTaksitSayisi.Value,
                        OrtakMi = chkOrtakMi.Checked
                    };

                    db.Harcamalar.Add(harcama);
                    db.SaveChanges();

                    var baslangic = harcama.Tarih.AddMonths(1);
                    decimal taksitTutari = Math.Round(harcama.Tutar / harcama.TaksitSayisi, 2);

                    for (int i = 0; i < harcama.TaksitSayisi; i++)
                    {
                        db.Taksitler.Add(new Taksit
                        {
                            HarcamaId = harcama.Id,
                            Ay = baslangic.AddMonths(i).ToString("yyyy-MM"),
                            TaksitNo = i + 1,
                            Tutar = taksitTutari
                        });
                    }

                    db.SaveChanges();
                    MessageBox.Show("Harcama ve taksitler başarıyla kaydedildi.");

                    // Formu temizle
                    txtTutar.Clear();
                    txtAciklama.Clear();
                    nudTaksitSayisi.Value = 1;
                    chkOrtakMi.Checked = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
