using StockTrackingApp.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StockTrackingApp
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();

        }

        private void ReportForm_Load(object sender, EventArgs e)
        {

            using (var db = new AppDbContext())


            {

                // 1. Toplam ürün sayısı
                int totalProducts = db.Products.Count();
                lblTotalProducts.Text = totalProducts.ToString();

                // 2. Toplam stok
                int totalStock = db.Products.Sum(p => p.StockQuantity);
                lblTotalStock.Text = totalStock.ToString();

                // 3. Toplam stok değeri
                decimal totalValue = db.Products
                    .Sum(p => p.StockQuantity * p.Price);

                lblTotalValue.Text = totalValue.ToString("N0") + " ₺";

                var categoryData = db.Products
    .GroupBy(p => p.Category.Name)
    .Select(g => new
    {
        Kategori = g.Key,
        UrunSayisi = g.Count(),
        ToplamStok = g.Sum(x => x.StockQuantity),
        ToplamDeger = g.Sum(x => x.StockQuantity * x.Price)
    })
    .ToList();

                dataGridView1.DataSource = categoryData;
                
            }
        }

        
    }
}
