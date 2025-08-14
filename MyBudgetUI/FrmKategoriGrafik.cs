using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Budget.Dto;
using Budget.Entities;

using Charting = System.Windows.Forms.DataVisualization.Charting;


namespace MyBudgetUI
{
    public partial class FrmKategoriGrafik : Form
    {
        private readonly List<KategoriRaporDto> _veriler;
        private readonly string _donem;

        // Kolay ayarlar
        private const int TopN = 8;     // En çok harcanan ilk N kategori
        private const bool YatayCiz = false; // true yaparsan yatay çubuk grafik
        private const bool PngKaydet = false; // true yaparsan grafiği PNG olarak kaydeder

        public FrmKategoriGrafik(List<KategoriRaporDto> veriler, string donem)
        {
            InitializeComponent();
            _veriler = veriler ?? new List<KategoriRaporDto>();
            _donem = donem;
        }

        private void FrmKategoriGrafik_Load(object sender, EventArgs e)
        {
            chartKategori.Series.Clear();
            chartKategori.Titles.Clear();
            chartKategori.Legends.Clear();

            var area = chartKategori.ChartAreas[0];
            area.BackColor = Color.White;
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = true;
            area.AxisY.LabelStyle.Format = "C0";
            area.AxisX.LabelStyle.Angle = YatayCiz ? 0 : -45;

            // Basit başlık (string vererek Title çakışmalarını önlüyoruz)
            chartKategori.Titles.Add($"Kategori Bazlı Harcamalar - {_donem}");

            // --- Veriyi normalize et, grupla, sırala ---
            static string Norm(string s) => (s ?? "(tanımsız)").Trim();
            var gruplanmis = _veriler
                .GroupBy(v => Norm(v.Kategori))
                .Select(g => new KatData { Kategori = g.Key, Toplam = (double)g.Sum(x => x.ToplamTutar) })
                .OrderByDescending(x => x.Toplam)
                .ToList();

            // --- Top N + Diğerleri ---
            var data = gruplanmis.Take(TopN).ToList();
            var diger = gruplanmis.Skip(TopN).Sum(x => x.Toplam);
            if (diger > 0)
                data.Add(new KatData { Kategori = "Diğerleri", Toplam = diger });

            // --- Seri ---
            var s = new Charting.Series("Harcamalar")
            {
                ChartType = YatayCiz ? Charting.SeriesChartType.Bar : Charting.SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelFormat = "C2",
                XValueType = Charting.ChartValueType.String,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                IsVisibleInLegend = false
            };
            s.IsXValueIndexed = true;
            s.SmartLabelStyle.Enabled = true;
            s.SmartLabelStyle.AllowOutsidePlotArea = Charting.LabelOutsidePlotAreaStyle.Yes;
            s["PointWidth"] = "0.6";

            chartKategori.Series.Add(s);
            chartKategori.DataSource = data;
            s.XValueMember = "Kategori";
            s.YValueMembers = "Toplam";
            chartKategori.DataBind();

            // --- Etiket: tutar + yüzde ---
            var toplam = chartKategori.Series[0].Points.Sum(p => p.YValues[0]);
            if (toplam > 0)
            {
                foreach (var p in chartKategori.Series[0].Points)
                {
                    var val = p.YValues[0];
                    p.Label = string.Format(CultureInfo.CurrentCulture, "{0:C2} ({1:P1})", val, val / toplam);
                }
            }

            // --- PNG olarak kaydet (isteğe bağlı) ---
            if (PngKaydet)
            {
                try
                {
                    var dosya = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        $"KategoriGrafik_{_donem.Replace(":", "-").Replace("/", "-")}.png");
                    chartKategori.SaveImage(dosya, Charting.ChartImageFormat.Png);
                    // MessageBox.Show($"Grafik kaydedildi:\n{dosya}");
                }
                catch { /* sessiz geç */ }
            }
        }
       
        // Chart'a veri bağlamak için kullandığımız küçük DTO
        private sealed class KatData
        {
            public string Kategori { get; set; }
            public double Toplam { get; set; }
        }
    }

   
}
   



