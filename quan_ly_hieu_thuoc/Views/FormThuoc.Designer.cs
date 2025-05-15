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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormThuoc));
            panel1 = new Panel();
            groupBox2 = new GroupBox();
            btnImportExcel = new Button();
            btnExportExcel = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnCreate = new Button();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            groupBox3 = new GroupBox();
            btnChonHinhAnh = new Button();
            pictureBoxHinhAnh = new PictureBox();
            label5 = new Label();
            comboBoxCongTy = new ComboBox();
            label10 = new Label();
            textGia = new TextBox();
            label9 = new Label();
            textTenThuoc = new TextBox();
            label4 = new Label();
            textMaThuoc = new TextBox();
            label3 = new Label();
            groupBox1 = new GroupBox();
            dataGridViewThongTinThuoc = new DataGridView();
            btnLoad = new Button();
            panel2 = new Panel();
            label1 = new Label();
            textSearch = new TextBox();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHinhAnh).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewThongTinThuoc).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(groupBox3);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(btnLoad);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(-4, 4);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1142, 695);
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
            groupBox2.Location = new Point(899, 122);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(243, 178);
            groupBox2.TabIndex = 9;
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
            pictureBox1.Image = Properties.Resources.thuoc;
            pictureBox1.Location = new Point(1011, 5);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(106, 76);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(808, 33);
            label2.Name = "label2";
            label2.Size = new Size(163, 25);
            label2.TabIndex = 7;
            label2.Text = "Thông Tin Thuốc";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.GradientInactiveCaption;
            groupBox3.Controls.Add(btnChonHinhAnh);
            groupBox3.Controls.Add(pictureBoxHinhAnh);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(comboBoxCongTy);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(textGia);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(textTenThuoc);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(textMaThuoc);
            groupBox3.Controls.Add(label3);
            groupBox3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(14, 407);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(1116, 274);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông Tin Chi Tiết";
            // 
            // btnChonHinhAnh
            // 
            btnChonHinhAnh.BackColor = Color.LightSalmon;
            btnChonHinhAnh.Location = new Point(986, 30);
            btnChonHinhAnh.Name = "btnChonHinhAnh";
            btnChonHinhAnh.Size = new Size(111, 30);
            btnChonHinhAnh.TabIndex = 21;
            btnChonHinhAnh.Text = "Chọn Ảnh";
            btnChonHinhAnh.UseVisualStyleBackColor = false;
            btnChonHinhAnh.Click += btnChonHinhAnh_Click;
            // 
            // pictureBoxHinhAnh
            // 
            pictureBoxHinhAnh.BackColor = SystemColors.ButtonHighlight;
            pictureBoxHinhAnh.Location = new Point(680, 10);
            pictureBoxHinhAnh.Name = "pictureBoxHinhAnh";
            pictureBoxHinhAnh.Size = new Size(277, 250);
            pictureBoxHinhAnh.TabIndex = 20;
            pictureBoxHinhAnh.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(584, 36);
            label5.Name = "label5";
            label5.Size = new Size(73, 20);
            label5.TabIndex = 19;
            label5.Text = "Hình Ảnh:";
            // 
            // comboBoxCongTy
            // 
            comboBoxCongTy.FormattingEnabled = true;
            comboBoxCongTy.Location = new Point(111, 164);
            comboBoxCongTy.Margin = new Padding(3, 2, 3, 2);
            comboBoxCongTy.Name = "comboBoxCongTy";
            comboBoxCongTy.Size = new Size(445, 27);
            comboBoxCongTy.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(16, 167);
            label10.Name = "label10";
            label10.Size = new Size(65, 20);
            label10.TabIndex = 17;
            label10.Text = "Công Ty:";
            // 
            // textGia
            // 
            textGia.Location = new Point(111, 121);
            textGia.Margin = new Padding(3, 2, 3, 2);
            textGia.Name = "textGia";
            textGia.Size = new Size(445, 27);
            textGia.TabIndex = 14;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(16, 124);
            label9.Name = "label9";
            label9.Size = new Size(34, 20);
            label9.TabIndex = 12;
            label9.Text = "Giá:";
            // 
            // textTenThuoc
            // 
            textTenThuoc.Location = new Point(111, 78);
            textTenThuoc.Margin = new Padding(3, 2, 3, 2);
            textTenThuoc.Name = "textTenThuoc";
            textTenThuoc.Size = new Size(445, 27);
            textTenThuoc.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 80);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 2;
            label4.Text = "Tên Thuốc:";
            // 
            // textMaThuoc
            // 
            textMaThuoc.Enabled = false;
            textMaThuoc.Location = new Point(111, 35);
            textMaThuoc.Margin = new Padding(3, 2, 3, 2);
            textMaThuoc.Name = "textMaThuoc";
            textMaThuoc.ReadOnly = true;
            textMaThuoc.Size = new Size(227, 27);
            textMaThuoc.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 36);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 0;
            label3.Text = "Mã Thuốc:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.GradientInactiveCaption;
            groupBox1.Controls.Add(dataGridViewThongTinThuoc);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(14, 100);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(878, 297);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh Sách Thuốc";
            // 
            // dataGridViewThongTinThuoc
            // 
            dataGridViewThongTinThuoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewThongTinThuoc.Location = new Point(16, 22);
            dataGridViewThongTinThuoc.Margin = new Padding(3, 2, 3, 2);
            dataGridViewThongTinThuoc.Name = "dataGridViewThongTinThuoc";
            dataGridViewThongTinThuoc.RowHeadersWidth = 51;
            dataGridViewThongTinThuoc.Size = new Size(843, 262);
            dataGridViewThongTinThuoc.TabIndex = 0;
            dataGridViewThongTinThuoc.CellClick += dataGridViewThongTinThuoc_CellClick;
            dataGridViewThongTinThuoc.CellContentClick += dataGridViewThongTinThuoc_CellContentClick;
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
            // FormThuoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1147, 707);
            Controls.Add(panel1);
            Name = "FormThuoc";
            Text = "Thông tin thuốc";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHinhAnh).EndInit();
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
        private TextBox textTenThuoc;
        private Label label4;
        private TextBox textMaThuoc;
        private Label label3;
        private GroupBox groupBox1;
        private DataGridView dataGridViewThongTinThuoc;
        private Button btnLoad;
        private Panel panel2;
        private Label label1;
        private TextBox textSearch;
        private Label label2;
        private Label label10;
        private ComboBox comboBoxCongTy;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private Button btnImportExcel;
        private Button btnExportExcel;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnCreate;
        private Label label5;
        private PictureBox pictureBoxHinhAnh;
        private Button btnChonHinhAnh;
    }
}