namespace quan_ly_hieu_thuoc.View
{
    partial class FormCongTyThuoc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCongTyThuoc));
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
            textMaCongTy = new TextBox();
            label3 = new Label();
            textXuatSu = new TextBox();
            label8 = new Label();
            textTenCongTy = new TextBox();
            label4 = new Label();
            groupBox1 = new GroupBox();
            dataGridViewCongTyThuoc = new DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)dataGridViewCongTyThuoc).BeginInit();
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
            panel1.Location = new Point(6, 9);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(767, 544);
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
            groupBox2.Location = new Point(503, 186);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(243, 164);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Chức Năng";
            // 
            // btnImportExcel
            // 
            btnImportExcel.BackColor = SystemColors.GradientInactiveCaption;
            btnImportExcel.Location = new Point(30, 126);
            btnImportExcel.Margin = new Padding(3, 2, 3, 2);
            btnImportExcel.Name = "btnImportExcel";
            btnImportExcel.Size = new Size(184, 28);
            btnImportExcel.TabIndex = 12;
            btnImportExcel.Text = "Import Excel";
            btnImportExcel.UseVisualStyleBackColor = false;
            btnImportExcel.Click += btnImportExcel_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackColor = SystemColors.GradientInactiveCaption;
            btnExportExcel.Location = new Point(30, 94);
            btnExportExcel.Margin = new Padding(3, 2, 3, 2);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(184, 28);
            btnExportExcel.TabIndex = 8;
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
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(647, 100);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(88, 72);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.GradientInactiveCaption;
            groupBox3.Controls.Add(textMaCongTy);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(textXuatSu);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(textTenCongTy);
            groupBox3.Controls.Add(label4);
            groupBox3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(14, 407);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(732, 129);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông Tin Chi Tiết";
            // 
            // textMaCongTy
            // 
            textMaCongTy.Enabled = false;
            textMaCongTy.Location = new Point(111, 22);
            textMaCongTy.Name = "textMaCongTy";
            textMaCongTy.Size = new Size(182, 27);
            textMaCongTy.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 22);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 14;
            label3.Text = "Mã Công Ty";
            // 
            // textXuatSu
            // 
            textXuatSu.Location = new Point(111, 91);
            textXuatSu.Margin = new Padding(3, 2, 3, 2);
            textXuatSu.Name = "textXuatSu";
            textXuatSu.Size = new Size(270, 27);
            textXuatSu.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(8, 94);
            label8.Name = "label8";
            label8.Size = new Size(64, 20);
            label8.TabIndex = 11;
            label8.Text = "Xuất Xứ:";
            // 
            // textTenCongTy
            // 
            textTenCongTy.Location = new Point(111, 56);
            textTenCongTy.Margin = new Padding(3, 2, 3, 2);
            textTenCongTy.Name = "textTenCongTy";
            textTenCongTy.Size = new Size(270, 27);
            textTenCongTy.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 59);
            label4.Name = "label4";
            label4.Size = new Size(92, 20);
            label4.TabIndex = 2;
            label4.Text = "Tên Công Ty:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.GradientInactiveCaption;
            groupBox1.Controls.Add(dataGridViewCongTyThuoc);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(14, 100);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(474, 297);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh Sách Công Ty";
            // 
            // dataGridViewCongTyThuoc
            // 
            dataGridViewCongTyThuoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCongTyThuoc.Location = new Point(16, 22);
            dataGridViewCongTyThuoc.Margin = new Padding(3, 2, 3, 2);
            dataGridViewCongTyThuoc.Name = "dataGridViewCongTyThuoc";
            dataGridViewCongTyThuoc.RowHeadersWidth = 51;
            dataGridViewCongTyThuoc.Size = new Size(436, 262);
            dataGridViewCongTyThuoc.TabIndex = 0;
            dataGridViewCongTyThuoc.CellClick += dataGridViewBacSi_CellClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(525, 100);
            label2.Name = "label2";
            label2.Size = new Size(103, 50);
            label2.TabIndex = 2;
            label2.Text = "Thông Tin\r\nCông Ty";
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
            panel2.Location = new Point(266, 27);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(480, 35);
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
            textSearch.Size = new Size(383, 23);
            textSearch.TabIndex = 1;
            textSearch.TextChanged += textSearch_TextChanged;
            // 
            // FormCongTyThuoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 554);
            Controls.Add(panel1);
            Name = "FormCongTyThuoc";
            Text = "Thông tin đối tác";
            Load += FormCongTyThuoc_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewCongTyThuoc).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox3;
        private TextBox textXuatSu;
        private Label label8;
        private TextBox textTenCongTy;
        private Label label4;
        private GroupBox groupBox1;
        private DataGridView dataGridViewCongTyThuoc;
        private Label label2;
        private Button btnLoad;
        private Panel panel2;
        private Label label1;
        private TextBox textSearch;
        private TextBox textMaCongTy;
        private Label label3;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnCreate;
        private Button btnExportExcel;
        private Button btnImportExcel;
    }
}