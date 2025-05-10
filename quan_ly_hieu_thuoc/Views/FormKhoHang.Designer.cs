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
            groupBox1 = new GroupBox();
            dataGridViewKhoHang = new DataGridView();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            panel2 = new Panel();
            textBox1 = new TextBox();
            label1 = new Label();
            button1 = new Button();
            groupBox2 = new GroupBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtSoLuong = new TextBox();
            dtpNgayNhapKho = new DateTimePicker();
            dtpNgaySanXuat = new DateTimePicker();
            dtpNgayXuatKho = new DateTimePicker();
            dtpHanSuDung = new DateTimePicker();
            cbbNguoiThucHien = new ComboBox();
            comboBoxTuongUng = new ComboBox();
            groupBox3 = new GroupBox();
            label9 = new Label();
            txtMaLoThuoc = new TextBox();
            label10 = new Label();
            cbbTenThuoc = new ComboBox();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKhoHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox3);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1139, 636);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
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
            pictureBox1.Location = new Point(1004, 3);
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
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.GradientInactiveCaption;
            groupBox2.Controls.Add(cbbTenThuoc);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(txtMaLoThuoc);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(comboBoxTuongUng);
            groupBox2.Controls.Add(cbbNguoiThucHien);
            groupBox2.Controls.Add(dtpHanSuDung);
            groupBox2.Controls.Add(dtpNgayXuatKho);
            groupBox2.Controls.Add(dtpNgaySanXuat);
            groupBox2.Controls.Add(dtpNgayNhapKho);
            groupBox2.Controls.Add(txtSoLuong);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(20, 412);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1100, 205);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông Tin Chi Tiết";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 83);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 0;
            label3.Text = "Số Lượng:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(9, 120);
            label4.Name = "label4";
            label4.Size = new Size(117, 20);
            label4.TabIndex = 1;
            label4.Text = "Ngày Nhập Kho:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(548, 120);
            label5.Name = "label5";
            label5.Size = new Size(111, 20);
            label5.TabIndex = 2;
            label5.Text = "Ngày Xuất Kho:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(9, 159);
            label6.Name = "label6";
            label6.Size = new Size(109, 20);
            label6.TabIndex = 3;
            label6.Text = "Ngày Sản Xuất:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(548, 159);
            label7.Name = "label7";
            label7.Size = new Size(97, 20);
            label7.TabIndex = 4;
            label7.Text = "Hạn Sử Dụng";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(548, 83);
            label8.Name = "label8";
            label8.Size = new Size(125, 20);
            label8.TabIndex = 5;
            label8.Text = "Người Thực Hiện:";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(147, 83);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(373, 27);
            txtSoLuong.TabIndex = 6;
            // 
            // dtpNgayNhapKho
            // 
            dtpNgayNhapKho.Location = new Point(147, 120);
            dtpNgayNhapKho.Name = "dtpNgayNhapKho";
            dtpNgayNhapKho.Size = new Size(373, 27);
            dtpNgayNhapKho.TabIndex = 7;
            // 
            // dtpNgaySanXuat
            // 
            dtpNgaySanXuat.Location = new Point(147, 159);
            dtpNgaySanXuat.Name = "dtpNgaySanXuat";
            dtpNgaySanXuat.Size = new Size(373, 27);
            dtpNgaySanXuat.TabIndex = 8;
            // 
            // dtpNgayXuatKho
            // 
            dtpNgayXuatKho.Location = new Point(677, 120);
            dtpNgayXuatKho.Name = "dtpNgayXuatKho";
            dtpNgayXuatKho.Size = new Size(373, 27);
            dtpNgayXuatKho.TabIndex = 9;
            // 
            // dtpHanSuDung
            // 
            dtpHanSuDung.Location = new Point(677, 159);
            dtpHanSuDung.Name = "dtpHanSuDung";
            dtpHanSuDung.Size = new Size(373, 27);
            dtpHanSuDung.TabIndex = 10;
            // 
            // cbbNguoiThucHien
            // 
            cbbNguoiThucHien.FormattingEnabled = true;
            cbbNguoiThucHien.Location = new Point(677, 80);
            cbbNguoiThucHien.Name = "cbbNguoiThucHien";
            cbbNguoiThucHien.Size = new Size(121, 28);
            cbbNguoiThucHien.TabIndex = 11;
            // 
            // comboBoxTuongUng
            // 
            comboBoxTuongUng.FormattingEnabled = true;
            comboBoxTuongUng.Location = new Point(804, 80);
            comboBoxTuongUng.Name = "comboBoxTuongUng";
            comboBoxTuongUng.Size = new Size(246, 28);
            comboBoxTuongUng.TabIndex = 12;
            // 
            // groupBox3
            // 
            groupBox3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(859, 97);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(261, 147);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Chức Năng";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(9, 45);
            label9.Name = "label9";
            label9.Size = new Size(97, 20);
            label9.TabIndex = 13;
            label9.Text = "Mã Lô Thuốc:";
            // 
            // txtMaLoThuoc
            // 
            txtMaLoThuoc.BackColor = SystemColors.Control;
            txtMaLoThuoc.Location = new Point(147, 37);
            txtMaLoThuoc.Name = "txtMaLoThuoc";
            txtMaLoThuoc.Size = new Size(187, 27);
            txtMaLoThuoc.TabIndex = 14;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(548, 45);
            label10.Name = "label10";
            label10.Size = new Size(79, 20);
            label10.TabIndex = 15;
            label10.Text = "Tên Thuốc:";
            // 
            // cbbTenThuoc
            // 
            cbbTenThuoc.FormattingEnabled = true;
            cbbTenThuoc.Location = new Point(677, 37);
            cbbTenThuoc.Name = "cbbTenThuoc";
            cbbTenThuoc.Size = new Size(373, 28);
            cbbTenThuoc.TabIndex = 16;
            // 
            // FormKhoHang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1163, 660);
            Controls.Add(panel1);
            Name = "FormKhoHang";
            Text = "FormKhoHang";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewKhoHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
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
        private DateTimePicker dtpNgayNhapKho;
        private TextBox txtSoLuong;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private DateTimePicker dtpHanSuDung;
        private DateTimePicker dtpNgayXuatKho;
        private DateTimePicker dtpNgaySanXuat;
        private ComboBox comboBoxTuongUng;
        private ComboBox cbbNguoiThucHien;
        private GroupBox groupBox3;
        private Label label9;
        private TextBox txtMaLoThuoc;
        private ComboBox cbbTenThuoc;
        private Label label10;
    }
}