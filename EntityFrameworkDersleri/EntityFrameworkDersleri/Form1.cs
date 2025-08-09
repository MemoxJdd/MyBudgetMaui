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
namespace EntityFrameworkDersleri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnDersListesi_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=MEMOX;Initial Catalog=Ogrenci;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("select * from tbldersler",conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private DataGridView GetDataGridView1()
        {
            return dataGridView1;
        }

        private void BtnOgrenciListele_Click(object sender, EventArgs e, DataGridView dataGridView1)
        {
            OgrenciEntities db=new OgrenciEntities();
            dataGridView1.DataSource = db.TBLOGRENCI.ToList();

        }
    }
}
