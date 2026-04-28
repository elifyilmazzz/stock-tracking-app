namespace StockTrackingApp
{
    partial class LoginForm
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
            textUserName = new TextBox();
            textPassword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnLogin = new Button();
            panelCard = new Panel();
            label3 = new Label();
            label4 = new Label();
            panelCard.SuspendLayout();
            SuspendLayout();
            // 
            // textUserName
            // 
            textUserName.BackColor = Color.FromArgb(249, 244, 251);
            textUserName.BorderStyle = BorderStyle.None;
            textUserName.Font = new Font("Segoe UI", 11F);
            textUserName.Location = new Point(56, 170);
            textUserName.Name = "textUserName";
            textUserName.PlaceholderText = "👤 Kullanıcı adınızı giriniz...";
            textUserName.Size = new Size(294, 25);
            textUserName.TabIndex = 0;
            // 
            // textPassword
            // 
            textPassword.BackColor = Color.FromArgb(249, 244, 251);
            textPassword.BorderStyle = BorderStyle.None;
            textPassword.Font = new Font("Segoe UI", 11F);
            textPassword.Location = new Point(56, 269);
            textPassword.Name = "textPassword";
            textPassword.PlaceholderText = "🔒 Şifrenizi giriniz...";
            textPassword.Size = new Size(294, 25);
            textPassword.TabIndex = 1;
            textPassword.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Location = new Point(56, 132);
            label1.Name = "label1";
            label1.Size = new Size(103, 20);
            label1.TabIndex = 2;
            label1.Text = "Kullanıcı Adı : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Popup;
            label2.Location = new Point(56, 233);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 3;
            label2.Text = "Şifre : ";
            label2.Click += label2_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Orchid;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(56, 338);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(294, 40);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "➜ Giriş Yap";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(label4);
            panelCard.Controls.Add(label3);
            panelCard.Controls.Add(label2);
            panelCard.Controls.Add(btnLogin);
            panelCard.Controls.Add(textUserName);
            panelCard.Controls.Add(textPassword);
            panelCard.Controls.Add(label1);
            panelCard.Location = new Point(206, 26);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(415, 443);
            panelCard.TabIndex = 5;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            label3.ForeColor = Color.Orchid;
            label3.Location = new Point(56, 18);
            label3.Name = "label3";
            label3.Size = new Size(294, 37);
            label3.TabIndex = 5;
            label3.Text = "S t o k   T a k i p  S i s t e m i";
            label3.TextAlign = ContentAlignment.TopCenter;
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(110, 55);
            label4.Name = "label4";
            label4.Size = new Size(185, 25);
            label4.TabIndex = 6;
            label4.Text = "Hesabınıza giriş yapın";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 228, 242);
            ClientSize = new Size(825, 516);
            Controls.Add(panelCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stok Takip Sistemi - Giriş";
            Load += LoginForm_Load;
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textUserName;
        private TextBox textPassword;
        private Label label1;
        private Label label2;
        private Button btnLogin;
        private Panel panel1;
        private Panel panelCard;
        private Label label3;
        private Label label4;
    }
}