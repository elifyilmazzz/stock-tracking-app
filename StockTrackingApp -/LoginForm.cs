using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StockTrackingApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();


        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = textUserName.Text;
            string password = textPassword.Text;

            // basit login
            if (username == "admin" && password == "1234")
            {
                ProductForm frm = new ProductForm();
                frm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı giriş!");
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            panelCard.Left = (this.ClientSize.Width - panelCard.Width) / 2;
            panelCard.Top = (this.ClientSize.Height - panelCard.Height) / 2;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
