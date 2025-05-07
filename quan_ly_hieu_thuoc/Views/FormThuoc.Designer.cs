namespace quan_ly_hieu_thuoc.View
{
    partial class FormThuoc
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
            label2 = new Label();
            groupBox3 = new GroupBox();
            comboBoxCongTy = new ComboBox();
            label10 = new Label();
            dateTimePickerHanSuDung = new DateTimePicker();
            textGia = new TextBox();
            label9 = new Label();
            label7 = new Label();
            dateTimePickerNgaySanXuat = new DateTimePicker();
            label6 = new Label();
            textTenThuoc = new TextBox();
            label4 = new Label();
            textMaThuoc = new TextBox();
            label3 = new Label();
            groupBox2 = new GroupBox();
            btnImportExcel = new Button();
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
            dataGridViewThongTinThuoc = new DataGridView();
            btnLoad = new Button();
            panel2 = new Panel();
            label1 = new Label();
            textSearch = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewThongTinThuoc).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(groupBox3);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(btnLoad);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(-5, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1305, 776);
            panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.thuoc;
            pictureBox1.Location = new Point(1155, 7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(121, 101);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(923, 44);
            label2.Name = "label2";
            label2.Size = new Size(207, 32);
            label2.TabIndex = 7;
            label2.Text = "Thông Tin Thuốc";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.GradientInactiveCaption;
            groupBox3.Controls.Add(comboBoxCongTy);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(dateTimePickerHanSuDung);
            groupBox3.Controls.Add(textGia);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(dateTimePickerNgaySanXuat);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(textTenThuoc);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(textMaThuoc);
            groupBox3.Controls.Add(label3);
            groupBox3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(16, 543);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1275, 231);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông Tin Chi Tiết";
            // 
            // comboBoxCongTy
            // 
            comboBoxCongTy.FormattingEnabled = true;
            comboBoxCongTy.Location = new Point(768, 133);
            comboBoxCongTy.Name = "comboBoxCongTy";
            comboBoxCongTy.Size = new Size(347, 33);
            comboBoxCongTy.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(637, 133);
            label10.Name = "label10";
            label10.Size = new Size(77, 25);
            label10.TabIndex = 17;
            label10.Text = "Công Ty";
            // 
            // dateTimePickerHanSuDung
            // 
            dateTimePickerHanSuDung.Location = new Point(768, 80);
            dateTimePickerHanSuDung.Name = "dateTimePickerHanSuDung";
            dateTimePickerHanSuDung.Size = new Size(245, 31);
            dateTimePickerHanSuDung.TabIndex = 15;
            // 
            // textGia
            // 
            textGia.Location = new Point(127, 128);
            textGia.Name = "textGia";
            textGia.Size = new Size(473, 31);
            textGia.TabIndex = 14;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(18, 131);
            label9.Name = "label9";
            label9.Size = new Size(41, 25);
            label9.TabIndex = 12;
            label9.Text = "Giá:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(637, 80);
            label7.Name = "label7";
            label7.Size = new Size(119, 25);
            label7.TabIndex = 9;
            label7.Text = "Hạn Sử Dụng";
            // 
            // dateTimePickerNgaySanXuat
            // 
            dateTimePickerNgaySanXuat.Location = new Point(768, 39);
            dateTimePickerNgaySanXuat.Name = "dateTimePickerNgaySanXuat";
            dateTimePickerNgaySanXuat.Size = new Size(245, 31);
            dateTimePickerNgaySanXuat.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(635, 39);
            label6.Name = "label6";
            label6.Size = new Size(133, 25);
            label6.TabIndex = 7;
            label6.Text = "Ngày Sản Xuất:";
            // 
            // textTenThuoc
            // 
            textTenThuoc.Location = new Point(127, 77);
            textTenThuoc.Name = "textTenThuoc";
            textTenThuoc.Size = new Size(473, 31);
            textTenThuoc.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 80);
            label4.Name = "label4";
            label4.Size = new Size(95, 25);
            label4.TabIndex = 2;
            label4.Text = "Tên Thuốc:";
            // 
            // textMaThuoc
            // 
            textMaThuoc.Enabled = false;
            textMaThuoc.Location = new Point(127, 35);
            textMaThuoc.Name = "textMaThuoc";
            textMaThuoc.ReadOnly = true;
            textMaThuoc.Size = new Size(259, 31);
            textMaThuoc.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 36);
            label3.Name = "label3";
            label3.Size = new Size(94, 25);
            label3.TabIndex = 0;
            label3.Text = "Mã Thuốc:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnImportExcel);
            groupBox2.Controls.Add(btnExportExcel);
            groupBox2.Controls.Add(panel6);
            groupBox2.Controls.Add(panel5);
            groupBox2.Controls.Add(panel4);
            groupBox2.Controls.Add(panel3);
            groupBox2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(1025, 229);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(266, 237);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chức Năng";
            // 
            // btnImportExcel
            // 
            btnImportExcel.BackColor = SystemColors.GradientInactiveCaption;
            btnImportExcel.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnImportExcel.Location = new Point(29, 194);
            btnImportExcel.Name = "btnImportExcel";
            btnImportExcel.Size = new Size(222, 36);
            btnImportExcel.TabIndex = 8;
            btnImportExcel.Text = "Import Excel";
            btnImportExcel.UseVisualStyleBackColor = false;
            btnImportExcel.Click += btnImportExcel_Click_1;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackColor = SystemColors.GradientInactiveCaption;
            btnExportExcel.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(29, 152);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(222, 36);
            btnExportExcel.TabIndex = 7;
            btnExportExcel.Text = "Export to Excel";
            btnExportExcel.UseVisualStyleBackColor = false;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // panel6
            // 
            panel6.Controls.Add(btnClear);
            panel6.Location = new Point(149, 103);
            panel6.Name = "panel6";
            panel6.Size = new Size(102, 43);
            panel6.TabIndex = 5;
            // 
            // btnClear
            // 
            btnClear.BackColor = SystemColors.GradientInactiveCaption;
            btnClear.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(3, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(96, 36);
            btnClear.TabIndex = 0;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // panel5
            // 
            panel5.Controls.Add(btnDelete);
            panel5.Location = new Point(29, 103);
            panel5.Name = "panel5";
            panel5.Size = new Size(102, 43);
            panel5.TabIndex = 6;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.GradientInactiveCaption;
            btnDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(3, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(96, 36);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(btnUpdate);
            panel4.Location = new Point(149, 43);
            panel4.Name = "panel4";
            panel4.Size = new Size(102, 43);
            panel4.TabIndex = 5;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.GradientInactiveCaption;
            btnUpdate.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(3, 3);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(96, 36);
            btnUpdate.TabIndex = 0;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnInsert);
            panel3.Location = new Point(29, 43);
            panel3.Name = "panel3";
            panel3.Size = new Size(102, 43);
            panel3.TabIndex = 4;
            // 
            // btnInsert
            // 
            btnInsert.BackColor = SystemColors.GradientInactiveCaption;
            btnInsert.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInsert.Location = new Point(3, 3);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(96, 36);
            btnInsert.TabIndex = 0;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.GradientInactiveCaption;
            groupBox1.Controls.Add(dataGridViewThongTinThuoc);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(16, 133);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1003, 396);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh Sách Thuốc";
            // 
            // dataGridViewThongTinThuoc
            // 
            dataGridViewThongTinThuoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewThongTinThuoc.Location = new Point(18, 29);
            dataGridViewThongTinThuoc.Name = "dataGridViewThongTinThuoc";
            dataGridViewThongTinThuoc.RowHeadersWidth = 51;
            dataGridViewThongTinThuoc.Size = new Size(963, 349);
            dataGridViewThongTinThuoc.TabIndex = 0;
            dataGridViewThongTinThuoc.CellClick += dataGridViewThongTinThuoc_CellClick;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.GradientInactiveCaption;
            btnLoad.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLoad.Location = new Point(16, 36);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(270, 47);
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
            panel2.Location = new Point(331, 36);
            panel2.Name = "panel2";
            panel2.Size = new Size(547, 47);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(17, 11);
            label1.Name = "label1";
            label1.Size = new Size(74, 28);
            label1.TabIndex = 2;
            label1.Text = "Search:";
            // 
            // textSearch
            // 
            textSearch.Location = new Point(97, 12);
            textSearch.Name = "textSearch";
            textSearch.Size = new Size(444, 27);
            textSearch.TabIndex = 1;
            textSearch.TextChanged += textSearch_TextChanged;
            // 
            // FormThuoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1302, 749);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormThuoc";
            Text = "FormThongTinThuoc";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewThongTinThuoc).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox3;
        private TextBox textGia;
        private Label label9;
        private Label label7;
        private DateTimePicker dateTimePickerNgaySanXuat;
        private Label label6;
        private TextBox textTenThuoc;
        private Label label4;
        private TextBox textMaThuoc;
        private Label label3;
        private GroupBox groupBox2;
        private Panel panel6;
        private Button btnClear;
        private Panel panel5;
        private Button btnDelete;
        private Panel panel4;
        private Button btnUpdate;
        private Panel panel3;
        private Button btnInsert;
        private GroupBox groupBox1;
        private DataGridView dataGridViewThongTinThuoc;
        private Button btnLoad;
        private Panel panel2;
        private Label label1;
        private TextBox textSearch;
        private Label label2;
        private Label label10;
        private DateTimePicker dateTimePickerHanSuDung;
        private ComboBox comboBoxCongTy;
        private PictureBox pictureBox1;
        private Button btnExportExcel;
        private Button btnImportExcel;
    }
}