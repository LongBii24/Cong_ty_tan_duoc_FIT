namespace quan_ly_hieu_thuoc
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            userText = new TextBox();
            passText = new TextBox();
            btnLogin = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            btnHelp = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // userText
            // 
            userText.ForeColor = SystemColors.InactiveCaption;
            userText.Location = new Point(373, 90);
            userText.Margin = new Padding(3, 2, 3, 2);
            userText.Name = "userText";
            userText.Size = new Size(210, 23);
            userText.TabIndex = 3;
            userText.Text = "User";
            userText.Enter += userText_Enter;
            userText.Leave += userText_Leave;
            // 
            // passText
            // 
            passText.ForeColor = SystemColors.InactiveCaption;
            passText.Location = new Point(373, 126);
            passText.Margin = new Padding(3, 2, 3, 2);
            passText.Name = "passText";
            passText.Size = new Size(210, 23);
            passText.TabIndex = 4;
            passText.Text = "Password";
            passText.UseSystemPasswordChar = true;
            passText.TextChanged += passText_TextChanged;
            passText.Enter += passText_Enter;
            passText.KeyDown += passText_KeyDown;
            passText.Leave += passText_Leave;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.GradientInactiveCaption;
            btnLogin.Location = new Point(373, 165);
            btnLogin.Margin = new Padding(3, 2, 3, 2);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(210, 30);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(411, 28);
            label1.Name = "label1";
            label1.Size = new Size(139, 50);
            label1.TabIndex = 7;
            label1.Text = " ĐĂNG NHẬP\r\nNGƯỜI DÙNG";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.userBig;
            pictureBox1.Location = new Point(63, 28);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(163, 144);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.user;
            pictureBox2.Location = new Point(319, 84);
            pictureBox2.Margin = new Padding(3, 2, 3, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(37, 32);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.password;
            pictureBox3.Location = new Point(319, 120);
            pictureBox3.Margin = new Padding(3, 2, 3, 2);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(37, 32);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 10;
            pictureBox3.TabStop = false;
            // 
            // btnHelp
            // 
            btnHelp.BackColor = SystemColors.Control;
            btnHelp.Location = new Point(373, 209);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(210, 30);
            btnHelp.TabIndex = 11;
            btnHelp.Text = "Hỗ Trợ";
            btnHelp.UseVisualStyleBackColor = false;
            btnHelp.Click += btnHelp_Click;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(609, 263);
            Controls.Add(btnHelp);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(btnLogin);
            Controls.Add(passText);
            Controls.Add(userText);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormLogin";
            Text = "Cửa sổ đăng nhập";
            Load += FormLogin_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox userText;
        private TextBox passText;
        private Button btnLogin;
        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Button btnHelp;
    }
}
