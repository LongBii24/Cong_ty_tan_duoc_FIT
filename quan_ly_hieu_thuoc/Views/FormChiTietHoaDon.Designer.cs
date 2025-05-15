namespace quan_ly_hieu_thuoc.Views
{
    partial class FormChiTietHoaDon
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
            panel3 = new Panel();
            textKhachHang = new TextBox();
            textNgayXuat = new TextBox();
            textMaHoaDon = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            btnLoad = new Button();
            textBoxSoLuong = new TextBox();
            label6 = new Label();
            label5 = new Label();
            textMaChiTiet = new TextBox();
            btnExportExcel = new Button();
            dataGridViewThuoc = new DataGridView();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnInsert = new Button();
            comboBoxThuoc = new ComboBox();
            label4 = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewThuoc).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(-2, -1);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(565, 562);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.GradientInactiveCaption;
            panel3.Controls.Add(textKhachHang);
            panel3.Controls.Add(textNgayXuat);
            panel3.Controls.Add(textMaHoaDon);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label1);
            panel3.Location = new Point(12, 10);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(543, 119);
            panel3.TabIndex = 7;
            // 
            // textKhachHang
            // 
            textKhachHang.Enabled = false;
            textKhachHang.Location = new Point(119, 44);
            textKhachHang.Margin = new Padding(3, 2, 3, 2);
            textKhachHang.Name = "textKhachHang";
            textKhachHang.Size = new Size(413, 23);
            textKhachHang.TabIndex = 6;
            // 
            // textNgayXuat
            // 
            textNgayXuat.Enabled = false;
            textNgayXuat.Location = new Point(119, 76);
            textNgayXuat.Margin = new Padding(3, 2, 3, 2);
            textNgayXuat.Name = "textNgayXuat";
            textNgayXuat.Size = new Size(413, 23);
            textNgayXuat.TabIndex = 5;
            // 
            // textMaHoaDon
            // 
            textMaHoaDon.Enabled = false;
            textMaHoaDon.Location = new Point(119, 11);
            textMaHoaDon.Margin = new Padding(3, 2, 3, 2);
            textMaHoaDon.Name = "textMaHoaDon";
            textMaHoaDon.Size = new Size(413, 23);
            textMaHoaDon.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(7, 75);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 2;
            label3.Text = "Ngày Xuất";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(7, 43);
            label2.Name = "label2";
            label2.Size = new Size(89, 20);
            label2.TabIndex = 1;
            label2.Text = "Khách Hàng";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(7, 13);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã Hóa Đơn";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.GradientInactiveCaption;
            panel2.Controls.Add(btnLoad);
            panel2.Controls.Add(textBoxSoLuong);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(textMaChiTiet);
            panel2.Controls.Add(btnExportExcel);
            panel2.Controls.Add(dataGridViewThuoc);
            panel2.Controls.Add(btnClear);
            panel2.Controls.Add(btnDelete);
            panel2.Controls.Add(btnUpdate);
            panel2.Controls.Add(btnInsert);
            panel2.Controls.Add(comboBoxThuoc);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(12, 143);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(543, 410);
            panel2.TabIndex = 3;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.Info;
            btnLoad.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLoad.Location = new Point(12, 100);
            btnLoad.Margin = new Padding(3, 2, 3, 2);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 27);
            btnLoad.TabIndex = 18;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // textBoxSoLuong
            // 
            textBoxSoLuong.Location = new Point(119, 74);
            textBoxSoLuong.Margin = new Padding(3, 2, 3, 2);
            textBoxSoLuong.Name = "textBoxSoLuong";
            textBoxSoLuong.Size = new Size(180, 23);
            textBoxSoLuong.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(7, 74);
            label6.Name = "label6";
            label6.Size = new Size(72, 20);
            label6.TabIndex = 16;
            label6.Text = "Số Lượng";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(7, 42);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 15;
            label5.Text = "Thuốc";
            // 
            // textMaChiTiet
            // 
            textMaChiTiet.Enabled = false;
            textMaChiTiet.Location = new Point(119, 9);
            textMaChiTiet.Margin = new Padding(3, 2, 3, 2);
            textMaChiTiet.Name = "textMaChiTiet";
            textMaChiTiet.Size = new Size(213, 23);
            textMaChiTiet.TabIndex = 7;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackColor = SystemColors.Info;
            btnExportExcel.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(304, 70);
            btnExportExcel.Margin = new Padding(3, 2, 3, 2);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(128, 27);
            btnExportExcel.TabIndex = 14;
            btnExportExcel.Text = "Export to Excel";
            btnExportExcel.UseVisualStyleBackColor = false;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // dataGridViewThuoc
            // 
            dataGridViewThuoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewThuoc.Location = new Point(7, 131);
            dataGridViewThuoc.Margin = new Padding(3, 2, 3, 2);
            dataGridViewThuoc.Name = "dataGridViewThuoc";
            dataGridViewThuoc.RowHeadersWidth = 51;
            dataGridViewThuoc.Size = new Size(526, 268);
            dataGridViewThuoc.TabIndex = 13;
            dataGridViewThuoc.CellClick += dataGridView1_CellClick;
            // 
            // btnClear
            // 
            btnClear.BackColor = SystemColors.Info;
            btnClear.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(337, 7);
            btnClear.Margin = new Padding(3, 2, 3, 2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 27);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.Info;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(437, 70);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 27);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.Info;
            btnUpdate.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(437, 38);
            btnUpdate.Margin = new Padding(3, 2, 3, 2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 27);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnInsert
            // 
            btnInsert.BackColor = SystemColors.Info;
            btnInsert.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInsert.Location = new Point(437, 6);
            btnInsert.Margin = new Padding(3, 2, 3, 2);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(94, 27);
            btnInsert.TabIndex = 9;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // comboBoxThuoc
            // 
            comboBoxThuoc.FormattingEnabled = true;
            comboBoxThuoc.Location = new Point(119, 43);
            comboBoxThuoc.Margin = new Padding(3, 2, 3, 2);
            comboBoxThuoc.Name = "comboBoxThuoc";
            comboBoxThuoc.Size = new Size(313, 23);
            comboBoxThuoc.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(7, 10);
            label4.Name = "label4";
            label4.Size = new Size(84, 20);
            label4.TabIndex = 7;
            label4.Text = "Mã Chi Tiết";
            // 
            // FormChiTietHoaDon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(564, 562);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormChiTietHoaDon";
            Text = "Thông tin chi tiết hóa đơn";
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewThuoc).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Panel panel2;
        private ComboBox comboBoxThuoc;
        private Label label4;
        private Button btnInsert;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnClear;
        private Panel panel3;
        private Button btnExportExcel;
        private DataGridView dataGridViewThuoc;
        private Label label5;
        private TextBox textMaChiTiet;
        private Label label6;
        public TextBox textKhachHang;
        public TextBox textNgayXuat;
        private TextBox textBoxSoLuong;
        public TextBox textMaHoaDon;
        private Button btnLoad;
    }
}