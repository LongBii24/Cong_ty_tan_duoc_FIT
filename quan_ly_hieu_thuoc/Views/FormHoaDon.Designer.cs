namespace quan_ly_hieu_thuoc.Views
{
    partial class FormHoaDon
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
            comboBoxBacSi = new ComboBox();
            label5 = new Label();
            comboBoxNhanVien = new ComboBox();
            comboBoxKhachHang = new ComboBox();
            textGhiChu = new TextBox();
            label8 = new Label();
            label7 = new Label();
            dateTimePickerNgayXuat = new DateTimePicker();
            label6 = new Label();
            label4 = new Label();
            textMaHoaDon = new TextBox();
            label3 = new Label();
            groupBox2 = new GroupBox();
            btnXuatExcel = new Panel();
            btnChiTiet = new Button();
            panel6 = new Panel();
            btnClear = new Button();
            panel5 = new Panel();
            btnDelete = new Button();
            panel4 = new Panel();
            btnUpdate = new Button();
            panel3 = new Panel();
            btnInsert = new Button();
            groupBox1 = new GroupBox();
            dataGridViewHoaDon = new DataGridView();
            label2 = new Label();
            btnLoad = new Button();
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
            ((System.ComponentModel.ISupportInitialize)dataGridViewHoaDon).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(groupBox3);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnLoad);
            panel1.Location = new Point(4, 3);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(939, 529);
            panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.hoadon;
            pictureBox1.Location = new Point(815, 10);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(77, 77);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.GradientInactiveCaption;
            groupBox3.Controls.Add(comboBoxBacSi);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(comboBoxNhanVien);
            groupBox3.Controls.Add(comboBoxKhachHang);
            groupBox3.Controls.Add(textGhiChu);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(dateTimePickerNgayXuat);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(textMaHoaDon);
            groupBox3.Controls.Add(label3);
            groupBox3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(14, 382);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(779, 130);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông Tin Chi Tiết";
            // 
            // comboBoxBacSi
            // 
            comboBoxBacSi.FormattingEnabled = true;
            comboBoxBacSi.Location = new Point(494, 26);
            comboBoxBacSi.Margin = new Padding(3, 2, 3, 2);
            comboBoxBacSi.Name = "comboBoxBacSi";
            comboBoxBacSi.Size = new Size(255, 27);
            comboBoxBacSi.TabIndex = 17;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(402, 28);
            label5.Name = "label5";
            label5.Size = new Size(68, 20);
            label5.TabIndex = 16;
            label5.Text = "Dược Sĩ: ";
            // 
            // comboBoxNhanVien
            // 
            comboBoxNhanVien.FormattingEnabled = true;
            comboBoxNhanVien.Location = new Point(494, 58);
            comboBoxNhanVien.Margin = new Padding(3, 2, 3, 2);
            comboBoxNhanVien.Name = "comboBoxNhanVien";
            comboBoxNhanVien.Size = new Size(255, 27);
            comboBoxNhanVien.TabIndex = 15;
            // 
            // comboBoxKhachHang
            // 
            comboBoxKhachHang.FormattingEnabled = true;
            comboBoxKhachHang.Location = new Point(124, 58);
            comboBoxKhachHang.Margin = new Padding(3, 2, 3, 2);
            comboBoxKhachHang.Name = "comboBoxKhachHang";
            comboBoxKhachHang.Size = new Size(273, 27);
            comboBoxKhachHang.TabIndex = 14;
            // 
            // textGhiChu
            // 
            textGhiChu.Location = new Point(494, 96);
            textGhiChu.Margin = new Padding(3, 2, 3, 2);
            textGhiChu.Name = "textGhiChu";
            textGhiChu.Size = new Size(255, 27);
            textGhiChu.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(402, 98);
            label8.Name = "label8";
            label8.Size = new Size(65, 20);
            label8.TabIndex = 11;
            label8.Text = "Ghi chú: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(402, 61);
            label7.Name = "label7";
            label7.Size = new Size(82, 20);
            label7.TabIndex = 9;
            label7.Text = "Nhân viên: ";
            // 
            // dateTimePickerNgayXuat
            // 
            dateTimePickerNgayXuat.Location = new Point(124, 96);
            dateTimePickerNgayXuat.Margin = new Padding(3, 2, 3, 2);
            dateTimePickerNgayXuat.Name = "dateTimePickerNgayXuat";
            dateTimePickerNgayXuat.Size = new Size(215, 27);
            dateTimePickerNgayXuat.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 98);
            label6.Name = "label6";
            label6.Size = new Size(79, 20);
            label6.TabIndex = 7;
            label6.Text = "Ngày xuất:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 61);
            label4.Name = "label4";
            label4.Size = new Size(92, 20);
            label4.TabIndex = 2;
            label4.Text = "Khách Hàng:";
            // 
            // textMaHoaDon
            // 
            textMaHoaDon.BackColor = SystemColors.ButtonHighlight;
            textMaHoaDon.Enabled = false;
            textMaHoaDon.Location = new Point(124, 26);
            textMaHoaDon.Margin = new Padding(3, 2, 3, 2);
            textMaHoaDon.Name = "textMaHoaDon";
            textMaHoaDon.ReadOnly = true;
            textMaHoaDon.Size = new Size(215, 27);
            textMaHoaDon.TabIndex = 1;
            textMaHoaDon.TextChanged += textMaBacSi_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 28);
            label3.Name = "label3";
            label3.Size = new Size(97, 20);
            label3.TabIndex = 0;
            label3.Text = "Mã Hóa Đơn:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.Info;
            groupBox2.Controls.Add(btnXuatExcel);
            groupBox2.Controls.Add(panel6);
            groupBox2.Controls.Add(panel5);
            groupBox2.Controls.Add(panel4);
            groupBox2.Controls.Add(panel3);
            groupBox2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(682, 130);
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
            btnXuatExcel.Controls.Add(btnChiTiet);
            btnXuatExcel.Location = new Point(28, 122);
            btnXuatExcel.Margin = new Padding(3, 2, 3, 2);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(189, 32);
            btnXuatExcel.TabIndex = 6;
            // 
            // btnChiTiet
            // 
            btnChiTiet.BackColor = SystemColors.GradientInactiveCaption;
            btnChiTiet.Location = new Point(3, 2);
            btnChiTiet.Margin = new Padding(3, 2, 3, 2);
            btnChiTiet.Name = "btnChiTiet";
            btnChiTiet.Size = new Size(184, 28);
            btnChiTiet.TabIndex = 0;
            btnChiTiet.Text = "Detail";
            btnChiTiet.UseVisualStyleBackColor = false;
            btnChiTiet.Click += btnChiTiet_Click;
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
            groupBox1.Controls.Add(dataGridViewHoaDon);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(14, 69);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(642, 297);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh Sách Hóa Đơn";
            // 
            // dataGridViewHoaDon
            // 
            dataGridViewHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewHoaDon.Location = new Point(16, 22);
            dataGridViewHoaDon.Margin = new Padding(3, 2, 3, 2);
            dataGridViewHoaDon.Name = "dataGridViewHoaDon";
            dataGridViewHoaDon.RowHeadersWidth = 51;
            dataGridViewHoaDon.Size = new Size(607, 262);
            dataGridViewHoaDon.TabIndex = 0;
            dataGridViewHoaDon.CellClick += dataGridViewHoaDon_CellClick;
            dataGridViewHoaDon.CellFormatting += dataGridViewHoaDon_CellFormatting;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(682, 32);
            label2.Name = "label2";
            label2.Size = new Size(92, 25);
            label2.TabIndex = 2;
            label2.Text = "Hóa Đơn";
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.GradientInactiveCaption;
            btnLoad.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLoad.Location = new Point(14, 10);
            btnLoad.Margin = new Padding(3, 2, 3, 2);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(265, 35);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Load Data";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // FormHoaDon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(947, 534);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormHoaDon";
            Text = "FormHoaDon";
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
            ((System.ComponentModel.ISupportInitialize)dataGridViewHoaDon).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox3;
        private TextBox textGhiChu;
        private Label label8;
        private TextBox textDiaChi;
        private Label label7;
        private DateTimePicker dateTimePickerNgayXuat;
        private Label label6;
        private TextBox textTenBacSi;
        private Label label4;
        private Label label3;
        private GroupBox groupBox2;
        private Panel btnXuatExcel;
        private Button btnChiTiet;
        private Panel panel6;
        private Button btnClear;
        private Panel panel5;
        private Button btnDelete;
        private Panel panel4;
        private Button btnUpdate;
        private Panel panel3;
        private Button btnInsert;
        private GroupBox groupBox1;
        private DataGridView dataGridViewHoaDon;
        private Label label2;
        private Button btnLoad;
        private ComboBox comboBoxNhanVien;
        private ComboBox comboBoxKhachHang;
        private ComboBox comboBoxBacSi;
        private Label label5;
        public TextBox textMaHoaDon;
        private PictureBox pictureBox1;
    }
}