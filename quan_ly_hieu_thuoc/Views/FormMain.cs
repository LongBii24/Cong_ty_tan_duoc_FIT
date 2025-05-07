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
            pictureBox2.MouseEnter += PictureBox2_MouseEnter;
            pictureBox2.MouseLeave += PictureBox2_MouseLeave;

            pictureBox3.MouseEnter += PictureBox3_MouseEnter;
            pictureBox3.MouseLeave += PictureBox3_MouseLeave;

            pictureBox4.MouseEnter += PictureBox4_MouseEnter;
            pictureBox4.MouseLeave += PictureBox4_MouseLeave;

            pictureBox5.MouseEnter += PictureBox5_MouseEnter;
            pictureBox5.MouseLeave += PictureBox5_MouseLeave;

            pictureBox6.MouseEnter += PictureBox6_MouseEnter;
            pictureBox6.MouseLeave += PictureBox6_MouseLeave;

            pictureBox7.MouseEnter += PictureBox7_MouseEnter;
            pictureBox7.MouseLeave += PictureBox7_MouseLeave;

            pictureBox8.MouseEnter += PictureBox8_MouseEnter;
            pictureBox8.MouseLeave += PictureBox8_MouseLeave;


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

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void PictureBox2_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý dược sĩ";
        }

        private void PictureBox2_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void PictureBox3_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý nhân viên";
        }

        private void PictureBox3_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void PictureBox4_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý đối tác";
        }

        private void PictureBox4_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void PictureBox5_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý khách hàng";
        }

        private void PictureBox5_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void PictureBox6_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý kho hàng";
        }

        private void PictureBox6_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void PictureBox7_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Quản lý thuốc";
        }

        private void PictureBox7_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void PictureBox8_MouseEnter(object sender, EventArgs e)
        {
            // Hiển thị tên chức năng khi hover
            textBox1.Text = "Xuất hóa đơn";
        }

        private void PictureBox8_MouseLeave(object sender, EventArgs e)
        {
            // Xóa tên chức năng khi không còn hover
            textBox1.Text = string.Empty;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }
    }
}
