namespace quan_ly_hieu_thuoc.View
{
    partial class FormNhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNhanVien));
            panel1 = new Panel();
            groupBox2 = new GroupBox();
            btnImportExcel = new Button();
            btnExportExcel = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnCreate = new Button();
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
            textTenNhanVien = new TextBox();
            radioButtonNu = new RadioButton();
            radioButtonNam = new RadioButton();
            label5 = new Label();
            label4 = new Label();
            textMaNhanVien = new TextBox();
            label3 = new Label();
            groupBox1 = new GroupBox();
            dataGridViewNhanVien = new DataGridView();
            label2 = new Label();
            btnLoad = new Button();
            panel2 = new Panel();
            label1 = new Label();
            textSearch = new TextBox();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox3.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNhanVien).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(groupBox3);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnLoad);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(-5, 7);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1142, 580);
            panel1.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnImportExcel);
            groupBox2.Controls.Add(btnExportExcel);
            groupBox2.Controls.Add(btnClear);
            groupBox2.Controls.Add(btnDelete);
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Controls.Add(btnCreate);
            groupBox2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(897, 130);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(243, 178);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chức Năng";
            // 
            // btnImportExcel
            // 
            btnImportExcel.BackColor = SystemColors.GradientInactiveCaption;
            btnImportExcel.Location = new Point(28, 133);
            btnImportExcel.Margin = new Padding(3, 2, 3, 2);
            btnImportExcel.Name = "btnImportExcel";
            btnImportExcel.Size = new Size(184, 28);
            btnImportExcel.TabIndex = 11;
            btnImportExcel.Text = "Import Excel";
            btnImportExcel.UseVisualStyleBackColor = false;
            btnImportExcel.Click += btnImportExcel_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackColor = SystemColors.GradientInactiveCaption;
            btnExportExcel.Location = new Point(28, 100);
            btnExportExcel.Margin = new Padding(3, 2, 3, 2);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(184, 28);
            btnExportExcel.TabIndex = 0;
            btnExportExcel.Text = "Export to Excel";
            btnExportExcel.UseVisualStyleBackColor = false;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnClear
            // 
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Popup;
            btnClear.Image = (Image)resources.GetObject("btnClear.Image");
            btnClear.Location = new Point(180, 37);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(52, 52);
            btnClear.TabIndex = 10;
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatStyle = FlatStyle.Popup;
            btnDelete.Image = (Image)resources.GetObject("btnDelete.Image");
            btnDelete.Location = new Point(122, 37);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(52, 52);
            btnDelete.TabIndex = 9;
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnUpdate
            // 
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatStyle = FlatStyle.Popup;
            btnUpdate.Image = (Image)resources.GetObject("btnUpdate.Image");
            btnUpdate.Location = new Point(64, 37);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(52, 52);
            btnUpdate.TabIndex = 8;
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click_1;
            // 
            // btnCreate
            // 
            btnCreate.Cursor = Cursors.Hand;
            btnCreate.FlatStyle = FlatStyle.Popup;
            btnCreate.Image = (Image)resources.GetObject("btnCreate.Image");
            btnCreate.Location = new Point(6, 37);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(52, 52);
            btnCreate.TabIndex = 7;
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.nhanvien;
            pictureBox1.Location = new Point(1017, 2);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(104, 96);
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
            groupBox3.Controls.Add(textTenNhanVien);
            groupBox3.Controls.Add(radioButtonNu);
            groupBox3.Controls.Add(radioButtonNam);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(textMaNhanVien);
            groupBox3.Controls.Add(label3);
            groupBox3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(14, 407);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(1116, 158);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông Tin Chi Tiết";
            // 
            // textMatKhau
            // 
            textMatKhau.Location = new Point(467, 126);
            textMatKhau.Margin = new Padding(3, 2, 3, 2);
            textMatKhau.Name = "textMatKhau";
            textMatKhau.Size = new Size(215, 27);
            textMatKhau.TabIndex = 19;
            textMatKhau.UseSystemPasswordChar = true;
            // 
            // textTaiKhoan
            // 
            textTaiKhoan.Location = new Point(111, 128);
            textTaiKhoan.Margin = new Padding(3, 2, 3, 2);
            textTaiKhoan.Name = "textTaiKhoan";
            textTaiKhoan.Size = new Size(215, 27);
            textTaiKhoan.TabIndex = 18;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(366, 128);
            label11.Name = "label11";
            label11.Size = new Size(75, 20);
            label11.TabIndex = 17;
            label11.Text = "Mật Khẩu:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(5, 128);
            label10.Name = "label10";
            label10.Size = new Size(76, 20);
            label10.TabIndex = 16;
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
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(699, 97);
            label9.Name = "label9";
            label9.Size = new Size(53, 20);
            label9.TabIndex = 12;
            label9.Text = "Email: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(366, 97);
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
            label7.Location = new Point(557, 60);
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
            label6.Location = new Point(3, 99);
            label6.Name = "label6";
            label6.Size = new Size(79, 20);
            label6.TabIndex = 7;
            label6.Text = "Ngày Sinh:";
            // 
            // textTenNhanVien
            // 
            textTenNhanVien.Location = new Point(111, 58);
            textTenNhanVien.Margin = new Padding(3, 2, 3, 2);
            textTenNhanVien.Name = "textTenNhanVien";
            textTenNhanVien.Size = new Size(439, 27);
            textTenNhanVien.TabIndex = 6;
            // 
            // radioButtonNu
            // 
            radioButtonNu.AutoSize = true;
            radioButtonNu.Location = new Point(699, 25);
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
            radioButtonNam.Location = new Point(576, 26);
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
            label5.Location = new Point(430, 27);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 3;
            label5.Text = "Giới tính: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 60);
            label4.Name = "label4";
            label4.Size = new Size(107, 20);
            label4.TabIndex = 2;
            label4.Text = "Tên Nhân Viên:";
            // 
            // textMaNhanVien
            // 
            textMaNhanVien.Enabled = false;
            textMaNhanVien.Location = new Point(111, 26);
            textMaNhanVien.Margin = new Padding(3, 2, 3, 2);
            textMaNhanVien.Name = "textMaNhanVien";
            textMaNhanVien.ReadOnly = true;
            textMaNhanVien.Size = new Size(215, 27);
            textMaNhanVien.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 27);
            label3.Name = "label3";
            label3.Size = new Size(105, 20);
            label3.TabIndex = 0;
            label3.Text = "Mã Nhân Viên:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.GradientInactiveCaption;
            groupBox1.Controls.Add(dataGridViewNhanVien);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(14, 100);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(878, 297);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh Sách Nhân Viên";
            // 
            // dataGridViewNhanVien
            // 
            dataGridViewNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNhanVien.Location = new Point(16, 22);
            dataGridViewNhanVien.Margin = new Padding(3, 2, 3, 2);
            dataGridViewNhanVien.Name = "dataGridViewNhanVien";
            dataGridViewNhanVien.RowHeadersWidth = 51;
            dataGridViewNhanVien.Size = new Size(843, 262);
            dataGridViewNhanVien.TabIndex = 0;
            dataGridViewNhanVien.CellClick += dataGridViewNhanVien_CellClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(801, 35);
            label2.Name = "label2";
            label2.Size = new Size(201, 25);
            label2.TabIndex = 2;
            label2.Text = "Thông Tin Nhân Viên";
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
            // FormNhanVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 581);
            Controls.Add(panel1);
            Name = "FormNhanVien";
            Text = "Thông tin nhân viên";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNhanVien).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox3;
        private TextBox textEmail;
        private TextBox textSoDienThoai;
        private Label label9;
        private Label label8;
        private TextBox textDiaChi;
        private Label label7;
        private DateTimePicker dateTimePickerNgaySinh;
        private Label label6;
        private TextBox textTenNhanVien;
        private RadioButton radioButtonNu;
        private RadioButton radioButtonNam;
        private Label label5;
        private Label label4;
        private TextBox textMaNhanVien;
        private Label label3;
        private GroupBox groupBox1;
        private DataGridView dataGridViewNhanVien;
        private Label label2;
        private Button btnLoad;
        private Panel panel2;
        private Label label1;
        private TextBox textSearch;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private Button btnImportExcel;
        private Button btnExportExcel;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnCreate;
        private Label label10;
        private TextBox textMatKhau;
        private TextBox textTaiKhoan;
        private Label label11;
    }
}