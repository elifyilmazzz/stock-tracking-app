using StockTrackingApp.Data;
using StockTrackingApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace StockTrackingApp
{
    public partial class ProductForm : Form
    {
        public ProductForm()
        {
            InitializeComponent();
        }


        private void LoadProducts()
        {
            using (var db = new AppDbContext())
            {
                dataGridView1.DataSource = db.Products.ToList();
            }
        }

        private void AddDefaultCategories()
        {
            using (var db = new AppDbContext())
            {
                if (!db.Categories.Any())
                {
                    db.Categories.Add(new Category { Name = "Elektronik" });
                    db.Categories.Add(new Category { Name = "Gıda" });
                    db.Categories.Add(new Category { Name = "Kıyafet" });

                    db.SaveChanges();
                }
            }
        }

        private void LoadCategories()
        {
            using (var db = new AppDbContext())
            {
                cmbCategory.DataSource = db.Categories.ToList();
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "Id";
            }
        }
        //LINQ İLE FİLTRE
        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var list = db.Products
                             .Where(p => p.Name.Contains(textSearch.Text))
                             .ToList();

                dataGridView1.DataSource = list;

            }
        }
        private void textName_TextChanged(object sender, EventArgs e)
        {

        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            AddDefaultCategories();
            LoadCategories();
            LoadProducts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                Product p = new Product()
                {
                    Name = textName.Text,
                    StockQuantity = int.Parse(textStock.Text),
                    Price = decimal.Parse(textPrice.Text),
                    CategoryId = (int)cmbCategory.SelectedValue
                };

                db.Products.Add(p);
                db.SaveChanges();

                MessageBox.Show("Ürün eklendi!");

                LoadProducts();
            }

            //BOŞ VERİ KONTROLÜ
            if (string.IsNullOrWhiteSpace(textName.Text))
            {
                MessageBox.Show("Ürün adı boş olamaz!");
                return;
            }

            //SAYISAL HATA ÖNLEME
            int stock;
            if (!int.TryParse(textStock.Text, out stock))
            {
                MessageBox.Show("Stok sayısı hatalı!");
                return;
            }

            //SİLMEDEN ÖNCE ONAY
            // if (MessageBox.Show("Silmek istediğine emin misin?", "Onay",
            //MessageBoxButtons.YesNo) == DialogResult.Yes)
            {

            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textName.Text = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
            textStock.Text = dataGridView1.CurrentRow.Cells["StockQuantity"].Value.ToString();
            textPrice.Text = dataGridView1.CurrentRow.Cells["Price"].Value.ToString();
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                int id = (int)dataGridView1.CurrentRow.Cells["Id"].Value;

                var product = db.Products.Find(id);
                db.Products.Remove(product);
                db.SaveChanges();

                MessageBox.Show("Silindi!");

                LoadProducts();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                int id = (int)dataGridView1.CurrentRow.Cells["Id"].Value;

                var product = db.Products.Find(id);

                product.Name = textName.Text;
                product.StockQuantity = int.Parse(textStock.Text);
                product.Price = decimal.Parse(textPrice.Text);
                product.CategoryId = (int)cmbCategory.SelectedValue;

                db.SaveChanges();

                MessageBox.Show("Güncellendi!");

                LoadProducts();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ReportForm frm = new ReportForm();
            frm.Show();
        }

        
    }
}
