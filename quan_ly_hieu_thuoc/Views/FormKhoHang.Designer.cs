namespace quan_ly_hieu_thuoc.Views
{
    partial class FormKhoHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormKhoHang));
            panel1 = new Panel();
            groupBox4 = new GroupBox();
            btnImportExcel = new Button();
            btnExportExcel = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnCreate = new Button();
            groupBox2 = new GroupBox();
            label11 = new Label();
            cbbTenThuoc = new ComboBox();
            dtpHanSuDung = new DateTimePicker();
            dtpNgayXuatKho = new DateTimePicker();
            cbbNhanVien = new ComboBox();
            cbbDuocSi = new ComboBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            dtpNgaySanXuat = new DateTimePicker();
            dtpNgayNhap = new DateTimePicker();
            txtSoLuong = new TextBox();
            txtMaLo = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            dataGridViewKhoHang = new DataGridView();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            panel2 = new Panel();
            textBox1 = new TextBox();
            label1 = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKhoHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox4);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1117, 661);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnImportExcel);
            groupBox4.Controls.Add(btnExportExcel);
            groupBox4.Controls.Add(btnClear);
            groupBox4.Controls.Add(btnDelete);
            groupBox4.Controls.Add(btnUpdate);
            groupBox4.Controls.Add(btnCreate);
            groupBox4.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(860, 97);
            groupBox4.Margin = new Padding(3, 2, 3, 2);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(3, 2, 3, 2);
            groupBox4.Size = new Size(243, 178);
            groupBox4.TabIndex = 7;
            groupBox4.TabStop = false;
            groupBox4.Text = "Chức Năng";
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
            btnClear.Click += btnClear_Click;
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
            btnDelete.Click += btnDelete_Click;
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
            btnCreate.Click += btnCreate_Click_1;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.GradientInactiveCaption;
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(cbbTenThuoc);
            groupBox2.Controls.Add(dtpHanSuDung);
            groupBox2.Controls.Add(dtpNgayXuatKho);
            groupBox2.Controls.Add(cbbNhanVien);
            groupBox2.Controls.Add(cbbDuocSi);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(dtpNgaySanXuat);
            groupBox2.Controls.Add(dtpNgayNhap);
            groupBox2.Controls.Add(txtSoLuong);
            groupBox2.Controls.Add(txtMaLo);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(20, 408);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1083, 239);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(543, 197);
            label11.Name = "label11";
            label11.Size = new Size(143, 20);
            label11.TabIndex = 18;
            label11.Text = "Nhân viên thực hiện:";
            // 
            // cbbTenThuoc
            // 
            cbbTenThuoc.FormattingEnabled = true;
            cbbTenThuoc.Location = new Point(697, 77);
            cbbTenThuoc.Name = "cbbTenThuoc";
            cbbTenThuoc.Size = new Size(373, 28);
            cbbTenThuoc.TabIndex = 17;
            // 
            // dtpHanSuDung
            // 
            dtpHanSuDung.Location = new Point(697, 158);
            dtpHanSuDung.Name = "dtpHanSuDung";
            dtpHanSuDung.Size = new Size(373, 27);
            dtpHanSuDung.TabIndex = 16;
            dtpHanSuDung.ValueChanged += dtpHanSuDung_ValueChanged;
            // 
            // dtpNgayXuatKho
            // 
            dtpNgayXuatKho.Location = new Point(697, 118);
            dtpNgayXuatKho.Name = "dtpNgayXuatKho";
            dtpNgayXuatKho.Size = new Size(373, 27);
            dtpNgayXuatKho.TabIndex = 15;
            // 
            // cbbNhanVien
            // 
            cbbNhanVien.FormattingEnabled = true;
            cbbNhanVien.Location = new Point(697, 197);
            cbbNhanVien.Name = "cbbNhanVien";
            cbbNhanVien.Size = new Size(373, 28);
            cbbNhanVien.TabIndex = 14;
            // 
            // cbbDuocSi
            // 
            cbbDuocSi.FormattingEnabled = true;
            cbbDuocSi.Location = new Point(141, 197);
            cbbDuocSi.Name = "cbbDuocSi";
            cbbDuocSi.Size = new Size(374, 28);
            cbbDuocSi.TabIndex = 13;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(543, 158);
            label10.Name = "label10";
            label10.Size = new Size(96, 20);
            label10.TabIndex = 11;
            label10.Text = "Hạn sử dụng:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(543, 118);
            label9.Name = "label9";
            label9.Size = new Size(107, 20);
            label9.TabIndex = 10;
            label9.Text = "Ngày xuất kho:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 200);
            label8.Name = "label8";
            label8.Size = new Size(127, 20);
            label8.TabIndex = 9;
            label8.Text = "Dược sĩ thực hiện:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(543, 77);
            label7.Name = "label7";
            label7.Size = new Size(76, 20);
            label7.TabIndex = 8;
            label7.Text = "Tên thuốc:";
            // 
            // dtpNgaySanXuat
            // 
            dtpNgaySanXuat.Location = new Point(142, 158);
            dtpNgaySanXuat.Name = "dtpNgaySanXuat";
            dtpNgaySanXuat.Size = new Size(373, 27);
            dtpNgaySanXuat.TabIndex = 7;
            // 
            // dtpNgayNhap
            // 
            dtpNgayNhap.Location = new Point(142, 118);
            dtpNgayNhap.Name = "dtpNgayNhap";
            dtpNgayNhap.Size = new Size(373, 27);
            dtpNgayNhap.TabIndex = 6;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(142, 77);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(373, 27);
            txtSoLuong.TabIndex = 5;
            // 
            // txtMaLo
            // 
            txtMaLo.Location = new Point(142, 36);
            txtMaLo.Name = "txtMaLo";
            txtMaLo.ReadOnly = true;
            txtMaLo.Size = new Size(192, 27);
            txtMaLo.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 158);
            label6.Name = "label6";
            label6.Size = new Size(105, 20);
            label6.TabIndex = 3;
            label6.Text = "Ngày sản xuất:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 118);
            label5.Name = "label5";
            label5.Size = new Size(112, 20);
            label5.TabIndex = 2;
            label5.Text = "Ngày nhập kho:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 77);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 1;
            label4.Text = "Số lượng:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 39);
            label3.Name = "label3";
            label3.Size = new Size(91, 20);
            label3.TabIndex = 0;
            label3.Text = "Mã lô thuốc:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.GradientInactiveCaption;
            groupBox1.Controls.Add(dataGridViewKhoHang);
            groupBox1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(20, 97);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(820, 294);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách lô thuốc";
            // 
            // dataGridViewKhoHang
            // 
            dataGridViewKhoHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewKhoHang.Location = new Point(18, 26);
            dataGridViewKhoHang.Name = "dataGridViewKhoHang";
            dataGridViewKhoHang.Size = new Size(786, 251);
            dataGridViewKhoHang.TabIndex = 0;
            dataGridViewKhoHang.CellContentClick += dataGridViewKhoHang_CellContentClick;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1005, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(98, 81);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label2.Location = new Point(778, 24);
            label2.Name = "label2";
            label2.Size = new Size(197, 25);
            label2.TabIndex = 2;
            label2.Text = "Thông Tin Kho Hàng";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.GradientInactiveCaption;
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(295, 21);
            panel2.Name = "panel2";
            panel2.Size = new Size(453, 34);
            panel2.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(65, 7);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(374, 23);
            textBox1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 7);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 0;
            label1.Text = "Search:";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.GradientInactiveCaption;
            button1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(20, 21);
            button1.Name = "button1";
            button1.Size = new Size(236, 35);
            button1.TabIndex = 0;
            button1.Text = "Load Data";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // FormKhoHang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1141, 686);
            Controls.Add(panel1);
            Name = "FormKhoHang";
            Text = "Thông tin kho hàng";
            Load += FormKhoHang_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewKhoHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Panel panel2;
        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private PictureBox pictureBox1;
        private GroupBox groupBox1;
        private DataGridView dataGridViewKhoHang;
        private GroupBox groupBox2;
        private DateTimePicker dtpHanSuDung;
        private DateTimePicker dtpNgayXuatKho;
        private ComboBox cbbNhanVien;
        private ComboBox cbbDuocSi;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private DateTimePicker dtpNgaySanXuat;
        private DateTimePicker dtpNgayNhap;
        private TextBox txtSoLuong;
        private TextBox txtMaLo;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private GroupBox groupBox4;
        private Button btnImportExcel;
        private Button btnExportExcel;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnCreate;
        private ComboBox cbbTenThuoc;
        private Label label11;
    }
}