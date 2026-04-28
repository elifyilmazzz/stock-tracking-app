namespace StockTrackingApp
{
    partial class ReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel3 = new Panel();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            panel7 = new Panel();
            label3 = new Label();
            lblTotalValue = new Label();
            panel6 = new Panel();
            label2 = new Label();
            lblTotalStock = new Label();
            panel5 = new Panel();
            lblTotalProducts = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(38, 25);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(696, 364);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightGray;
            panel3.Controls.Add(label4);
            panel3.Controls.Add(dataGridView1);
            panel3.Location = new Point(44, 182);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(595, 166);
            panel3.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.ForeColor = Color.Orchid;
            label4.Location = new Point(168, 8);
            label4.Name = "label4";
            label4.Size = new Size(212, 19);
            label4.TabIndex = 1;
            label4.Text = "Kategoriye göre ürün dağılımı";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Gray;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(50, 38);
            dataGridView1.Margin = new Padding(3, 2, 3, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(477, 108);
            dataGridView1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.Controls.Add(panel7);
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(panel5);
            panel2.Location = new Point(44, 22);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(595, 113);
            panel2.TabIndex = 1;
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(249, 244, 251);
            panel7.Controls.Add(label3);
            panel7.Controls.Add(lblTotalValue);
            panel7.Location = new Point(404, 17);
            panel7.Margin = new Padding(3, 2, 3, 2);
            panel7.Name = "panel7";
            panel7.Size = new Size(171, 84);
            panel7.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.Orchid;
            label3.Location = new Point(11, 10);
            label3.Name = "label3";
            label3.Size = new Size(142, 19);
            label3.TabIndex = 2;
            label3.Text = "Toplam Stok Değeri";
            // 
            // lblTotalValue
            // 
            lblTotalValue.AutoSize = true;
            lblTotalValue.ForeColor = SystemColors.ControlDarkDark;
            lblTotalValue.Location = new Point(57, 42);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(13, 15);
            lblTotalValue.TabIndex = 1;
            lblTotalValue.Text = "0";
            lblTotalValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(249, 244, 251);
            panel6.Controls.Add(label2);
            panel6.Controls.Add(lblTotalStock);
            panel6.Location = new Point(210, 17);
            panel6.Margin = new Padding(3, 2, 3, 2);
            panel6.Name = "panel6";
            panel6.Size = new Size(171, 84);
            panel6.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.Orchid;
            label2.Location = new Point(17, 10);
            label2.Name = "label2";
            label2.Size = new Size(135, 19);
            label2.TabIndex = 1;
            label2.Text = "Toplam Stok Sayısı";
            // 
            // lblTotalStock
            // 
            lblTotalStock.AutoSize = true;
            lblTotalStock.ForeColor = SystemColors.ControlDarkDark;
            lblTotalStock.Location = new Point(74, 42);
            lblTotalStock.Name = "lblTotalStock";
            lblTotalStock.Size = new Size(13, 15);
            lblTotalStock.TabIndex = 0;
            lblTotalStock.Text = "0";
            lblTotalStock.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(249, 244, 251);
            panel5.Controls.Add(lblTotalProducts);
            panel5.Controls.Add(label1);
            panel5.Location = new Point(21, 17);
            panel5.Margin = new Padding(3, 2, 3, 2);
            panel5.Name = "panel5";
            panel5.Size = new Size(171, 84);
            panel5.TabIndex = 0;
            // 
            // lblTotalProducts
            // 
            lblTotalProducts.AutoSize = true;
            lblTotalProducts.ForeColor = SystemColors.ControlDarkDark;
            lblTotalProducts.Location = new Point(74, 42);
            lblTotalProducts.Name = "lblTotalProducts";
            lblTotalProducts.Size = new Size(13, 15);
            lblTotalProducts.TabIndex = 2;
            lblTotalProducts.Text = "0";
            lblTotalProducts.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.Orchid;
            label1.Location = new Point(16, 10);
            label1.Name = "label1";
            label1.Size = new Size(137, 19);
            label1.TabIndex = 1;
            label1.Text = "Toplam Ürün Sayısı";
            // 
            // ReportForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(255, 228, 242);
            ClientSize = new Size(785, 417);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ReportForm";
            Text = "Raporlar";
            Load += ReportForm_Load;
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dataGridView1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel7;
        private Panel panel6;
        private Panel panel5;
        private Label lblTotalProducts;
        private Label label1;
        private Label lblTotalValue;
        private Label lblTotalStock;
        private Label label3;
        private Label label2;
        private Label label4;
    }
}