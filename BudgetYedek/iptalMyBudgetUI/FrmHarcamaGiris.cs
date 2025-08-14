using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using Budget.Repositories;
using Budget;





namespace MyBudgetUI
{
    

    public partial class FrmHarcamaGiris : Form
    {

        private HarcamaRepository harcamaRepo;
        // Add this field to the FrmHarcamaGiris class (as a private nullable int)
        private int? _harcamaId;
       

        public FrmHarcamaGiris()
        {
         /*   harcamaRepo = new HarcamaRepository();

            var aciklamaListesi = harcamaRepo.GetDistinctAciklamalar();
            txtAciklama.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtAciklama.AutoCompleteSource = AutoCompleteSource.CustomSource;

            var autoComplete = new AutoCompleteStringCollection();
            autoComplete.AddRange(aciklamaListesi.ToArray());
            txtAciklama.AutoCompleteCustomSource = autoComplete;*/

            InitializeComponent();
           
        }


        public FrmHarcamaGiris(Harcama harcama) : this()
        {
            _harcamaId = harcama.Id;
            cmbKisi.SelectedValue = harcama.KisiId;
            cmbKart.SelectedValue = harcama.KartId;
            dtpTarih.Value = harcama.Tarih;
            txtTutar.Text = harcama.Tutar.ToString("0.##");
            txtAciklama.Text = harcama.Aciklama;
            nudTaksitSayisi.Value = harcama.TaksitSayisi;
            chkOrtakMi.Checked = harcama.OrtakMi;
        }
        public void HarcamaBilgileriniYukle()
        {
            using (var db = new BudgetContext())
            {
                var harcama = db.Harcamalar.Find(_harcamaId.Value);
                if (harcama == null)
                {
                    MessageBox.Show("Harcama bulunamadı.");
                    this.Close();
                    return;
                }

                cmbKisi.SelectedValue = harcama.KisiId;
                cmbKart.SelectedValue = harcama.KartId;
                dtpTarih.Value = harcama.Tarih;
                txtAciklama.Text = harcama.Aciklama;
                nudTaksitSayisi.Value = Convert.ToDecimal(harcama.TaksitSayisi);

                txtTutar.Text = harcama.Tutar.ToString("0.00");
                chkOrtakMi.Checked = harcama.OrtakMi;
            }
        }


        private void FrmHarcamaGiris_Load(object sender, EventArgs e)
        {
            using (var db = new BudgetContext())
            {    

                // Kategori verilerini yükle
                var kategoriler = db.Kategoriler
                    .OrderBy(k => k.Ad)
                    .ToList();
                cmbKategori.DisplayMember = "Ad";
                cmbKategori.ValueMember = "Id";
                cmbKategori.DataSource = kategoriler;
                cmbKategori.SelectedIndex = -1; // Seçili öğe yok
                // Kişi ve Kart verilerini yükle
                cmbKisi.DataSource = db.Kisiler.ToList();
                cmbKisi.DisplayMember = "Ad";
                cmbKisi.ValueMember = "Id";

                cmbKart.DataSource = db.KrediKartlari.ToList();
                cmbKart.DisplayMember = "KartAdi";
                cmbKart.ValueMember = "Id";

                // Güncelleme modundaysa veriyi yükle
                if (_harcamaId.HasValue)
                {
                    var harcama = db.Harcamalar.FirstOrDefault(h => h.Id == _harcamaId.Value);
                    if (harcama != null)
                    {
                        cmbKisi.SelectedValue = harcama.KisiId;
                        cmbKart.SelectedValue = harcama.KartId;
                        dtpTarih.Value = harcama.Tarih;
                        txtTutar.Text = harcama.Tutar.ToString("N2");
                        txtAciklama.Text = harcama.Aciklama;
                        nudTaksitSayisi.Value = harcama.TaksitSayisi;
                        chkOrtakMi.Checked = harcama.OrtakMi;
                        cmbKategori.SelectedValue = harcama.KategoriId ?? -1; // Nullable kontro
                    }
                    else
                    {
                        MessageBox.Show("Düzenlenecek harcama bulunamadı.");
                        // Close(); // Formu kapat, çünkü veri yok
                    }
                }
                else
                {
                    // Yeni kayıt için varsayılan değerler
                    dtpTarih.Value = DateTime.Today;
                    nudTaksitSayisi.Minimum = 1;
                    nudTaksitSayisi.Value = 1;
                }
            }
        }
      
       
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new BudgetContext())

                {
                    Harcama harcama;

                    if (_harcamaId.HasValue)
                    {

                        // GÜNCELLEME
                        harcama = db.Harcamalar.FirstOrDefault(h => h.Id == _harcamaId.Value);


                        if (harcama == null)
                        {
                            MessageBox.Show("Güncellenecek harcama bulunamadı.");
                            return;
                        }

                        // Önce eski taksitleri sil
                        var eskiTaksitler = db.Taksitler.Where(t => t.HarcamaId == harcama.Id).ToList();
                        db.Taksitler.RemoveRange(eskiTaksitler);
                    }
                    else
                    {
                        // YENİ KAYIT
                        harcama = new Harcama();
                        db.Harcamalar.Add(harcama);
                    }

                    // Ortak alanlar (hem yeni hem güncelleme için geçerli)
                    harcama.KartId = (int)cmbKart.SelectedValue;
                    harcama.KisiId = (int)cmbKisi.SelectedValue;
                    harcama.Tarih = dtpTarih.Value;
                    harcama.Tutar = decimal.Parse(txtTutar.Text);
                    harcama.Aciklama = txtAciklama.Text;
                    harcama.TaksitSayisi = (int)nudTaksitSayisi.Value;
                    harcama.OrtakMi = chkOrtakMi.Checked;
                    harcama.KategoriId = (int?)cmbKategori.SelectedValue;  // Nullable olabilir

                    db.SaveChanges();

                    // Taksit Hesabı
                    var kart = db.KrediKartlari.FirstOrDefault(k => k.Id == harcama.KartId);
                    int kesimGunu = kart?.KesimGunu ?? 12;

                    DateTime ilkTaksitTarihi = harcama.Tarih.Day <= kesimGunu
                        ? new DateTime(harcama.Tarih.Year, harcama.Tarih.Month, 1)
                        : new DateTime(harcama.Tarih.Year, harcama.Tarih.Month, 1).AddMonths(1);

                    int taksitSayisi = harcama.TaksitSayisi;
                    decimal toplamTutar = harcama.Tutar;
                    decimal taksitTutari = Math.Round(toplamTutar / taksitSayisi, 2);

                    if (harcama.OrtakMi)
                    {
                        var ortaklar = db.Kisiler.Where(k => k.Rol == "ortak").ToList();
                        int ortakSayisi = ortaklar.Count;
                        decimal kisiBasiTaksit = Math.Round(taksitTutari / ortakSayisi, 2);

                        for (int i = 0; i < taksitSayisi; i++)
                        {
                            foreach (var kisi in ortaklar)
                            {
                                db.Taksitler.Add(new Taksit
                                {
                                    HarcamaId = harcama.Id,
                                    KisiId = kisi.Id,
                                    Tarih = harcama.Tarih,
                                    Ay = ilkTaksitTarihi.AddMonths(i).ToString("yyyy-MM"),
                                    TaksitNo = i + 1,
                                    Tutar = kisiBasiTaksit
                                });
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < taksitSayisi; i++)
                        {
                            db.Taksitler.Add(new Taksit
                            {
                                HarcamaId = harcama.Id,
                                KisiId = harcama.KisiId,
                                Tarih = harcama.Tarih,
                                Ay = ilkTaksitTarihi.AddMonths(i).ToString("yyyy-MM"),
                                TaksitNo = i + 1,
                                Tutar = taksitTutari
                            });
                        }
                    }

                    db.SaveChanges();

                    string mesaj = _harcamaId.HasValue
                        ? "Harcama başarıyla güncellendi."
                        : "Harcama ve taksitler başarıyla kaydedildi.";
                    if (_harcamaId.HasValue)
                    {
                        this.DialogResult = DialogResult.OK;
                        return;
                    }

                    // Kaydetme başarılıysa, formu temizle
                    cmbKart.SelectedIndex = -1;
                    cmbKisi.SelectedIndex = -1;
                    txtAciklama.Text = "";
                    txtTutar.Text = "";
                    nudTaksitSayisi.Value = 1;
                    chkOrtakMi.Checked = false;
                    dtpTarih.Value = DateTime.Now;
                    cmbKategori.SelectedIndex = -1;
                    cmbKisi.Focus();


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void cmbKategori_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            // Kategori seçim kutusuna çift tıklanırsa kategori ekleme formunu aç
            FrmKategoriEkle frmKategoriEkle = new FrmKategoriEkle();
            if (frmKategoriEkle.ShowDialog() == DialogResult.OK)
            {
                // Yeni kategori eklendikten sonra kategori listesini güncelle
                using (var db = new BudgetContext())
                {
                    cmbKategori.DataSource = db.Kategoriler.OrderBy(k => k.Ad).ToList();
                    cmbKategori.SelectedIndex = -1; // Seçili öğe yok
                }
            }
        }
    }
}
