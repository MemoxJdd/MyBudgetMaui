using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Budget.Entities; // BudgetContext, Kisi, Harcama, Taksit, KrediKart, Kategori
using Budget.Dto; // TaksitEkstreDto
namespace MyBudgetUI
{
    public partial class FrmKisiselHarcamaEkstre : Form
    {
        private bool _loading; // <— eklendi
        public FrmKisiselHarcamaEkstre()
        {
            InitializeComponent();

            // Event bağlama
            this.Load += FrmKisiselHarcamaEkstre_Load;
            btnListele.Click += btnListele_Click;

            // Kişi değişince kart listesi DEĞİŞMESİN; sadece seçim sıfırlansın
            cmbKisi.SelectedIndexChanged += (s, e) =>
            {
                if (_loading) return;
                cmbKart.SelectedIndex = -1; // kullanıcı kartı yeniden seçsin
            };
        }

        private void FrmKisiselHarcamaEkstre_Load(object sender, EventArgs e)

        {     _loading = true; // <— eklendi
            using (var db = new BudgetContext())
            {
                // Kişiler
                var kisiler = db.Kisiler
                                .AsNoTracking()
                                .OrderBy(k => k.Ad)
                                .Select(k => new { k.Id, k.Ad })
                                .ToList();
                cmbKisi.DisplayMember = "Ad";
                cmbKisi.ValueMember = "Id";
                cmbKisi.DataSource = kisiler;

               

                // Dönemler (YYYY-MM string)
                var donemler = db.Taksitler
                                 .AsNoTracking()
                                 .Select(t => t.Ay)
                                 .Distinct()
                                 .OrderByDescending(x => x)
                                 .ToList();
                cmbDonem.DataSource = donemler;

                // KARTLAR: SAHİPTEN BAĞIMSIZ TAM LİSTE
                var kartlar = db.Kartlar
                                .AsNoTracking()
                                .OrderBy(k => k.KartAdi)
                                .Select(k => new { k.Id, Ad = k.KartAdi })
                                .ToList();
                cmbKart.DisplayMember = "Ad";
                cmbKart.ValueMember = "Id";
                cmbKart.DataSource = kartlar;

                // Hepsi boş başlasın
                cmbKisi.SelectedIndex = -1;
                cmbKart.SelectedIndex = -1;
                cmbDonem.SelectedIndex = -1;
            }

           
        }

        private void cmbKisi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbKisi.SelectedValue is int kisiId)
                KartlariYukle(kisiId);
        }

        private void KartlariYukle(int kisiId)
        {
            using (var db = new BudgetContext())
            {
                // Sadece bu kişiye ait kartlar (genel liste istersen Where'i kaldır)
                var kartlar = db.Kartlar
                                .AsNoTracking()
                                .Where(k => k.SahipId == kisiId)
                                .OrderBy(k => k.KartAdi)
                                .Select(k => new { k.Id, Ad = k.KartAdi })
                                .ToList();

                cmbKart.DisplayMember = "Ad";
                cmbKart.ValueMember = "Id";
                cmbKart.DataSource = kartlar;
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            if (cmbKisi.SelectedValue == null || cmbKart.SelectedValue == null || string.IsNullOrWhiteSpace(cmbDonem.Text))
            {
                MessageBox.Show("Lütfen kişi, kart ve dönemi seçin.");
                return;
            }

            int kisiId = (int)cmbKisi.SelectedValue;
            int kartId = (int)cmbKart.SelectedValue;
            string donem = cmbDonem.Text;

            using (var db = new BudgetContext())
            {
                // Seçilen kişi ortak mı? Kaç ortak var?
                var kisiRol = db.Kisiler.Where(k => k.Id == kisiId).Select(k => k.Rol).FirstOrDefault();
                bool secilenKisiOrtak = string.Equals(kisiRol, "ortak", StringComparison.OrdinalIgnoreCase);
                int ortakSayisi = db.Kisiler.Count(k => k.Rol.ToLower() == "ortak");
                if (ortakSayisi <= 0) ortakSayisi = 1;

                // Temel sorgu: kişi, kart, dönem filtresi + ortak/kişisel kuralı
                var temp = db.Taksitler
                    .AsNoTracking()
                    .Include(t => t.Harcama).ThenInclude(h => h.Kategori)
                    .Include(t => t.Harcama).ThenInclude(h => h.Kart)
                    .Where(t =>
                        t.Ay == donem &&
                        t.Harcama.KartId == kartId &&
                        (
                            (!t.Harcama.OrtakMi && t.Harcama.KisiId == kisiId) || // kişisel
                            (t.Harcama.OrtakMi && secilenKisiOrtak)             // ortak ise sadece ortak rolündekine göster
                        ))
                    .Select(t => new
                    {
                        t.Id,
                        t.TaksitNo,
                        Donem = t.Ay,
                        t.Tutar,
                        t.HarcamaId,
                        t.Harcama.OrtakMi,
                        t.Harcama.KisiId,
                        HarcamaTarih = t.Harcama.Tarih,
                        t.Harcama.Aciklama,
                        Kategori = t.Harcama.Kategori != null ? t.Harcama.Kategori.Ad : "(tanımsız)",
                        Kart = t.Harcama.Kart != null ? t.Harcama.Kart.KartAdi : "(tanımsız)"
                    })
                    .ToList();

                // *** Tekilleştirme: aynı (HarcamaId, TaksitNo, Donem) için TEK satır ***
                var liste = temp
                    .GroupBy(x => new { x.HarcamaId, x.TaksitNo, x.Donem })
                    .Select(g =>
                    {
                        var f = g.First();
                        var toplamTutar = g.Sum(z => z.Tutar);
                        var kisiPayi = f.OrtakMi ? Math.Round(toplamTutar / ortakSayisi, 2) : toplamTutar;

                        return new TaksitEkstreDto
                        {
                            TaksitId = f.Id, // herhangi biri
                            TaksitNo = f.TaksitNo,
                            Donem = f.Donem,
                            Tutar = kisiPayi, // KİŞİ PAYI
                            HarcamaTarih = f.HarcamaTarih,
                            Aciklama = f.Aciklama,
                            Kategori = f.Kategori,
                            Kart = f.Kart,
                            PaylasimTipi = f.OrtakMi ? "Ortak" : "Kişisel"
                        };
                    })
                    .OrderBy(x => x.HarcamaTarih)
                    .ThenBy(x => x.TaksitNo)
                    .ToList();



                  dgvHarcamaEkstre.AutoGenerateColumns = true;
                  dgvHarcamaEkstre.DataSource = liste;
                // Önce gizleyeceklerini ayarla
                if (dgvHarcamaEkstre.Columns["Kategori"] != null)
                    dgvHarcamaEkstre.Columns["Kategori"].Visible = false;
                if (dgvHarcamaEkstre.Columns["Kart"] != null)  
                    dgvHarcamaEkstre.Columns["Kart"].Visible = false;
                //sıralama
               // dgvHarcamaEkstre.Columns["Kart"].DisplayIndex = 0;
                dgvHarcamaEkstre.Columns["HarcamaTarih"].DisplayIndex = 0;  
                dgvHarcamaEkstre.Columns["Donem"].DisplayIndex = 1;
                dgvHarcamaEkstre.Columns["Aciklama"].DisplayIndex = 2;
                dgvHarcamaEkstre.Columns["TaksitNo"].DisplayIndex = 3;
                dgvHarcamaEkstre.Columns["Tutar"].DisplayIndex = 4;
                dgvHarcamaEkstre.Columns["PaylasimTipi"].DisplayIndex = 5;


                // Görünüm
                if (dgvHarcamaEkstre.Columns["TaksitId"] != null) dgvHarcamaEkstre.Columns["TaksitId"].Visible = false;
                  dgvHarcamaEkstre.Columns["TaksitNo"].HeaderText = "Taksit #";
                  dgvHarcamaEkstre.Columns["Donem"].HeaderText = "Dönem";
                  dgvHarcamaEkstre.Columns["Tutar"].HeaderText = "Kişi Payı";
                  dgvHarcamaEkstre.Columns["HarcamaTarih"].HeaderText = "Harcama Tarihi";
                  dgvHarcamaEkstre.Columns["Aciklama"].HeaderText = "Açıklama";
                  dgvHarcamaEkstre.Columns["Kategori"].HeaderText = "Kategori";
                  dgvHarcamaEkstre.Columns["Kart"].HeaderText = "Kart";
                  if (dgvHarcamaEkstre.Columns["PaylasimTipi"] != null)
                      dgvHarcamaEkstre.Columns["PaylasimTipi"].HeaderText = "Paylaşım";

                  if (dgvHarcamaEkstre.Columns["Tutar"] != null)
                  {
                      dgvHarcamaEkstre.Columns["Tutar"].DefaultCellStyle.Format = "C2";
                      dgvHarcamaEkstre.Columns["Tutar"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                  }
                  if (dgvHarcamaEkstre.Columns["HarcamaTarih"] != null)
                      dgvHarcamaEkstre.Columns["HarcamaTarih"].DefaultCellStyle.Format = "dd.MM.yyyy";

                  dgvHarcamaEkstre.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvHarcamaEkstre.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                // Toplam (kişinin ödeyeceği payların toplamı)
                var toplam = liste.Sum(x => x.Tutar);
                  lblToplam.Text = $"Toplam: {toplam:C2}";
            }



        }
       
     }
 }

    


