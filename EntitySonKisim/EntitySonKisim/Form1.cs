using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace EntitySonKisim
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
       DbSinavOgrenciEntities db=new DbSinavOgrenciEntities();
        private void Button1_Click(object sender, EventArgs e)
        {
              var degerler=db.TBLOGRENCI.OrderBy(x=> x.SEHIR).GroupBy(y=>y.SEHIR).Select(z=> new
                    { şehir = z.Key,toplam = z.Count()});
            dataGridView1.DataSource = degerler.ToList();

        }
    }
}
