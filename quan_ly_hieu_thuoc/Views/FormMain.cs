using quan_ly_hieu_thuoc;
using quan_ly_hieu_thuoc.View;
using quan_ly_hieu_thuoc.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quanLyHieuThuoc.Views
{
    public partial class FormMain : Form
    {
        private int userRole;
        public FormMain(int role)
        {

            InitializeComponent();
            userRole = role;
            SetupMenuPermissions();



            // Cài đặt sự kiện cho PictureBox
            btnDuocSi.MouseEnter += btnDuocSi_MouseEnter;
            btnDuocSi.MouseLeave += btnDuocSi_MouseLeave;

            btnNhanVien.MouseEnter += btnNhanVien_MouseEnter;
            btnNhanVien.MouseLeave += btnNhanVien_MouseLeave;

            btnDoiTac.MouseEnter += btnDoiTac_MouseEnter;
            btnDoiTac.MouseLeave += btnDoiTac_MouseLeave;

            btnKhachHang.MouseEnter += btnKhachHang_MouseEnter;
            btnKhachHang.MouseLeave += btnKhachHang_MouseLeave;

            btnKho.MouseEnter += btnKho_MouseEnter;
            btnKho.MouseLeave += btnKho_MouseLeave;

            btnThuoc.MouseEnter += btnThuoc_MouseEnter;
            btnThuoc.MouseLeave += btnThuoc_MouseLeave;

            btnHoaDon.MouseEnter += btnHoaDon_MouseEnter;
            btnHoaDon.MouseLeave += btnHoaDon_MouseLeave;


        }

        private void SetupMenuPermissions()
        {
            if (userRole == 1) // Nếu là quản lý
            {

                bácSĩToolStripMenuItem.Visible = true;
                quảnLýHiệuThuốcToolStripMenuItem.Visible = true;
                quảnLýKhoToolStripMenuItem.Visible = true;
                
               

            }
            else if (userRole == 2) // Nếu là bác sĩ
            {
                // Chỉ cho phép truy cập vào một số menu
                bácSĩToolStripMenuItem.Visible = false; // Ẩn không cho bác sĩ
                quảnLýHiệuThuốcToolStripMenuItem.Visible = true; // Ẩn không cho bác sĩ
                quảnLýKhoToolStripMenuItem.Visible = true; // Cho phép bác sĩ truy cập
                panel2.Visible = false;
            

            }
            // Thêm điều kiện cho vai trò khác (nếu có)
        }

        private void bácSĩToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormDuocSi newForm = new FormDuocSi();

            this.Hide();

            // dat ra giua man hinh
            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormNhanVien newForm = new FormNhanVien();

            this.Hide();

            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }

        //private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    FormKhachHang newForm = new FormKhachHang();
        //    this.Hide();

        //    newForm.StartPosition = FormStartPosition.CenterScreen;

        //    newForm.ShowDialog();

        //    this.Show();
        //}

        private void côngTyThuốcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCongTyThuoc newForm = new FormCongTyThuoc();

            this.Hide();

            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }

        //private void thôngTinThuốcToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    FormThuoc newForm = new FormThuoc();

        //    this.Hide();

        //    newForm.StartPosition = FormStartPosition.CenterScreen;

        //    newForm.ShowDialog();

        //    this.Show();
        //}

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Đóng form hiện tại (FormMain)
            this.Close();

            // Hiển thị lại form đăng nhập (FormLogin)
            FormLogin formLogin = new FormLogin();
            formLogin.StartPosition = FormStartPosition.CenterScreen;
            formLogin.Show();

        }

        //private void hóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    FormHoaDon newForm = new FormHoaDon();

        //    this.Hide();

        //    newForm.StartPosition = FormStartPosition.CenterScreen;

        //    newForm.ShowDialog();

        //    this.Show();
        //}

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void hỗTrợToolStripMenuItem1_Click(object sender, EventArgs e) //hỗTrợ
        {

        }

        private void hỗTrợToolStripMenuItem_Click(object sender, EventArgs e) //quảnLýKho
        {

        }

        private void kháchHàngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormKhachHang newForm = new FormKhachHang();
            this.Hide();

            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }

        private void thôngTinThuốcToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormThuoc newForm = new FormThuoc();

            this.Hide();

            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }

        private void xuấtHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHoaDon newForm = new FormHoaDon();

            this.Hide();

            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnDuocSi_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý dược sĩ";
        }

        private void btnDuocSi_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void btnNhanVien_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý nhân viên";
        }

        private void btnNhanVien_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void btnDoiTac_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý đối tác";
        }

        private void btnDoiTac_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void btnKhachHang_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý khách hàng";
        }

        private void btnKhachHang_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void btnKho_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý kho hàng";
        }

        private void btnKho_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void btnThuoc_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý thuốc";
        }

        private void btnThuoc_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void btnHoaDon_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Xuất hóa đơn";
        }

        private void btnHoaDon_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void btnDuocSi_Click(object sender, EventArgs e)
        {
            FormDuocSi newForm = new FormDuocSi();

            this.Hide();

            // dat ra giua man hinh
            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            FormNhanVien newForm = new FormNhanVien();

            this.Hide();

            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }

        private void btnDoiTac_Click(object sender, EventArgs e)
        {
            FormCongTyThuoc newForm = new FormCongTyThuoc();

            this.Hide();

            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            FormKhachHang newForm = new FormKhachHang();
            this.Hide();

            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }

        private void btnKho_Click(object sender, EventArgs e)
        {

        }

        private void btnThuoc_Click(object sender, EventArgs e)
        {
            FormThuoc newForm = new FormThuoc();

            this.Hide();

            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            FormHoaDon newForm = new FormHoaDon();

            this.Hide();

            newForm.StartPosition = FormStartPosition.CenterScreen;

            newForm.ShowDialog();

            this.Show();
        }
    }
}
