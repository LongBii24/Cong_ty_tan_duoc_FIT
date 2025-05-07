namespace quan_ly_hieu_thuoc.View
{
    partial class FormDuocSi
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
            pictureBox1 = new PictureBox();
            groupBox3 = new GroupBox();
            textMatKhau = new TextBox();
            textTaiKhoan = new TextBox();
            label11 = new Label();
            label10 = new Label();
            textEmail = new TextBox();
            textSoDienThoai = new TextBox();
            label9 = new Label();
            label8 = new Label();
            textDiaChi = new TextBox();
            label7 = new Label();
            dateTimePickerNgaySinh = new DateTimePicker();
            label6 = new Label();
            textTenBacSi = new TextBox();
            radioButtonNu = new RadioButton();
            radioButtonNam = new RadioButton();
            label5 = new Label();
            label4 = new Label();
            textMaBacSi = new TextBox();
            label3 = new Label();
            groupBox2 = new GroupBox();
            btnXuatExcel = new Panel();
            btnExportExcel = new Button();
            panel6 = new Panel();
            btnClear = new Button();
            panel5 = new Panel();
            btnDelete = new Button();
            panel4 = new Panel();
            btnUpdate = new Button();
            panel3 = new Panel();
            btnInsert = new Button();
            groupBox1 = new GroupBox();
            dataGridViewBacSi = new DataGridView();
            label2 = new Label();
            btnLoad = new Button();
            panel2 = new Panel();
            label1 = new Label();
            textSearch = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            btnXuatExcel.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBacSi).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(groupBox3);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnLoad);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(10, 9);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1142, 578);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.bacSi;
            pictureBox1.Location = new Point(973, 8);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(162, 110);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.GradientInactiveCaption;
            groupBox3.Controls.Add(textMatKhau);
            groupBox3.Controls.Add(textTaiKhoan);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(textEmail);
            groupBox3.Controls.Add(textSoDienThoai);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(textDiaChi);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(dateTimePickerNgaySinh);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(textTenBacSi);
            groupBox3.Controls.Add(radioButtonNu);
            groupBox3.Controls.Add(radioButtonNam);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(textMaBacSi);
            groupBox3.Controls.Add(label3);
            groupBox3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(14, 407);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(1116, 203);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông Tin Chi Tiết";
            // 
            // textMatKhau
            // 
            textMatKhau.Location = new Point(467, 133);
            textMatKhau.Name = "textMatKhau";
            textMatKhau.Size = new Size(215, 27);
            textMatKhau.TabIndex = 18;
            textMatKhau.UseSystemPasswordChar = true;
            // 
            // textTaiKhoan
            // 
            textTaiKhoan.Location = new Point(111, 133);
            textTaiKhoan.Name = "textTaiKhoan";
            textTaiKhoan.Size = new Size(215, 27);
            textTaiKhoan.TabIndex = 17;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(366, 133);
            label11.Name = "label11";
            label11.Size = new Size(75, 20);
            label11.TabIndex = 16;
            label11.Text = "Mật Khẩu:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(16, 133);
            label10.Name = "label10";
            label10.Size = new Size(76, 20);
            label10.TabIndex = 15;
            label10.Text = "Tài Khoản:";
            // 
            // textEmail
            // 
            textEmail.Location = new Point(771, 96);
            textEmail.Margin = new Padding(3, 2, 3, 2);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(330, 27);
            textEmail.TabIndex = 14;
            // 
            // textSoDienThoai
            // 
            textSoDienThoai.Location = new Point(467, 96);
            textSoDienThoai.Margin = new Padding(3, 2, 3, 2);
            textSoDienThoai.Name = "textSoDienThoai";
            textSoDienThoai.Size = new Size(215, 27);
            textSoDienThoai.TabIndex = 13;
            textSoDienThoai.TextChanged += textSoDienThoai_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(699, 98);
            label9.Name = "label9";
            label9.Size = new Size(53, 20);
            label9.TabIndex = 12;
            label9.Text = "Email: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(366, 98);
            label8.Name = "label8";
            label8.Size = new Size(104, 20);
            label8.TabIndex = 11;
            label8.Text = "Số điện thoại: ";
            // 
            // textDiaChi
            // 
            textDiaChi.Location = new Point(637, 58);
            textDiaChi.Margin = new Padding(3, 2, 3, 2);
            textDiaChi.Name = "textDiaChi";
            textDiaChi.Size = new Size(466, 27);
            textDiaChi.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(557, 61);
            label7.Name = "label7";
            label7.Size = new Size(62, 20);
            label7.TabIndex = 9;
            label7.Text = "Địa chỉ: ";
            // 
            // dateTimePickerNgaySinh
            // 
            dateTimePickerNgaySinh.Location = new Point(111, 96);
            dateTimePickerNgaySinh.Margin = new Padding(3, 2, 3, 2);
            dateTimePickerNgaySinh.Name = "dateTimePickerNgaySinh";
            dateTimePickerNgaySinh.Size = new Size(215, 27);
            dateTimePickerNgaySinh.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 98);
            label6.Name = "label6";
            label6.Size = new Size(79, 20);
            label6.TabIndex = 7;
            label6.Text = "Ngày Sinh:";
            // 
            // textTenBacSi
            // 
            textTenBacSi.Location = new Point(111, 58);
            textTenBacSi.Margin = new Padding(3, 2, 3, 2);
            textTenBacSi.Name = "textTenBacSi";
            textTenBacSi.Size = new Size(439, 27);
            textTenBacSi.TabIndex = 6;
            // 
            // radioButtonNu
            // 
            radioButtonNu.AutoSize = true;
            radioButtonNu.Location = new Point(699, 26);
            radioButtonNu.Margin = new Padding(3, 2, 3, 2);
            radioButtonNu.Name = "radioButtonNu";
            radioButtonNu.Size = new Size(47, 24);
            radioButtonNu.TabIndex = 5;
            radioButtonNu.TabStop = true;
            radioButtonNu.Text = "Nữ";
            radioButtonNu.UseVisualStyleBackColor = true;
            // 
            // radioButtonNam
            // 
            radioButtonNam.AutoSize = true;
            radioButtonNam.Location = new Point(576, 27);
            radioButtonNam.Margin = new Padding(3, 2, 3, 2);
            radioButtonNam.Name = "radioButtonNam";
            radioButtonNam.Size = new Size(59, 24);
            radioButtonNam.TabIndex = 4;
            radioButtonNam.TabStop = true;
            radioButtonNam.Text = "Nam";
            radioButtonNam.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(430, 28);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 3;
            label5.Text = "Giới tính: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 61);
            label4.Name = "label4";
            label4.Size = new Size(91, 20);
            label4.TabIndex = 2;
            label4.Text = "Tên Dược Sĩ:";
            // 
            // textMaBacSi
            // 
            textMaBacSi.BackColor = SystemColors.ButtonHighlight;
            textMaBacSi.Enabled = false;
            textMaBacSi.Location = new Point(111, 26);
            textMaBacSi.Margin = new Padding(3, 2, 3, 2);
            textMaBacSi.Name = "textMaBacSi";
            textMaBacSi.ReadOnly = true;
            textMaBacSi.Size = new Size(215, 27);
            textMaBacSi.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 28);
            label3.Name = "label3";
            label3.Size = new Size(89, 20);
            label3.TabIndex = 0;
            label3.Text = "Mã Dược Sĩ:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnXuatExcel);
            groupBox2.Controls.Add(panel6);
            groupBox2.Controls.Add(panel5);
            groupBox2.Controls.Add(panel4);
            groupBox2.Controls.Add(panel3);
            groupBox2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(897, 172);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(233, 178);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chức Năng";
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Controls.Add(btnExportExcel);
            btnXuatExcel.Location = new Point(28, 122);
            btnXuatExcel.Margin = new Padding(3, 2, 3, 2);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(189, 32);
            btnXuatExcel.TabIndex = 6;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackColor = SystemColors.GradientInactiveCaption;
            btnExportExcel.Location = new Point(3, 2);
            btnExportExcel.Margin = new Padding(3, 2, 3, 2);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(184, 28);
            btnExportExcel.TabIndex = 0;
            btnExportExcel.Text = "Export to Excel";
            btnExportExcel.UseVisualStyleBackColor = false;
            btnExportExcel.Click += button1_Click;
            // 
            // panel6
            // 
            panel6.Controls.Add(btnClear);
            panel6.Location = new Point(130, 77);
            panel6.Margin = new Padding(3, 2, 3, 2);
            panel6.Name = "panel6";
            panel6.Size = new Size(89, 32);
            panel6.TabIndex = 5;
            // 
            // btnClear
            // 
            btnClear.BackColor = SystemColors.GradientInactiveCaption;
            btnClear.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(3, 2);
            btnClear.Margin = new Padding(3, 2, 3, 2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(84, 27);
            btnClear.TabIndex = 0;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // panel5
            // 
            panel5.Controls.Add(btnDelete);
            panel5.Location = new Point(25, 77);
            panel5.Margin = new Padding(3, 2, 3, 2);
            panel5.Name = "panel5";
            panel5.Size = new Size(89, 32);
            panel5.TabIndex = 6;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.GradientInactiveCaption;
            btnDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(3, 2);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(84, 27);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(btnUpdate);
            panel4.Location = new Point(130, 32);
            panel4.Margin = new Padding(3, 2, 3, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(89, 32);
            panel4.TabIndex = 5;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.GradientInactiveCaption;
            btnUpdate.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(3, 2);
            btnUpdate.Margin = new Padding(3, 2, 3, 2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(84, 27);
            btnUpdate.TabIndex = 0;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnInsert);
            panel3.Location = new Point(25, 32);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(89, 32);
            panel3.TabIndex = 4;
            // 
            // btnInsert
            // 
            btnInsert.BackColor = SystemColors.GradientInactiveCaption;
            btnInsert.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInsert.Location = new Point(3, 2);
            btnInsert.Margin = new Padding(3, 2, 3, 2);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(84, 27);
            btnInsert.TabIndex = 0;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.GradientInactiveCaption;
            groupBox1.Controls.Add(dataGridViewBacSi);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(14, 100);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(878, 297);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh Sách Dược Sĩ";
            // 
            // dataGridViewBacSi
            // 
            dataGridViewBacSi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBacSi.Location = new Point(16, 22);
            dataGridViewBacSi.Margin = new Padding(3, 2, 3, 2);
            dataGridViewBacSi.Name = "dataGridViewBacSi";
            dataGridViewBacSi.RowHeadersWidth = 51;
            dataGridViewBacSi.Size = new Size(843, 262);
            dataGridViewBacSi.TabIndex = 0;
            dataGridViewBacSi.CellClick += dataGridViewBacSi_CellClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(780, 32);
            label2.Name = "label2";
            label2.Size = new Size(187, 25);
            label2.TabIndex = 2;
            label2.Text = "  Thông Tin Dược Sĩ";
            label2.Click += label2_Click;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.GradientInactiveCaption;
            btnLoad.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLoad.Location = new Point(14, 27);
            btnLoad.Margin = new Padding(3, 2, 3, 2);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(236, 35);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Load Data";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.GradientInactiveCaption;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(textSearch);
            panel2.Location = new Point(290, 27);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(479, 35);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 8);
            label1.Name = "label1";
            label1.Size = new Size(60, 21);
            label1.TabIndex = 2;
            label1.Text = "Search:";
            // 
            // textSearch
            // 
            textSearch.Location = new Point(85, 9);
            textSearch.Margin = new Padding(3, 2, 3, 2);
            textSearch.Name = "textSearch";
            textSearch.Size = new Size(389, 23);
            textSearch.TabIndex = 1;
            textSearch.TextChanged += textSearch_TextChanged;
            // 
            // FormDuocSi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1163, 578);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormDuocSi";
            Text = "FormDuocSi";
            Load += FormDuocSi_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            btnXuatExcel.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewBacSi).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnLoad;
        private Panel panel2;
        private TextBox textSearch;
        private Label label2;
        private GroupBox groupBox1;
        private DataGridView dataGridViewBacSi;
        private GroupBox groupBox2;
        private Button btnInsert;
        private Panel panel6;
        private Button btnClear;
        private Panel panel5;
        private Button btnDelete;
        private Panel panel4;
        private Button btnUpdate;
        private Panel panel3;
        private GroupBox groupBox3;
        private Label label5;
        private Label label4;
        private TextBox textMaBacSi;
        private Label label3;
        private RadioButton radioButtonNu;
        private RadioButton radioButtonNam;
        private TextBox textTenBacSi;
        private DateTimePicker dateTimePickerNgaySinh;
        private Label label6;
        private TextBox textDiaChi;
        private Label label7;
        private TextBox textEmail;
        private TextBox textSoDienThoai;
        private Label label9;
        private Label label8;
        private Label label1;
        private Panel btnXuatExcel;
        private PictureBox pictureBox1;
        private Button btnExportExcel;
        private TextBox textMatKhau;
        private TextBox textTaiKhoan;
        private Label label11;
        private Label label10;
    }
}