namespace quan_ly_hieu_thuoc.View
{
    partial class FormKhachHang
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
            label2 = new Label();
            pictureBox1 = new PictureBox();
            groupBox3 = new GroupBox();
            label8 = new Label();
            txtEmail = new TextBox();
            label9 = new Label();
            txtSdt = new TextBox();
            dtpKH = new DateTimePicker();
            label7 = new Label();
            txtDiaChi = new TextBox();
            label6 = new Label();
            chkNu = new CheckBox();
            chkNam = new CheckBox();
            label5 = new Label();
            txtTenKhachHang = new TextBox();
            label4 = new Label();
            txtMaKH = new TextBox();
            label3 = new Label();
            groupBox2 = new GroupBox();
            btnInsert = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            groupBox1 = new GroupBox();
            dataGridViewKH = new DataGridView();
            panel2 = new Panel();
            txtLoadData = new TextBox();
            label1 = new Label();
            btnLoadData = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKH).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(groupBox3);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(btnLoadData);
            panel1.Location = new Point(1, 2);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1162, 557);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(808, 34);
            label2.Name = "label2";
            label2.Size = new Size(183, 21);
            label2.TabIndex = 7;
            label2.Text = "Thông Tin Khách Hàng";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.khachhang;
            pictureBox1.Location = new Point(1030, 7);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(109, 82);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.GradientInactiveCaption;
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(txtEmail);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(txtSdt);
            groupBox3.Controls.Add(dtpKH);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(txtDiaChi);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(chkNu);
            groupBox3.Controls.Add(chkNam);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(txtTenKhachHang);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(txtMaKH);
            groupBox3.Controls.Add(label3);
            groupBox3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(22, 372);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(1117, 176);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông Tin Chi Tiết";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(627, 105);
            label8.Name = "label8";
            label8.Size = new Size(109, 20);
            label8.TabIndex = 15;
            label8.Text = "Số Điện Thoại :";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(154, 141);
            txtEmail.Margin = new Padding(3, 2, 3, 2);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(413, 27);
            txtEmail.TabIndex = 14;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(21, 141);
            label9.Name = "label9";
            label9.Size = new Size(53, 20);
            label9.TabIndex = 13;
            label9.Text = "Email :";
            // 
            // txtSdt
            // 
            txtSdt.Location = new Point(750, 103);
            txtSdt.Margin = new Padding(3, 2, 3, 2);
            txtSdt.Name = "txtSdt";
            txtSdt.Size = new Size(252, 27);
            txtSdt.TabIndex = 12;
            // 
            // dtpKH
            // 
            dtpKH.Location = new Point(154, 101);
            dtpKH.Margin = new Padding(3, 2, 3, 2);
            dtpKH.Name = "dtpKH";
            dtpKH.Size = new Size(237, 27);
            dtpKH.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(21, 105);
            label7.Name = "label7";
            label7.Size = new Size(83, 20);
            label7.TabIndex = 9;
            label7.Text = "Ngày Sinh :";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(747, 64);
            txtDiaChi.Margin = new Padding(3, 2, 3, 2);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(336, 27);
            txtDiaChi.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(627, 67);
            label6.Name = "label6";
            label6.Size = new Size(64, 20);
            label6.TabIndex = 7;
            label6.Text = "Địa Chỉ :";
            // 
            // chkNu
            // 
            chkNu.AutoSize = true;
            chkNu.Location = new Point(886, 22);
            chkNu.Margin = new Padding(3, 2, 3, 2);
            chkNu.Name = "chkNu";
            chkNu.Size = new Size(48, 24);
            chkNu.TabIndex = 6;
            chkNu.Text = "Nữ";
            chkNu.UseVisualStyleBackColor = true;
            // 
            // chkNam
            // 
            chkNam.AutoSize = true;
            chkNam.Location = new Point(750, 22);
            chkNam.Margin = new Padding(3, 2, 3, 2);
            chkNam.Name = "chkNam";
            chkNam.Size = new Size(60, 24);
            chkNam.TabIndex = 5;
            chkNam.Text = "Nam";
            chkNam.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(627, 22);
            label5.Name = "label5";
            label5.Size = new Size(79, 20);
            label5.TabIndex = 4;
            label5.Text = "Giới Tính : ";
            // 
            // txtTenKhachHang
            // 
            txtTenKhachHang.Location = new Point(154, 64);
            txtTenKhachHang.Margin = new Padding(3, 2, 3, 2);
            txtTenKhachHang.Name = "txtTenKhachHang";
            txtTenKhachHang.Size = new Size(413, 27);
            txtTenKhachHang.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 67);
            label4.Name = "label4";
            label4.Size = new Size(123, 20);
            label4.TabIndex = 2;
            label4.Text = "Tên Khách Hàng :";
            // 
            // txtMaKH
            // 
            txtMaKH.Enabled = false;
            txtMaKH.Location = new Point(154, 26);
            txtMaKH.Margin = new Padding(3, 2, 3, 2);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(252, 27);
            txtMaKH.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 28);
            label3.Name = "label3";
            label3.Size = new Size(121, 20);
            label3.TabIndex = 0;
            label3.Text = "Mã Khách Hàng :";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnInsert);
            groupBox2.Controls.Add(btnClear);
            groupBox2.Controls.Add(btnDelete);
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(872, 142);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(258, 155);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chức Năng";
            // 
            // btnInsert
            // 
            btnInsert.BackColor = SystemColors.GradientInactiveCaption;
            btnInsert.FlatAppearance.MouseOverBackColor = Color.LightCoral;
            btnInsert.Location = new Point(27, 45);
            btnInsert.Margin = new Padding(3, 2, 3, 2);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(90, 28);
            btnInsert.TabIndex = 5;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = SystemColors.GradientInactiveCaption;
            btnClear.FlatAppearance.MouseOverBackColor = Color.LightCoral;
            btnClear.Location = new Point(142, 94);
            btnClear.Margin = new Padding(3, 2, 3, 2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(90, 28);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.GradientInactiveCaption;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.LightCoral;
            btnDelete.Location = new Point(27, 94);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 28);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.GradientInactiveCaption;
            btnUpdate.FlatAppearance.MouseOverBackColor = Color.LightCoral;
            btnUpdate.Location = new Point(142, 45);
            btnUpdate.Margin = new Padding(3, 2, 3, 2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(90, 28);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.GradientInactiveCaption;
            groupBox1.Controls.Add(dataGridViewKH);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(18, 83);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(831, 274);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh Sách Khách Hàng";
            // 
            // dataGridViewKH
            // 
            dataGridViewKH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewKH.Location = new Point(14, 24);
            dataGridViewKH.Margin = new Padding(3, 2, 3, 2);
            dataGridViewKH.Name = "dataGridViewKH";
            dataGridViewKH.RowHeadersWidth = 51;
            dataGridViewKH.Size = new Size(804, 243);
            dataGridViewKH.TabIndex = 0;
            dataGridViewKH.CellContentClick += dataGridViewKH_CellContentClick;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.GradientInactiveCaption;
            panel2.Controls.Add(txtLoadData);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(290, 27);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(486, 35);
            panel2.TabIndex = 1;
            // 
            // txtLoadData
            // 
            txtLoadData.Location = new Point(91, 8);
            txtLoadData.Margin = new Padding(3, 2, 3, 2);
            txtLoadData.Name = "txtLoadData";
            txtLoadData.Size = new Size(389, 23);
            txtLoadData.TabIndex = 1;
            txtLoadData.TextChanged += txtLoadData_TextChanged;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 4);
            label1.Name = "label1";
            label1.Size = new Size(72, 19);
            label1.TabIndex = 0;
            label1.Text = "Search :";
            // 
            // btnLoadData
            // 
            btnLoadData.BackColor = SystemColors.GradientInactiveCaption;
            btnLoadData.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLoadData.Location = new Point(14, 27);
            btnLoadData.Margin = new Padding(3, 2, 3, 2);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(236, 35);
            btnLoadData.TabIndex = 0;
            btnLoadData.Text = "Load Data";
            btnLoadData.UseVisualStyleBackColor = false;
            btnLoadData.Click += btnLoadData_Click;
            // 
            // FormKhachHang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1163, 561);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormKhachHang";
            Text = "FormKhachHang";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewKH).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnLoadData;
        private Panel panel2;
        private Label label1;
        private TextBox txtLoadData;
        private GroupBox groupBox1;
        private DataGridView dataGridViewKH;
        private GroupBox groupBox2;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private GroupBox groupBox3;
        private TextBox txtMaKH;
        private Label label3;
        private TextBox txtTenKhachHang;
        private Label label4;
        private CheckBox chkNu;
        private CheckBox chkNam;
        private Label label5;
        private Label label7;
        private TextBox txtDiaChi;
        private Label label6;
        private DateTimePicker dtpKH;
        private TextBox txtEmail;
        private Label label9;
        private TextBox txtSdt;
        private Label label8;
        private Button btnInsert;
        private PictureBox pictureBox1;
        private Label label2;
    }
}