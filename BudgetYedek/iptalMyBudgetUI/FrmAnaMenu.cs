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

using Microsoft.EntityFrameworkCore;

namespace MyBudgetUI
{
    public partial class FrmAnaMenu : Form
    {
        public FrmAnaMenu()
        {
            InitializeComponent();
            this.Text = "Aile Bütçe Takip Sistemi";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width =900;
            this.Height = 900;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = true;

           

        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)

        {
            string iconPath = "Icons";

           // TANIMLAR PANELİ
            Panel panelTanimlar = new Panel();
            panelTanimlar.Location = new Point(50, 160);
            panelTanimlar.Size = new Size(200, 600);
            panelTanimlar.BackColor = Color.Transparent;
            this.Controls.Add(panelTanimlar);

            int panelWidth = panelTanimlar.Width;
            int buttonWidth = 120;
            int leftMargin = (panelWidth - buttonWidth) / 2;

            btnKategoriEkle = new Button();
            btnKategoriEkle.Text = "Kategori Ekle";
            btnKategoriEkle.Click += btnKategoriEkle_Click;

            btnKisiEkle = new Button();
            btnKisiEkle.Text = "Kişi Ekle";
            btnKisiEkle.Click += btnKisiEkle_Click;
            btnBankaEkle = new Button();
            btnBankaEkle.Text = "Banka Ekle";
            btnBankaEkle.Click += btnBankaEkle_Click;
            btnKrediKartEkle = new Button();
            btnKrediKartEkle.Text = "Kredi Kartı Ekle";
            btnHarcamaEkle = new Button();
            btnHarcamaEkle.Click += btnHarcama_Click;
            btnHarcamaEkle.Text = "Harcama Ekle";
            btnHarcamaListesi = new Button();
            btnHarcamaListesi.Click += btnHarcamaListesi_Click;
            btnHarcamaListesi.Text = "Harcama Listesi";
            btnAylikRapor = new Button();
            btnAylikRapor.Click += btnRapor_Click;
            btnAylikRapor.Text = "Aylık Rapor";
            btnKartEkstre = new Button();
            btnKartEkstre.Click += button1_Click;
            btnKartEkstre.Text = "Kart Ekstresi";
            btnVeriTemizle = new Button();
            btnVeriTemizle.Click += btnVerileriTemizle_Click_1;
            btnVeriTemizle.Text = "Verileri Temizle";
            btnKisiselRapor = new Button();
            btnKisiselRapor.Click += btnKisiBazliRapor_Click;
            btnKisiselRapor.Text = "Kişisel Rapor";
            btnAylikRapor = new Button();
            btnAylikRapor.Click += btnRapor_Click;
            btnAylikRapor.Text = "Aylık Rapor";
            btnKategoriRapor= new Button();
            btnKategoriRapor.Text = "Kategori Raporu";
            btnKategoriRapor.Click += btnKategoriRapor_Click;

            // ...repeat for all other buttons before using them

            var tanimlar = new (Button btn, string icon)[]
            {
    (btnKisiEkle, "kisi.png"),
    (btnBankaEkle, "banka.png"),
    (btnKrediKartEkle, "kart.png"),
    (btnKategoriEkle, "kategori.png")
            };

            int y = 10;
            foreach (var item in tanimlar)
            {
                item.btn.Image = new Bitmap(new Bitmap(Path.Combine(iconPath, item.icon)), new Size(72,72));
                item.btn.ImageAlign = ContentAlignment.TopCenter;
                item.btn.TextAlign = ContentAlignment.BottomCenter;
                item.btn.Size = new Size(120, 130);
                item.btn.Location = new Point(leftMargin, y);
                panelTanimlar.Controls.Add(item.btn);
                y += 150;
            }

          

            // Dilersen şimdi aynı yapıyla diğer panelleri de ekleyebiliriz.
            // HARCAMA PANELİ
            Panel panelHarcama = new Panel();
            panelHarcama.Location = new Point(250, 160); // Sağa kaydırılmış pozisyon
            panelHarcama.Size = new Size(200, 480);
            panelHarcama.BackColor = Color.Transparent;
            this.Controls.Add(panelHarcama);

            var harcamaButonlari = new (Button btn, string icon)[]
            {
              (btnHarcamaEkle, "harcama.png"),
              (btnHarcamaListesi, "liste.png"),
             
            };

            int panelHarcamaWidth = panelHarcama.Width;
            int butonWidth = 120;
            int solMargin = (panelHarcamaWidth - butonWidth) / 2;
            int y2 = 10;

            foreach (var item in harcamaButonlari)
            {
                item.btn.Image = new Bitmap(new Bitmap(Path.Combine(iconPath, item.icon)), new Size(72, 72));
                item.btn.ImageAlign = ContentAlignment.TopCenter;
                item.btn.TextAlign = ContentAlignment.BottomCenter;
                item.btn.Size = new Size(120, 130);
                item.btn.Location = new Point(solMargin, y2);
                panelHarcama.Controls.Add(item.btn);
                y2 += 150;
            }
            // RAPORLAR PANELİ
            Panel panelRaporlar = new Panel();
            panelRaporlar.Location = new Point(450, 160); // 3. sütun
            panelRaporlar.Size = new Size(200, 600);
            panelRaporlar.BackColor = Color.Transparent;
            this.Controls.Add(panelRaporlar);

            var raporButonlari = new (Button btn, string icon)[]
            {
              (btnAylikRapor, "grafik.png"),
              (btnKisiselRapor, "kisisel_rapor.png"),
              (btnKartEkstre, "ekstre.png"),
                (btnKategoriRapor, "kategori_rapor.png")
            };

            int panel3Width = panelRaporlar.Width;
            int x3Margin = (panel3Width - 120) / 2;
            int y3 = 10;

            foreach (var item in raporButonlari)
            {
                item.btn.Image = new Bitmap(new Bitmap(Path.Combine(iconPath, item.icon)), new Size(72, 72));
                item.btn.ImageAlign = ContentAlignment.TopCenter;
                item.btn.TextAlign = ContentAlignment.BottomCenter;
                item.btn.Size = new Size(120, 130);
                item.btn.Location = new Point(x3Margin, y3);
                panelRaporlar.Controls.Add(item.btn);
                y3 += 150;
            }
            // VERİ TEMİZLEME PANELİ
            Panel panelYonetim = new Panel();
            panelYonetim.Location = new Point(650, 160); // 4. sütun
            panelYonetim.Size = new Size(200, 600); // sadece 1 butonluk yükseklik
            panelYonetim.BackColor = Color.Transparent;
            this.Controls.Add(panelYonetim);

            btnVeriTemizle.Image = new Bitmap(new Bitmap(Path.Combine(iconPath, "temizle.png")), new Size(72, 72));
            btnVeriTemizle.ImageAlign = ContentAlignment.TopCenter;
            btnVeriTemizle.TextAlign = ContentAlignment.BottomCenter;
            btnVeriTemizle.Size = new Size(120, 130);
            btnVeriTemizle.Location = new Point((panelYonetim.Width - 120) / 2, 10);

            panelYonetim.Controls.Add(btnVeriTemizle);
            // Label için genel ayar fonksiyonu
            // Label için genel ayar fonksiyonu
            void BaslikLabelEkle(string text, Panel panel)
            {
                Label lbl = new Label();
                lbl.Text = text;
                lbl.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lbl.AutoSize = true;
                lbl.ForeColor = Color.Black;
                lbl.BackColor = Color.Transparent;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Location = new Point(panel.Left + (panel.Width - lbl.PreferredWidth) / 2, panel.Top - 30);
                this.Controls.Add(lbl);
            }

            // Her panel için başlık ekle
            BaslikLabelEkle("Tanımlar", panelTanimlar);
            BaslikLabelEkle("Harcamalar", panelHarcama);
            BaslikLabelEkle("Raporlar", panelRaporlar);
            BaslikLabelEkle("Yönetim", panelYonetim);





        }

        private void btnHarcama_Click(object sender, EventArgs e)
        {
            var frm = new FrmHarcamaGiris();
            frm.ShowDialog(); // modal
        }
        private void btnKategoriRapor_Click(object sender, EventArgs e)
        {
            var frm = new FrmKategoriRapor();
            frm.ShowDialog(); // modal
        }
        private void btnKategoriEkle_Click(object sender, EventArgs e)
        {
            var frm = new FrmKategoriEkle();
            frm.ShowDialog(); // modal
        }
        private void btnRapor_Click(object sender, EventArgs e)
        {
            FrmAylikOzet frm = new FrmAylikOzet(); // formun gerçek adı neyse onu yaz
            frm.ShowDialog(); // İstersen Show() da olabilir
        }       

        private void btnHarcamaListesi_Click(object sender, EventArgs e)
        {
            FrmHarcamaListesi frm = new FrmHarcamaListesi();
            frm.ShowDialog(); // modal olarak açılır
        }

        private void btnKisiBazliRapor_Click(object sender, EventArgs e)
        {
            var raporForm = new FrmKisiBazliRapor();
            raporForm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var raporForm = new FrmKartExtre();
            raporForm.ShowDialog();
        }               

        private void btnVerileriTemizle_Click_1(object sender, EventArgs e)
        {
            var onay = MessageBox.Show("Tüm harcamalar ve taksitler silinecek. Emin misiniz?", "Onay", MessageBoxButtons.YesNo);
            if (onay != DialogResult.Yes)
                return;

            using (var db = new BudgetContext())
            {
                // Önce taksitler silinmeli (yabancı anahtar bağımlılığı nedeniyle)
                db.Taksitler.RemoveRange(db.Taksitler);
                db.Harcamalar.RemoveRange(db.Harcamalar);
                db.SaveChanges();
            }

            MessageBox.Show("Veriler temizlendi.");
        }

        private void btnBankaEkle_Click(object sender, EventArgs e)
        {
            var BankaForm = new FrmBankaGiris();
            BankaForm.ShowDialog();
        }

        private void btnKrediKartEkle_Click(object sender, EventArgs e)
        {
            var KrediKartForm = new FrmKrediKartGiris();
            KrediKartForm.ShowDialog();
        }

        private void btnKisiEkle_Click(object sender, EventArgs e)
        {
            var KisiEkleForm = new FrmKisiEkle();
            KisiEkleForm.ShowDialog();
        }

       
    }
}

