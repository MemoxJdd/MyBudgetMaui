using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdoNetDemo1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        ProductDal _productDal = new ProductDal();
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            dgwProducts.DataSource = _productDal.GetAll();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
           
            _productDal.Add(new Product
            {
                Name=tbxName.Text,
                UnitPrice=Convert.ToDecimal(tbxUnitPrice.Text),
                StockAmount=Convert.ToInt32(tbxStockAmount.Text)
            });
           LoadProducts();
            MessageBox.Show("Product Added!");
        }

        private void DgwProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tbxnameUpdate.Text = dgwProducts.CurrentRow.Cells[1].Value.ToString();
            tbxunitPriceUpdate.Text= dgwProducts.CurrentRow.Cells[2].Value.ToString();
            tbxstockAmountUpdate.Text= dgwProducts.CurrentRow.Cells[3].Value.ToString();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            Product product = new Product 
            {
                Id = Convert.ToInt32(dgwProducts.CurrentRow.Cells[0].Value),
                Name = tbxnameUpdate.Text,
                UnitPrice =Convert.ToDecimal(tbxunitPriceUpdate.Text),
                StockAmount = Convert.ToInt32(tbxstockAmountUpdate.Text)

            };
            _productDal.Update(product);
            LoadProducts();
            MessageBox.Show("Product Updated!");

        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgwProducts.CurrentRow.Cells[0].Value);
            _productDal.Delete(id);
            LoadProducts();
            MessageBox.Show("Deleted!");
        }
    }
}
