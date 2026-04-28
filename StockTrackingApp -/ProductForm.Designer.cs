namespace StockTrackingApp
{
    partial class ProductForm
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
            textName = new TextBox();
            textPrice = new TextBox();
            textStock = new TextBox();
            cmbCategory = new ComboBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textSearch = new TextBox();
            label4 = new Label();
            panel1 = new Panel();
            panel3 = new Panel();
            button1 = new Button();
            label7 = new Label();
            panel2 = new Panel();
            label6 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // textName
            // 
            textName.BackColor = Color.FromArgb(249, 244, 251);
            textName.Location = new Point(15, 45);
            textName.Name = "textName";
            textName.PlaceholderText = "Ürün adı giriniz...";
            textName.Size = new Size(140, 25);
            textName.TabIndex = 0;
            textName.TextChanged += textName_TextChanged;
            // 
            // textPrice
            // 
            textPrice.BackColor = Color.FromArgb(249, 244, 251);
            textPrice.Location = new Point(480, 45);
            textPrice.Name = "textPrice";
            textPrice.PlaceholderText = "Fiyat giriniz...";
            textPrice.Size = new Size(140, 25);
            textPrice.TabIndex = 1;
            // 
            // textStock
            // 
            textStock.BackColor = Color.FromArgb(249, 244, 251);
            textStock.Location = new Point(250, 45);
            textStock.Name = "textStock";
            textStock.PlaceholderText = "Stok giriniz...";
            textStock.Size = new Size(140, 25);
            textStock.TabIndex = 2;
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.FromArgb(249, 244, 251);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(15, 127);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(169, 25);
            cmbCategory.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Orchid;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = SystemColors.ActiveCaptionText;
            btnAdd.Location = new Point(240, 125);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 33);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "➕  Ekle";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Orchid;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(528, 125);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 33);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "🗑️ Sil";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Orchid;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Location = new Point(384, 125);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 33);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "✏️ Güncelle";
            btnUpdate.TextAlign = ContentAlignment.MiddleLeft;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.LightGray;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(15, 16);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(647, 129);
            dataGridView1.TabIndex = 7;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 19);
            label1.Name = "label1";
            label1.Size = new Size(64, 19);
            label1.TabIndex = 8;
            label1.Text = "Ürün Adı";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(250, 19);
            label2.Name = "label2";
            label2.Size = new Size(36, 19);
            label2.TabIndex = 9;
            label2.Text = "Stok";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(480, 19);
            label3.Name = "label3";
            label3.Size = new Size(38, 19);
            label3.TabIndex = 10;
            label3.Text = "Fiyat";
            label3.Click += label3_Click;
            // 
            // textSearch
            // 
            textSearch.BackColor = Color.FromArgb(249, 244, 251);
            textSearch.Location = new Point(98, 10);
            textSearch.Name = "textSearch";
            textSearch.Size = new Size(514, 25);
            textSearch.TabIndex = 11;
            textSearch.TextAlign = HorizontalAlignment.Right;
            textSearch.TextChanged += textSearch_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 10);
            label4.Name = "label4";
            label4.Size = new Size(41, 19);
            label4.TabIndex = 12;
            label4.Text = "Ara : ";
            label4.Click += label4_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(textSearch);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(81, 19);
            panel1.Name = "panel1";
            panel1.Size = new Size(732, 516);
            panel1.TabIndex = 13;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightGray;
            panel3.Controls.Add(button1);
            panel3.Controls.Add(dataGridView1);
            panel3.Location = new Point(25, 307);
            panel3.Name = "panel3";
            panel3.Size = new Size(678, 184);
            panel3.TabIndex = 16;
            // 
            // button1
            // 
            button1.BackColor = Color.Orchid;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(542, 148);
            button1.Name = "button1";
            button1.Size = new Size(120, 33);
            button1.TabIndex = 17;
            button1.Text = "\U0001f9fe Raporlar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label7
            // 
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label7.ForeColor = Color.Orchid;
            label7.Location = new Point(25, 277);
            label7.Name = "label7";
            label7.Size = new Size(126, 27);
            label7.TabIndex = 15;
            label7.Text = "Ürün Listesi";
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.Controls.Add(label6);
            panel2.Controls.Add(btnDelete);
            panel2.Controls.Add(btnUpdate);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(cmbCategory);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnAdd);
            panel2.Controls.Add(textName);
            panel2.Controls.Add(textPrice);
            panel2.Controls.Add(textStock);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(25, 80);
            panel2.Name = "panel2";
            panel2.Size = new Size(678, 184);
            panel2.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 101);
            label6.Name = "label6";
            label6.Size = new Size(60, 19);
            label6.TabIndex = 16;
            label6.Text = "Kategori";
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.ForeColor = Color.Orchid;
            label5.Location = new Point(25, 50);
            label5.Name = "label5";
            label5.Size = new Size(126, 27);
            label5.TabIndex = 1;
            label5.Text = "Ürün Bilgileri";
            // 
            // ProductForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(255, 228, 242);
            ClientSize = new Size(896, 547);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F);
            Name = "ProductForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stok Takip Sistemi";
            Load += ProductForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textName;
        private TextBox textPrice;
        private TextBox textStock;
        private ComboBox cmbCategory;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnUpdate;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textSearch;
        private Label label4;
        private Panel panel1;
        private Panel panel2;
        private Label label5;
        private Label label7;
        private Label label6;
        private Panel panel3;
        private Button button1;
    }
}