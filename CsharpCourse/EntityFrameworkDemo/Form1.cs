using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EntityFrameworkDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        UyeDal _uyeDal=new UyeDal();
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadUyeler();
        }

        private void LoadUyeler()
        {
            dgwProducts.DataSource = _uyeDal.GetAll();
        }

        //private void SearchProducts(string key)
        //{
        //   //var result= _productDal.GetAll().Where(p =>p.Name.ToLower().Contains(key.ToLower())).ToList();
        //   var result=_uyeDal.GetByName(key);
        //    dgwProducts.DataSource = result;
        //}

        //private void BtnAdd_Click(object sender, EventArgs e)
        //{
        //    _productDal.Add(new Uye
        //    {
        //        Name=tbxName.Text,
        //        UnitPrice=Convert.ToDecimal(tbxUnitPrice.Text),
        //        StockAmount=Convert.ToInt32(tbxStockAmount.Text),

        //    });
        //    LoadProducts();
        //    MessageBox.Show("Added!");
            
        //}
       

        //private void BtnUpdate_Click(object sender, EventArgs e)
        //{
        //    _productDal.Update(new Product
        //    {
        //        Id = Convert.ToInt32(dgwProducts.CurrentRow.Cells[0].Value),
        //        Name = tbxnameUpdate.Text,
        //        UnitPrice = Convert.ToDecimal(tbxunitPriceUpdate.Text),
        //        StockAmount = Convert.ToInt32(tbxstockAmountUpdate.Text)
        //    });
        //    LoadProducts();
        //    MessageBox.Show("Updated!");
        //}

        //private void DgwProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    tbxnameUpdate.Text = dgwProducts.CurrentRow.Cells[1].Value.ToString();
        //    tbxunitPriceUpdate.Text = dgwProducts.CurrentRow.Cells[2].Value.ToString();
        //    tbxstockAmountUpdate.Text = dgwProducts.CurrentRow.Cells[3].Value.ToString();
        //}

        //private void BtnDelete_Click(object sender, EventArgs e)
        //{
        //    _productDal.Delete(new Product{
        //        Id= Convert.ToInt32(dgwProducts.CurrentRow.Cells[0].Value),

        //    });
        //    LoadProducts();
        //    MessageBox.Show("Deleted!");
        //}

        //private void TbxSearch_TextChanged(object sender, EventArgs e)
        //{
        //    SearchProducts(tbxSearch.Text);
        //}

        //private void BtnGetById_Click(object sender, EventArgs e)
        //{
        //    _productDal.GetById(1);
        //}
    }
}
